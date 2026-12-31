using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    public enum DribbleMove { BodyFeint, Stepover, Cut, StopGo }
    public enum CarryTurn { None, BodyFeint, RonaldoChop, Pullback, Cruyff, ReverseChop }
    public enum MarkerRead { None, Hold, Shift, Step }

    public sealed partial class FullMatch
    {
        // A cycle is two footfalls. Integrate the cadence so changing speed never
        // reinterprets all the ticks that came before the change.
        public const int StrideUnits=65536;
        public int[] stridePhase=new int[22];
        public int controlStart,challengeFoot,challengeVictim=-1;
        public MarkerRead feintRead;
        public int feintMarker=-1,readX,readY;
        const int ReadDelay=6,LeanTicks=12,CommitTicks=12;
        const int ReadRange=2750,StepRange=970,GuardDepth=1160,ShiftWidth=1350;
        public bool ShowingFeint => ControllingTouch && lastMove==MatchAction.Feint && tick<feintUntil;
        public bool MarkerCommitted => ControllingTouch && lastMove==MatchAction.Feint &&
            feintRead!=MarkerRead.None && feintMarker>=12 && feintMarker<22 && tick<feintUntil+CommitTicks;

        public DribbleMove dribbleMove;
        public int dribbling=65,agility=65;
        public int TechniqueSkill => Math.Clamp((2*dribbling+agility+balance)/4,1,100);
        public bool CanUseDribble => (Practice || careerLoadout) && HasVariants && pending && !inAir && !defending && !shotSelected &&
            owner==User && restart==Restart.None && !finished && !interval && Manual && !delegated;
        public bool ChooseDribble(DribbleMove move,int side,int level)
        {
            if(!CanUseDribble || move<DribbleMove.Stepover || move>DribbleMove.StopGo) return false;
            side=Math.Clamp(side,-1000,1000);
            level=Math.Clamp(level,-1000,1000);
            if(!Allows((Technique)move) || !ChooseCore(MatchAction.Feint,side,level,75,ShotMethod.Normal,move)) return false;
            dribbleMove=move;
            if(move==DribbleMove.Stepover || move==DribbleMove.Cut) ballFoot=exitLane>0 ? Boot.Right : Boot.Left;
            int delay=(100-TechniqueSkill)/12;
            int setup=move==DribbleMove.Cut ? 7 : move==DribbleMove.Stepover ? 16 : 20;
            feintUntil=tick+setup+delay;
            carryUntil=feintUntil+28;
            if(move==DribbleMove.StopGo) shownLean=0;
            news=move==DribbleMove.Cut ? "Cut" : move==DribbleMove.Stepover ? "Stepover" : "Stop and go";
            return true;
        }

        void BeginFeint(int side)
        {
            duelRival=Nearest(1-team,Ball);
            duelStartX=x; duelStartY=y;
            if(duelRival<12 || !GoalSide(duelRival) || GapTo(duelRival)>ReadRange) duelRival=-1;
            dribbleMove=DribbleMove.BodyFeint;
            // A neutral tap sells the inside lane, then breaks towards the touchline.
            exitLane=Math.Abs(side)<100 ? (x*Direction(team)<0 ? -1 : 1) : Math.Sign(side);
            if(Math.Abs(x)>31500 && Math.Sign(x)==exitLane*Direction(team) && Math.Abs(side)<100)
                exitLane=-exitLane;
            shownLean=-exitLane*Direction(team);
            feintUntil=tick+LeanTicks;
            feintRead=MarkerRead.None;
            feintMarker=-1;
        }

        void ReadBody()
        {
            // Lock one response to the visible pose. Never consult the queued exit or future steering.
            int i=Nearest(1-team,Ball);
            if(i<12 || cards[i]>=2 || recovery[i]>tick || !GoalSide(i)) return;
            var marker=squad[i];
            int distance=Distance(At(marker),Ball);
            if(distance>ReadRange) return;
            feintMarker=i;
            var contact=TouchPoint;
            if(Distance(At(marker),contact)<=StepRange && !BodyBetween(i,contact))
            {
                feintRead=MarkerRead.Step;
                readX=contact.X; readY=contact.Y;
            }
            else if(shownLean!=0 && (marker.x-x)*shownLean<250 && marker.vx*shownLean>16)
            {
                feintRead=MarkerRead.Shift;
                readX=x+shownLean*ShiftWidth;
                readY=y+Direction(team)*GuardDepth;
            }
            else
            {
                feintRead=MarkerRead.Hold;
                readX=x+Math.Clamp(marker.x-x,-480,480);
                readY=y+Direction(team)*GuardDepth;
            }
        }

        const int CloseLead=500,FullLead=1450,ShieldLead=380,TrappedLead=320;
        const int PushMin=1550,PushMax=2750;

        void AdvanceStride(int i,int dx,int dy)
        {
            int stride=Math.Max(Math.Abs(dx),Math.Abs(dy))+Math.Min(Math.Abs(dx),Math.Abs(dy))*3/8;
            if(stride<5) return;
            stridePhase??=new int[22];
            int ticks=37-11*Math.Min(128,stride)/128;
            stridePhase[i]=(stridePhase[i]+StrideUnits*Math.Min(32,stride)/(32*ticks))%StrideUnits;
        }

        public bool ControllingTouch => owner==User && !pending && carryUntil>tick &&
            Manual && !delegated && restart==Restart.None;

        public int plantUntilV1;
        // Retain the last controlled position in millimetres for a moving
        // cut. A fresh first touch has no preceding dribble to pull back.
        public int rollDistanceV1,rollAxisXV1,rollAxisYV1;
        public int touchTickV2,touchXV2,touchYV2;
        public int pullTickV2,pullXV2,pullYV2;
        public int PullAge => lastMove==MatchAction.Carry && pullTickV2>controlStart &&
            tick>=pullTickV2 && tick<pullTickV2+PlantTicks+4 ? tick-pullTickV2 : -1;
        public CarryTurn turnV3;
        public int turnSideV3;
        public CarryTurn ActiveTurn => ControllingTouch && PullAge>=0 && !Sliding && !CuttingAcross
            ? turnV3 : CarryTurn.None;

        // Stick distance is per mille. Classify once from incoming velocity
        // before braking changes the angle. Keep the exit live after the plant.
        const int FirmTurn=600,FullTurn=850;
        CarryTurn SelectTurn(int pull,int dot,int speed)
        {
            bool reverse=(long)dot*1000<=-766L*speed*pull; // 140 degrees or more
            if(pull>=FullTurn && Allows(Technique.Cut))
                return reverse ? CarryTurn.ReverseChop : CarryTurn.RonaldoChop;
            if(reverse) return pull>=FirmTurn && Allows(Technique.Cut) ? CarryTurn.Cruyff : CarryTurn.Pullback;
            return Allows(Technique.Feint) ? CarryTurn.BodyFeint : CarryTurn.None;
        }

        void RememberCarry()
        {
            if(lastMove!=MatchAction.Carry) return;
            RollDribble();
            var point=TouchPoint;
            if(touchTickV2==tick-1 && touchTickV2>controlStart)
            {
                rollAxisXV1=point.X-touchXV2;
                rollAxisYV1=point.Y-touchYV2;
                rollDistanceV1+=Distance(point,new Point(touchXV2,touchYV2));
            }
            else rollDistanceV1=rollAxisXV1=rollAxisYV1=0;
            touchTickV2=tick; touchXV2=point.X; touchYV2=point.Y;
        }
        const int CutPull=350,PlantTicks=8;
        void DirectCarry()
        {
            if(!ControllingTouch || lastMove!=MatchAction.Carry || Sliding || CuttingAcross) return;
            int d=Direction(0);
            var stick=new Point(steerX,steerY);
            if(stick.SquaredDistance(default)>=120*120)
            {
                // Releasing the stick after a flick must not restore the preceding lane.
                carryX=d*steerX; carryY=d*steerY;
            }
            if(tick<plantUntilV1) return;
            ref var a=ref squad[User];
            int dx=d*carryX,dy=d*carryY;
            int pull=Distance(default,new Point(dx,dy));
            int speed=Distance(default,new Point(a.vx,a.vy));
            if(pull<CutPull || speed<32 || a.vx*dx+a.vy*dy>speed*pull/5) return;
            // Plant the outside boot. Preserve a small amount of the incoming stride,
            // then accelerate along the new lane using the normal acceleration budget.
            int incomingX=a.vx,incomingY=a.vy;
            int retained=Math.Clamp(32-(agility+balance)/7,6,30);
            if(sprinting && CanSprint) retained+=38;
            a.vx=a.vx*retained/100; a.vy=a.vy*retained/100;
            plantUntilV1=tick+PlantTicks;
            if(touchTickV2==tick-1 && touchTickV2>controlStart)
            {
                pullTickV2=tick; pullXV2=touchXV2; pullYV2=touchYV2;
                turnV3=SelectTurn(pull,incomingX*dx+incomingY*dy,speed);
                int cross=incomingY*dx-incomingX*dy;
                turnSideV3=cross==0 ? (Preferred==Boot.Right ? -1 : 1) : Math.Sign(cross);
            }
            if(Math.Abs(dx)>pull/3) ballFoot=dx*d>0 ? Boot.Right : Boot.Left;
        }

        // Ball remains the possession anchor. Use the same offset for footwork and challenges.
        public Point TouchPoint
        {
            get
            {
                if(!ControllingTouch) return Ball;
                if(CuttingAcross) return ChopContact();
                if(RollingCarry) return new Point(rollXV1,rollYV1);
                var actor=squad[User];
                int ax=actor.faceX,ay=actor.faceY;
                if(lastMove==MatchAction.Carry && !Sliding && (carryX!=0 || carryY!=0))
                {
                    ax=carryX*Direction(0); ay=carryY*Direction(0);
                }
                if(ax==0 && ay==0) ay=Direction(0);
                int elapsed=Math.Max(0,tick-controlStart);
                int spill=settleV1*Math.Max(0,ControlStrideTicks-elapsed)/ControlStrideTicks;
                // Leave room for the 130 mm lateral boot offset inside the 400 mm cushion.
                int lead=Math.Clamp(TrappedLead+(65-firstTouch)*3+spill/3,200,375);
                if(lastMove==MatchAction.Carry || lastMove==MatchAction.Feint && tick>=feintUntil)
                {
                    // DirectCarry commits direction and reach together. A stick
                    // event between ticks must not extend the previous lane.
                    var input=lastMove==MatchAction.Feint && (steerX!=0 || steerY!=0)
                        ? new Point(steerX,steerY) : new Point(carryX,carryY);
                    int pull=Math.Min(1000,Distance(default,input));
                    if(lastMove==MatchAction.Feint && pull==0) pull=1000;
                    int peak=CloseLead+(FullLead-CloseLead+(65-dribbling)*6)*pull/1000;
                    if(lastMove==MatchAction.Feint && dribbleMove!=DribbleMove.BodyFeint)
                    {
                        // Lower control leaves the ball farther from the foot on the first stride.
                        int bias=dribbleMove==DribbleMove.Cut ? -280 : dribbleMove==DribbleMove.StopGo ? 140 : -80;
                        peak=Math.Max(CloseLead,peak+bias+(75-TechniqueSkill)*5);
                    }
                    int phase=(lastMove==MatchAction.Feint ? tick-feintUntil : elapsed)%20;
                    int weight=phase<6 ? phase*1000/6 : (20-phase)*1000/14;
                    lead=CloseLead+(peak-CloseLead)*weight/1000;
                    if(lastMove==MatchAction.Carry)
                    {
                        lead=Math.Min(1500,lead+spill);
                        if(elapsed<=ReceiveTicks && Math.Abs(actor.vx)+Math.Abs(actor.vy)<32)
                            lead=Math.Min(lead,CloseLead+(lead-CloseLead)*2/5);
                        // Shorten the next running stride once a slide is visible.
                        if(Sliding && slideV1.victim==User)
                            lead=Math.Min(lead,Math.Max(800,FullLead-(tick-slideV1.start)*70));
                        if(slideV1.victim==User && slideV1.chop>controlStart)
                        {
                            int age=tick-slideV1.chop;
                            // Gather the last stride, then keep the first exit
                            // touch short before returning to normal running.
                            if(Sliding && age<0 && touchTickV2==tick) return new Point(touchXV2,touchYV2);
                            if(Sliding && age<0 && touchTickV2==tick-1)
                            {
                                // Let the ball roll on while the runner closes it down.
                                var previous=new Point(touchXV2,touchYV2);
                                lead=Math.Max(CloseLead,Distance(previous,At(actor))+40);
                            }
                            if(age>=ChopTicks && age<ChopTicks+14)
                            {
                                int stride=age-ChopTicks;
                                lead=Math.Min(lead,ChopLead+stride*25+Math.Max(0,stride-6)*95);
                            }
                        }
                        if(tick<plantUntilV1) lead=Math.Min(lead,500+(100-dribbling)*4);
                    }
                }
                else if(shield) lead=ShieldLead;
                int length=Math.Max(1,Distance(default,new Point(ax,ay)));
                int foot=ContactFoot==Boot.Left ? -1 : 1;
                int lateral=foot*130;
                if(lastMove==MatchAction.Feint && dribbleMove==DribbleMove.Stepover)
                {
                    // Leave the ball in the centre for the circling foot,
                    // then take it out with the outside of the opposite boot.
                    lateral=lateral*Math.Clamp(tick-feintUntil,0,4)/4;
                }
                if(ShowingFeint && dribbleMove==DribbleMove.Cut)
                {
                    // The inside edge carries the ball across the stance
                    // only after the false strike, then the exit boot takes over.
                    int duration=Math.Max(1,feintUntil-controlStart);
                    int sweep=Math.Clamp(2*elapsed-duration,0,duration);
                    lateral=exitLane*(-130+260*sweep/duration);
                    lead+=(CloseLead-lead)*sweep/duration;
                }
                int bx=actor.x+(ax*lead+ay*lateral)/length;
                int by=actor.y+(ay*lead-ax*lateral)/length;
                int pullAge=PullAge;
                if(pullAge>=0 && !Sliding)
                {
                    // Bring the previous touch under the sole as the hips turn.
                    // Keep the exit short until the new lane is established.
                    int facing=Math.Max(1,Distance(default,new Point(actor.faceX,actor.faceY)));
                    int forward=305,across=foot*135;
                    var move=ActiveTurn;
                    if(move==CarryTurn.Cruyff || move==CarryTurn.ReverseChop)
                    {
                        // Hook the ball behind the standing heel before unwinding.
                        forward=move==CarryTurn.Cruyff ? -215 : -125;
                        across=turnSideV3*(move==CarryTurn.Cruyff ? 105 : 215);
                    }
                    else if(move==CarryTurn.RonaldoChop)
                    {
                        // Draw the ball inside and behind the standing heel.
                        forward=-120;
                        across=turnSideV3*80;
                    }
                    else if(move==CarryTurn.BodyFeint) across=turnSideV3*155;
                    int cx=actor.x+(actor.faceX*forward+actor.faceY*across)/facing;
                    int cy=actor.y+(actor.faceY*forward-actor.faceX*across)/facing;
                    if(pullAge<5)
                    {
                        bx=pullXV2+(cx-pullXV2)*(pullAge+1)/5;
                        by=pullYV2+(cy-pullYV2)*(pullAge+1)/5;
                    }
                    else
                    {
                        bx=cx+(bx-cx)*(pullAge-4)/8;
                        by=cy+(by-cy)*(pullAge-4)/8;
                    }
                }
                return new Point(Math.Clamp(bx,-34000,34000),Math.Clamp(by,-52000,52000));
            }
        }

        // Like pace, opposition strength follows the actor through substitutions.
        public int[] strengthV1;
        public int arrivalSpeedV1,settleV1;
        public void SetStrength(int id,int value)
        {
            if(id<1 || id>32) return;
            if(strengthV1==null || strengthV1.Length<32) Array.Resize(ref strengthV1,32);
            strengthV1[id-1]=value;
        }

        const int BraceBonus=30,ControlStrideTicks=12;
        int Leverage(int rival) => strength-RatingOrDefault(strengthV1,squad[rival].id)+(balance-65)/2;

        // One delivery, one settling stride. A hard pass and nearby pressure amplify poor control.
        int SettleDistance()
        {
            if(arrivalSpeedV1<=0) return 0;
            int paceLoad=Math.Clamp(arrivalSpeedV1-100,0,300);
            int gap=Distance(Ball,At(squad[Nearest(1,Ball)]));
            int pressure=Math.Clamp(2000-gap,0,1500)/10;
            int skill=Math.Clamp((3*firstTouch+balance)/4,0,100);
            return (paceLoad+pressure)*(100-skill)/100;
        }

        const int ShoulderWidth=540,MaxSeparationStep=100;
        const int RunningTurn=125,PlantTurn=245; // tangent of the per-tick angle, scaled by 1000

        void TurnIntoStride()
        {
            ref var a=ref squad[User];
            int speed=Distance(default,new Point(a.vx,a.vy));
            if(speed==0) return;
            int length=Distance(default,new Point(a.faceX,a.faceY));
            int fx=length==0 ? 0 : a.faceX*1000/length;
            int fy=length==0 ? Direction(0)*1000 : a.faceY*1000/length;
            if(CuttingAcross && slideV1.backChop && tick-slideV1.chop<4) return;
            bool planting=tick<plantUntilV1 && lastMove==MatchAction.Carry && !Sliding;
            int tx=planting ? carryX*Direction(0) : a.vx;
            int ty=planting ? carryY*Direction(0) : a.vy;
            int dot=fx*tx+fy*ty,cross=fy*tx-fx*ty;
            int turn=speed>70 ? RunningTurn : PlantTurn;
            if(planting)
            {
                turn=410+agility*2;
                if(ActiveTurn==CarryTurn.Cruyff && PullAge<6) return;
                if(ActiveTurn==CarryTurn.RonaldoChop && PullAge<4) return;
                if(ActiveTurn==CarryTurn.BodyFeint && PullAge<3) turn=90;
                if(ActiveTurn==CarryTurn.ReverseChop && PullAge<3) turn=155;
            }
            if(CuttingAcross && slideV1.backChop) turn=410+agility*2;
            if(lastMove==MatchAction.Carry || shield) turn=turn*(135+agility)/200;
            if(dot>0 && Math.Abs(cross)*1000L<=turn*(long)dot)
            { a.faceX=tx; a.faceY=ty; return; }
            int pivot=CuttingAcross && slideV1.backChop ? slideV1.side :
                ActiveTurn!=CarryTurn.None ? turnSideV3 : a.foot=="L" ? -1 : 1;
            int side=cross==0 ? pivot : Math.Sign(cross);
            a.faceX=fx+side*fy*turn/1000;
            a.faceY=fy-side*fx*turn/1000;
        }

        // Resolve the closing component only. Fixed slot order keeps crowded duels replayable.
        void ResolveShoulders()
        {
            ref var a=ref squad[User];
            for(int i=11;i<22;i++)
            {
                if(cards[i]>=2 || recovery[i]>tick || Sliding && i==slideV1.slot) continue;
                ref var b=ref squad[i];
                int dx=b.x-a.x,dy=b.y-a.y;
                if(Math.Abs(dx)>=ShoulderWidth || Math.Abs(dy)>=ShoulderWidth) continue;
                int gap=Distance(default,new Point(dx,dy));
                if(gap>=ShoulderWidth) continue;
                int overlap=Math.Min(MaxSeparationStep,ShoulderWidth-gap);
                if(gap==0) { dx=a.vx-b.vx; dy=a.vy-b.vy; gap=Distance(default,new Point(dx,dy)); }
                if(gap==0) { dx=Direction(0); gap=1; }
                int nx=dx*1000/gap,ny=dy*1000/gap;
                bool braced=shield && BodyBetween(i,TouchPoint);
                int edge=Leverage(i)+(braced ? BraceBonus : 0);
                // Both players yield, including a strong carrier with a planted shoulder.
                int share=Math.Clamp(50-edge/2,15,85);
                int move=overlap*share/100;
                a.x=Math.Clamp(a.x-nx*move/1000,-34000,34000);
                a.y=Math.Clamp(a.y-ny*move/1000,-52000,52000);
                b.x=Math.Clamp(b.x+nx*(overlap-move)/1000,-34000,34000);
                b.y=Math.Clamp(b.y+ny*(overlap-move)/1000,-52000,52000);
                int closing=((a.vx-b.vx)*nx+(a.vy-b.vy)*ny)/1000;
                if(closing<=0) continue;
                int brake=closing*share/100;
                a.vx-=nx*brake/1000; a.vy-=ny*brake/1000;
                b.vx+=nx*(closing-brake)/1000; b.vy+=ny*(closing-brake)/1000;
            }
        }

        bool BodyBetween(int rival,Point ball)
        {
            var body=squad[User];
            var marker=squad[rival];
            return (marker.x-body.x)*(ball.X-body.x)+(marker.y-body.y)*(ball.Y-body.y)<0;
        }
    }
}
