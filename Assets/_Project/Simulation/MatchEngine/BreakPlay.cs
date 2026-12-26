using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    [Serializable]
    public struct BreakTuning
    {
        public ReceiveTuning receive;
        public int rating, settle, strike, shotRange, contact, catchRadius, keeperStep, carryStep, shadow, duration;
    }

    public enum PlayResult { Live, Received, Missed, Intercepted, Saved, Goal, Tackled, Held, Offside, Returned }

    public sealed class BreakPlay
    {
        readonly BreakTuning rules;
        readonly SupportPlan support = new SupportPlan();
        readonly Option[] choices = new Option[3];
        Sighting runner, marker;
        int tick, lastCall, calls, release, length;
        Point origin, aim, mark, keep;
        bool offside;
        public PlayResult Result { get; private set; }
        public Option Plan { get; private set; }
        public int Count { get; private set; }
        public ReadOnlySpan<Option> Evidence => choices.AsSpan(0,Count);
        const int BallStep=250;
        public int Release => release;
        public FirstContact Contact { get; private set; }
        public bool GuidedFollowUp { get; set; }
        public bool AwaitingFollowUp => Contact?.FollowUp==true && Contact.Active && Contact.Action==FirstAction.None;
        public void EnableReceiving() => Contact=new FirstContact(rules.receive);
        public int FootTicks => rules.receive.adjustTicks;
        public int Remaining => Math.Max(0,(length+BallStep-1)/BallStep-(tick-1-release));
        // Leave the final metres of ball flight and the contact check to the simulation.
        public bool NearContact(BreakState state) => Remaining<=1 ||
            Distance(state.Ball,At(state.Winger))<=rules.contact+3*BallStep;

        public Point Approach(Point from,int speed)
        {
            int ticks=Math.Max(1,(length+BallStep-1)/BallStep-(tick-1-release));
            return from.Towards(aim,speed,Math.Max(speed*ticks,Distance(from,aim)));
        }
        public ContactWindow Window { get; } = new ContactWindow();
        public RoleReview Credit { get; } = new RoleReview();
        public OfferLog Offers { get; } = new OfferLog();
        public Meeting Lane { get; private set; }
        public bool Following { get; private set; }
        public int SpaceGained { get; private set; }
        int initialWidth;
        public BreakPlay(BreakTuning rules)
        {
            if (rules.duration <= 0 || rules.contact <= 0 || rules.strike <= 0)
                throw new ArgumentException("Missing live break parameters");
            this.rules = rules;
        }

        static bool Visible(BreakActor eye,BreakActor other,bool looking)
        {
            int x=other.x-eye.x, y=other.y-eye.y;
            return looking || (long)x*eye.faceX+(long)y*eye.faceY >= 0;
        }

        void Review(BreakState s)
        {
            var a=s.Carrier;
            bool glance = tick == 0 || tick-lastCall<SupportPlan.Cadence && calls > 0 ||
                tick % (54-(30*(rules.rating-1)+49)/98) == 0;
            if (Visible(a,s.Winger,glance)) runner.See(s.Winger,tick);
            if (Visible(a,s.Defender,glance)) marker.See(s.Defender,tick);
            var d=marker.Estimate(tick);
            var w=runner.Estimate(tick);
            int gap=d.HasValue ? Distance(At(d.Value),s.Ball) : rules.shadow;
            int room=Math.Clamp(gap*100/rules.shadow,0,100);
            int range=52000-s.Ball.Y;
            int opening=d.HasValue && d.Value.y >= a.y ?
                Math.Clamp(Math.Abs(d.Value.x-a.x)*100/rules.shadow,0,100) : 65;
            var style=Preference.Creator;
            Count=0;
            choices[Count++]=new Option(BreakAction.Carry,room*3/4,room,range <= rules.shotRange ? opening/3 : opening,65,style);
            if (range <= rules.shotRange && opening > 10)
                choices[Count++]=new Option(BreakAction.Shot,opening,30,100,85,style,rules.strike);
            Lane=default;
            if (w.HasValue && runner.Ready(tick,rules.rating,a.id))
            {
                var target=w.Value;
                Lane=new Meeting(s.Ball,target,rules.strike,d);
                int progress=Math.Clamp(50+(Lane.Target.Y-s.Ball.Y)/150,0,100);
                int retention=Math.Clamp(50+(Lane.Margin ?? -5)*2,0,100);
                int pressure=Math.Clamp(50+(Lane.Pressure ?? -5),0,100);
                bool beyond=d.HasValue && At(target,rules.strike).Y >
                    Math.Max(s.Ball.Y,At(d.Value,rules.strike).Y);
                if (!beyond && Math.Abs(Lane.Target.X)<=34000 && Lane.Target.Y<=52000 &&
                    Lane.Target.Y>=0 && Distance(s.Ball,Lane.Target)>rules.contact)
                    choices[Count++]=new Option(BreakAction.Pass,(progress+pressure)/2,retention,
                        progress,70,style,rules.strike,target.id,0,
                        calls>0 && tick-lastCall<30);
            }
            var selected=Option.Pick(Evidence,Plan);
            Plan=tick < rules.settle ? default : selected;
        }

        void Defend(BreakState s)
        {
            var d=s.Defender;
            if (release>0 && tick>=release+PassDrill.Reaction)
            {
                // Chase the visible ball velocity, never the committed endpoint.
                mark=s.Ball;
                if (tick>release)
                    mark=s.Ball.Towards(aim,Math.Min(3000,Distance(s.Ball,aim)),Distance(s.Ball,aim));
            }
            else if (release>0 && tick>=release) mark=At(d,SupportPlan.Cadence);
            else if (s.Variant=="follow")
            {
                mark=new Point(s.Winger.x,s.Winger.y+rules.shadow/2);
                Following=true;
            }
            else if (s.Variant=="delay" && Distance(At(d),s.Ball)>rules.shadow)
                mark=new Point((s.Ball.X+s.Winger.x)/2,s.Ball.Y+rules.shadow/2);
            else mark=s.Ball;
            keep=new Point(s.Ball.X/4,52000-Math.Clamp((52000-s.Ball.Y)/6,800,3200));
        }

        public void Step(ref BreakState s,RoleProfile role,int callCount,int speed,int acceleration)
        {
            if (Result!=PlayResult.Live) return;
            if (release==0) Credit.Observe(s,Following,role.Read(s,BreakPhase.Attack,false,false).InPosition);
            if (Contact?.FollowUp==true && Contact.Active)
            {
                if (AwaitingFollowUp) return;
                if (s.BallOwner!=s.Winger.id || Distance(s.Ball,At(s.Winger))>rules.contact ||
                    !Contact.Strike(s,s.Ball,rules))
                { Finish(ref s,PlayResult.Missed,0); return; }
                if (!Contact.Carrying) s.BallOwner=0;
                tick++;
                return;
            }
            if (Contact!=null && Contact.Struck)
            {
                Result=Contact.Carrying ? Contact.Carry(ref s,rules,acceleration) : Contact.Advance(ref s,rules);
                if (GuidedFollowUp && Result==PlayResult.Received && Contact.Action==FirstAction.Touch &&
                    s.BallOwner==s.Winger.id && !Contact.FollowUp)
                {
                    Result=PlayResult.Live;
                    Contact=new FirstContact(rules.receive,true);
                    Contact.Open(s.ClockTicks+1);
                }
                tick++;
                return;
            }
            if (tick==0) initialWidth=Math.Abs(s.Defender.x-s.Carrier.x);
            if (calls!=callCount) { calls=callCount; lastCall=tick; }
            if (tick%SupportPlan.Cadence==0)
            {
                Defend(s);
                if (release==0) Review(s);
            }
            if (release==0)
                Offers.Sample(tick,s,Math.Max(0,rules.settle-tick)+rules.strike,runner,
                    runner.Ready(tick,rules.rating,s.Carrier.id),Lane,Evidence,Plan);
            SupportPlan.Move(ref s.Defender,mark,100);
            SupportPlan.Move(ref s.Keeper,keep,rules.keeperStep);
            if (release==0)
            {
                if (Following) SpaceGained=Math.Max(SpaceGained,Math.Abs(s.Defender.x-s.Carrier.x)-initialWidth);
                if (Plan.Action==BreakAction.Carry)
                {
                    SupportPlan.Move(ref s.Carrier,new Point(0,52000),rules.carryStep);
                    s.Ball=new Point(s.Carrier.x,s.Carrier.y+300);
                }
                else if (Plan.Action!=BreakAction.Settle)
                {
                    release=tick+rules.strike;
                    origin=s.Ball;
                    aim=Plan.Action==BreakAction.Pass ? Lane.Target :
                        new Point(s.Keeper.x>0 || s.Keeper.x==0 && !s.Mirrored ? -3100 : 3100,52000);
                    length=Distance(origin,aim);
                }
            }
            if (release==0 || tick<release)
            {
                if (Distance(s.Ball,At(s.Defender))<=rules.contact)
                    Finish(ref s,PlayResult.Tackled,s.Defender.id);
            }
            else
            {
                if (tick==release)
                {
                    offside=Plan.Action==BreakAction.Pass && s.InOffsidePositionAtRelease(s.Winger.id);
                    Offers.Release(tick,offside);
                    s.BallOwner=0;
                }
                var human=new SupportClaim(s.Winger,SupportAction.Hold,At(s.Winger),3,rules.carryStep);
                var claim=support.Review(s,s.Carrier,human,role,rules.carryStep);
                // In the receiving exercise No. 8 shows short outside the marker's cover shadow.
                var supportTarget=claim.Target;
                if (Contact!=null && Plan.Action==BreakAction.Pass && claim.Action==SupportAction.Hold)
                    supportTarget=new Point(s.Carrier.x,origin.Y-role.separation);
                SupportPlan.Move(ref s.Carrier,supportTarget,rules.carryStep);
                var incoming=s.Ball;
                int travel=(tick-release)*BallStep;
                s.Ball=origin.Towards(aim,travel,length);
                if (Plan.Action==BreakAction.Pass && !offside && Window.Count==0)
                {
                    var options=ContactOptions.Routine;
                    var back=new Meeting(aim,s.Carrier,0,s.Defender);
                    var forward=new Point(aim.X,aim.Y+rules.shadow);
                    if (forward.Y<=52000 && Distance(At(s.Defender),forward)>rules.shadow &&
                        Distance(At(s.Keeper),forward)>rules.shadow) options|=ContactOptions.Carry;
                    if (back.Margin>=0) options|=ContactOptions.Return;
                    if (Distance(At(s.Defender),aim)<rules.shadow) options|=ContactOptions.Pressure;
                    if (Window.TryOpen(1,release,BreakPhase.Attack,0,s.ClockTicks,s.Winger,s.Ball,aim,
                        BallStep,speed,acceleration,rules.contact,options)) Contact?.Open(s.ClockTicks);
                }
                if (Distance(s.Ball,At(s.Defender))<=rules.contact)
                    Finish(ref s,PlayResult.Intercepted,s.Defender.id);
                else if (Distance(s.Ball,At(s.Keeper))<=rules.catchRadius)
                    Finish(ref s,PlayResult.Saved,s.Keeper.id);
                else if (Plan.Action==BreakAction.Pass && Distance(s.Ball,At(s.Winger))<=rules.contact)
                {
                    if (offside || Contact==null || !Contact.Active)
                        Finish(ref s,offside ? PlayResult.Offside : PlayResult.Received,offside ? 0 : s.Winger.id);
                    else if (!Contact.Strike(s,incoming,rules)) Finish(ref s,PlayResult.Missed,0);
                    else
                    {
                        Offers.Finish(tick,PlayResult.Received);
                        Credit.Assess(s,Offers,Plan,PlayResult.Received,rules.contact);
                    }
                }
                else if (travel>=length)
                {
                    if (Plan.Action==BreakAction.Shot) { s.HomeGoals++; Finish(ref s,PlayResult.Goal,0); }
                    else Finish(ref s,PlayResult.Missed,0);
                }
            }
            if (++tick>=rules.duration && Result==PlayResult.Live) Finish(ref s,PlayResult.Held,s.BallOwner);
        }

        void Finish(ref BreakState s,PlayResult result,int owner)
        {
            Contact?.Interrupt();
            s.BallOwner=owner;
            Offers.Finish(tick,result);
            Credit.Assess(s,Offers,Plan,result,rules.contact);
            Result=result;
        }
    }
}
