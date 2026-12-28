using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    public enum FirstAction { None, Touch, Pass, Shoot, Dribble, Shield }
    public enum ShotMethod { Normal, Power, Finesse, Trivela, Chip, LowDriven }
    public enum ShotStage { None, Aiming, Cancelled, Queued, Late, Interrupted, Struck }
    public enum Boot { Auto, Left, Right }

    [Serializable]
    public struct ReceiveTuning
    {
        public int powerPercent, finessePercent, trivelaPercent, finesseBend, trivelaBend;
        public int blockHeight, saveHeight;
        public int cushion, push, step, shot, pass, adjustTicks, footOffset, approachTicks;
    }

    // One object per incoming service. Directions are pitch coordinates, in thousandths.
    public sealed class FirstContact
    {
        readonly ReceiveTuning settings;
        int pointer=-1, selectedAt, flight, length, speed;
        Point basis, from, end;
        FirstAction drag;
        Point? observed;
        // Keep the request even when a turnover has to clear the pending action.
        public ShotStage Shot { get; private set; }
        public int ShotTick { get; private set; }
        public ShotMethod Method { get; private set; }
        public int Power { get; private set; } = 75;
        public int AimHeight { get; private set; }
        public int Bend { get; private set; }
        public int LaunchSpeed => speed;
        const int Radius=110, Bar=2440, Post=3660;
        public int AimX { get; private set; }
        public Boot Selected { get; private set; }
        public Boot Used { get; private set; }
        public FirstAction Action { get; private set; }
        public bool FollowUp { get; }
        public bool HoldShield { get; set; }
        public bool Carrying => Action==FirstAction.Dribble || Action==FirstAction.Shield;
        public bool Active { get; private set; }
        public bool Struck { get; private set; }
        public bool Dragging => pointer>=0;
        public Point Target { get; private set; }
        public int Weight { get; private set; }
        public Point Exit => end;
        public int Actual => Distance(from,end);
        public int Travel { get; private set; }
        public int ContactTick { get; private set; }
        public int FlightTicks => flight;

        public FirstContact(ReceiveTuning settings,bool followUp=false)
        {
            if (settings.cushion<=0 || settings.push<settings.cushion || settings.step<=0 ||
                settings.pass<=0 || settings.shot<=0) throw new ArgumentException("Invalid receiving profile");
            this.settings=settings;
            FollowUp=followUp;
        }

        public void Open(int tick)
        {
            if (Active || Struck) return;
            Active=true;
            selectedAt=tick;
        }

        public void Cancel()
        {
            if (Shot==ShotStage.Aiming) Shot=ShotStage.Cancelled;
            pointer=-1;
            drag=FirstAction.None;
        }
        public void Interrupt()
        {
            if (Shot==ShotStage.Aiming || Shot==ShotStage.Queued) Shot=ShotStage.Interrupted;
            Cancel();
            Active=false;
            if (!Struck) Action=FirstAction.None;
        }
        public bool Select(Boot boot,int tick,int remaining)
        {
            if (!Active || boot!=Boot.Auto && remaining<settings.adjustTicks) return false;
            Selected=boot;
            selectedAt=tick;
            return true;
        }

        public bool Begin(int id,FirstAction kind,Point forward,Point? teammate)
        {
            if (id<0 || !Active || Dragging || kind==FirstAction.None ||
                Action==FirstAction.Shoot || Action==FirstAction.Pass || Action==kind) return false;
            if (FollowUp ? kind==FirstAction.Touch || Action!=FirstAction.None :
                kind==FirstAction.Dribble || kind==FirstAction.Shield) return false;
            pointer=id;
            drag=kind;
            if (kind==FirstAction.Shoot) Shot=ShotStage.Aiming;
            basis=forward;
            observed=teammate;
            return true;
        }

        public Point Offset(int x,int y)
        {
            int magnitude=(int)Math.Ceiling(Math.Sqrt((long)x*x+(long)y*y));
            if (magnitude==0) return default;
            int weight=settings.cushion+(settings.push-settings.cushion)*Math.Min(1000,magnitude)/1000;
            return new Point((int)((long)(basis.Y*x+basis.X*y)*weight/(1000L*magnitude)),
                (int)((long)(basis.Y*y-basis.X*x)*weight/(1000L*magnitude)));
        }

        public bool Release(int id,int x,int y,int tick=0,ShotMethod method=ShotMethod.Normal,int power=75,bool push=false)
        {
            if (!Active || pointer!=id || !Dragging) return false;
            var kind=drag;
            Cancel();
            var offset=Offset(x,y);
            int magnitude=Distance(default,offset);
            if (kind==FirstAction.Pass && magnitude==0 && !observed.HasValue) return false;
            if (kind==FirstAction.Shoot)
            {
                Shot=ShotStage.Queued;
                ShotTick=tick;
                Method=method;
                Power=Math.Clamp(power,1,100);
                AimHeight=FullMatch.GoalHeight(Math.Clamp(y,-1000,1200),method);
                AimX=power>100 ? (x<0 ? -4400 : 4400) : Math.Clamp(x,-1000,1000)*4;
            }
            if(kind==FirstAction.Pass) Power=Math.Clamp(power,1,100);
            // A full knock-on after settling uses the same loose-ball race as first contact.
            Action=kind==FirstAction.Dribble && push ? FirstAction.Touch : kind;
            Weight=magnitude==0 ? settings.cushion : magnitude;
            Target=kind==FirstAction.Shoot ? new Point(AimX,52000) :
                kind==FirstAction.Pass && magnitude==0 ? observed.Value : offset;
            aimedPass=kind==FirstAction.Pass && magnitude>0;
            return true;
        }
        bool aimedPass;

        public bool Strike(BreakState s,Point incoming,BreakTuning rules)
        {
            if (!Active || Struck) return false;
            if (Shot==ShotStage.Aiming) Shot=ShotStage.Late;
            Cancel();
            Active=false;
            var w=s.Winger;
            int side=(int)Math.Sign((long)(s.Ball.X-w.x)*w.faceY-(long)(s.Ball.Y-w.y)*w.faceX);
            Boot easy=side==0 ? (w.foot=="R" ? Boot.Right : Boot.Left) : side<0 ? Boot.Left : Boot.Right;
            Used=Selected==Boot.Auto ? easy : Selected;
            bool awkward=Used!=easy;
            if (awkward && s.ClockTicks-selectedAt<2*settings.adjustTicks) return false;
            if (Action==FirstAction.None) { Action=FirstAction.Touch; Weight=settings.cushion; }
            if (Action==FirstAction.Shoot) Shot=ShotStage.Struck;
            ContactTick=s.ClockTicks;
            Struck=true;
            from=s.Ball;
            var wPos=At(w);
            if (Carrying) return true;
            if (Action==FirstAction.Touch)
            {
                int pressure=Math.Max(0,rules.contact*3-Distance(At(s.Defender),wPos));
                int error=(100-rules.rating)*(Distance(incoming,from)+pressure)/100;
                int weight=Weight+error+(awkward ? settings.footOffset : 0);
                var direction=Target.Equals(default(Point)) ? new Point(w.faceX,w.faceY) : Target;
                int norm=Math.Max(1,Distance(default,direction));
                end=new Point(from.X+direction.X*weight/norm+w.vx/2,from.Y+direction.Y*weight/norm+w.vy/2);
                speed=settings.step;
            }
            else if (aimedPass)
            {
                end=new Point(from.X+Target.X*52000/Weight,from.Y+Target.Y*52000/Weight);
                speed=settings.pass/2+settings.pass*Weight/settings.push;
            }
            else { end=Target; speed=Action==FirstAction.Pass ? settings.pass : settings.shot; }
            if(Action==FirstAction.Pass) speed=speed*(50+Power)/125;
            length=Distance(from,end);
            if (Action==FirstAction.Shoot)
            {
                int percent=Method switch {
                    ShotMethod.Power=>settings.powerPercent,
                    ShotMethod.Finesse=>settings.finessePercent,
                    ShotMethod.Trivela=>settings.trivelaPercent,
                    _=>100
                };
                speed=Math.Max(1,settings.shot*(percent>0 ? percent : 100)*(Power+75)/15000);
                int spin=Method==ShotMethod.Finesse ? settings.finesseBend :
                    Method==ShotMethod.Trivela ? -settings.trivelaBend : 0;
                Bend=spin*(Used==Boot.Right ? 1 : -1)*Math.Min(length,20000)/20000;
            }
            return true;
        }

        // Keep the original momentum. A shield places the ball on the far side
        // of the winger, but the defender can still reach an exposed ball.
        public PlayResult Carry(ref BreakState s,BreakTuning rules,int acceleration)
        {
            flight++;
            var here=At(s.Winger);
            var rival=At(s.Defender);
            bool shield=Action==FirstAction.Shield;
            var direction=shield ? new Point(here.X-rival.X,here.Y-rival.Y) :
                Target.Equals(default(Point)) ? new Point(0,settings.push) : Target;
            int norm=Math.Max(1,Distance(default,direction));
            int pace=shield ? rules.carryStep/3 : rules.carryStep;
            var desired=new Point(direction.X*pace/norm,direction.Y*pace/norm);
            var velocity=new Point(s.Winger.vx,s.Winger.vy);
            var next=velocity.Towards(desired,acceleration,Distance(velocity,desired));
            SupportPlan.Move(ref s.Winger,new Point(here.X+next.X,here.Y+next.Y),Distance(default,next));
            var feet=At(s.Winger);
            int lead=shield ? settings.cushion : rules.contact-settings.footOffset;
            var target=new Point(feet.X+direction.X*lead/norm,feet.Y+direction.Y*lead/norm);
            s.Ball=s.Ball.Towards(target,settings.step,Distance(s.Ball,target));
            Travel=Distance(from,s.Ball);
            if (Math.Abs(feet.X)>34000 || feet.Y<0 || feet.Y>52000 ||
                Math.Abs(s.Ball.X)>34000 || s.Ball.Y<0 || s.Ball.Y>52000)
            { s.BallOwner=0; return PlayResult.Missed; }
            var pursuit=flight<=PassDrill.Reaction ? At(s.Defender,1) : s.Ball;
            SupportPlan.Move(ref s.Defender,pursuit,rules.carryStep);
            if (Distance(s.Ball,At(s.Defender))<=rules.contact)
            { s.BallOwner=s.Defender.id; return PlayResult.Tackled; }
            if (Distance(s.Ball,At(s.Keeper))<=rules.catchRadius)
            { s.BallOwner=s.Keeper.id; return PlayResult.Saved; }
            if (Distance(s.Ball,feet)>rules.contact)
            { s.BallOwner=0; return PlayResult.Missed; }
            if(shield && HoldShield && flight<PassDrill.Hz) return PlayResult.Live;
            return flight>=settings.approachTicks ? PlayResult.Received : PlayResult.Live;
        }

        // Sample the launch parabola from elapsed ticks. The target and spin are
        // fixed at contact, independent of camera, frame rate and keeper movement.
        void Fly(ref BreakState s)
        {
            double duration=Math.Max(1d,(double)length/speed);
            // Continue through the plane until the trailing edge clears the line.
            double travelY=Math.Max(1,end.Y-from.Y);
            double t=Math.Min(flight,duration*(1+(Radius+1)/travelY));
            double fraction=t/duration;
            double arc=t*(duration-t);
            double offset=4*Bend*fraction*(1-fraction);
            if(Method==ShotMethod.Chip) arc+=4800*fraction*(1-fraction);

            s.Ball=new Point(
                from.X+(int)Math.Round((end.X-from.X)*fraction+offset),
                from.Y+(int)Math.Round((end.Y-from.Y)*fraction));
            double gravity=9810d/(PassDrill.Hz*PassDrill.Hz);
            s.BallHeight=Radius+Math.Max(0,(int)Math.Round((AimHeight-Radius)*fraction+.5*gravity*arc));
        }

        public PlayResult Advance(ref BreakState s,BreakTuning rules)
        {
            flight++;
            bool shooting=Action==FirstAction.Shoot;
            if (shooting) Fly(ref s);
            else s.Ball=from.Towards(end,flight*speed,length);
            Travel=Distance(from,s.Ball);
            if (flight<=PassDrill.Reaction)
            {
                SupportPlan.Move(ref s.Defender,At(s.Defender,1),100);
                SupportPlan.Move(ref s.Keeper,At(s.Keeper,1),rules.keeperStep);
            }
            else
            {
                SupportPlan.Move(ref s.Defender,s.Ball,100);
                SupportPlan.Move(ref s.Keeper,new Point(Math.Clamp(s.Ball.X/4,-3300,3300),50500),rules.keeperStep);
            }
            if (Action==FirstAction.Pass) SupportPlan.Move(ref s.Carrier,s.Ball,rules.carryStep);
            if ((!shooting || s.BallHeight<=settings.blockHeight) && Distance(s.Ball,At(s.Defender))<=rules.contact)
            { s.BallOwner=s.Defender.id; return PlayResult.Intercepted; }
            if ((!shooting || s.BallHeight<=settings.saveHeight) && Distance(s.Ball,At(s.Keeper))<=rules.catchRadius)
            { s.BallOwner=s.Keeper.id; return PlayResult.Saved; }
            if (Action==FirstAction.Pass && Distance(s.Ball,At(s.Carrier))<=rules.contact)
            { s.BallOwner=s.Carrier.id; return PlayResult.Returned; }
            if (shooting)
            {
                if (end.Y<=from.Y) return PlayResult.Missed;
                if (s.Ball.Y<=end.Y+Radius) return PlayResult.Live;
                if (Math.Abs(end.X)+Radius>=Post || AimHeight+Radius>=Bar) return PlayResult.Missed;
                s.HomeGoals++;
                return PlayResult.Goal;
            }
            if (Math.Abs(s.Ball.X)>34000 || s.Ball.Y<0 || s.Ball.Y>52000) return PlayResult.Missed;
            if (flight*speed<length) return PlayResult.Live;
            if (Action==FirstAction.Touch)
            {
                if (Distance(s.Ball,At(s.Winger))<=rules.contact)
                { s.BallOwner=s.Winger.id; return PlayResult.Received; }
                if (flight*speed<length+settings.approachTicks*speed) return PlayResult.Live;
            }
            return PlayResult.Missed;
        }
    }
}
