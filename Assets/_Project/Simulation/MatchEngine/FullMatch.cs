using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    public enum Situation { League, OneOnOne, ThroughBall, Finish, Cross, Aerial, Interception,
        Penalty, FreeKick, Corner, Throw, GoalKick, Shootout, Rebound, Press, ScreenPass, Escape, Distribution, PlayOn }
    public enum Setback { Dispossessed, MissedTackle, Interception, PassOut, Offside, Block, Save, Wide, Over, Short, HeavyTouch, ReboundCleared }
    public enum KeeperOutcome { None, Caught, Parried, Beaten, Wide }
    public enum Restart { None, Kickoff, Penalty, FreeKick, Indirect, Corner, Throw, GoalKick }
    public enum MatchAction { Pass, Through, Carry, Shield, Shoot, Low, Loft, Cutback, Clear, Tackle, Contain, Head, Cushion, Screen, Recover, Push, Feint, Slide, Lob, Driven, Early }

    // Slots 0..10 and 11..21 own formation duties. Actor IDs survive changes of ends.
    // All continuation fields, including the random stream and the active flight, are serializable.
    [Serializable]
    public sealed partial class FullMatch
    {
        // Observe the contact before Claim, SetPiece or EndKick replaces the scene.
        // No frame copies on the headless / simulated path.
        public event Action<FullMatch,Setback,int> SetbackShown;
        void Signal(Setback kind,int rival=-1)
        {
            if(SetbackShown==null || delegated || !OnPitch) return;
            var frame=(FullMatch)MemberwiseClone();
            frame.SetbackShown=null;
            frame.squad=(BreakActor[])squad.Clone();
            SetbackShown(frame,kind,rival);
        }

        public const int Hz=60, Half=45*60*Hz, User=6;
        static readonly int[] Width={0,24,-24,-9,9,0,25,-10,0,10,-25};
        static readonly int[] Depth={-48,-16,-16,-26,-26,-9,15,2,21,2,15};
        public BreakActor[] squad=new BreakActor[22];
        public int[] goals=new int[2],shots=new int[2],passes=new int[2],possession=new int[2],
            subs=new int[2],windows=new int[2],penGoals=new int[2],penKicks=new int[2];
        public int[] recovery=new int[22];
        public int[] tired=new int[22],cards=new int[22];
        public string[] highlights=new string[8];
        public bool keyMoments;
        public bool requestChange;
        public int minuteLimit,sprintTicks;
        public bool lowEnergy,heavyLegs;
        const int SprintSecondsPerLoad=15;
        public int SprintLoad => Math.Min(10,sprintTicks/(Hz*SprintSecondsPerLoad));
        // Debt in thirds of a sprint tick. Zero in an older save means rested.
        public int sprintDebtV1;
        public bool catchingBreathV1;
        const int JogPercent=82, SprintCost=3, RestartBurst=Hz;
        int FreshBurst => Hz*(500+8*Math.Clamp(stamina,0,100))/100;
        int SprintCeiling
        {
            get
            {
                // A minute of sprinting adds six minutes of work. Ignore first-half
                // injury time when changing periods so the match clock stays monotone.
                int minutes=60*Hz;
                int budget=(60*100+80*Math.Clamp(stamina,0,100))*minutes/100;
                int played=Practice ? 0 : (period==1 ? Math.Min(Half,periodTick) : Half+periodTick);
                int remaining=Math.Max(0,budget-played-6*sprintTicks);
                return (int)((long)FreshBurst*remaining/budget);
            }
        }
        public int BurstTicks => Math.Max(0,SprintCeiling-sprintDebtV1/SprintCost);
        public int SprintPercent => Math.Min(100,(100*BurstTicks+FreshBurst-1)/FreshBurst);
        public bool Spent => SprintCeiling<RestartBurst;
        public bool CanSprint => Manual && !delegated && !Spent && !catchingBreathV1 && BurstTicks>0;

        void UpdateSprint(bool effort)
        {
            if(!Manual) return;
            if(effort && CanSprint)
            {
                sprintTicks++;
                sprintDebtV1+=SprintCost;
                if(BurstTicks==0) catchingBreathV1=true;
            }
            else if(!sprinting || delegated || steerX==0 && steerY==0)
            {
                sprintDebtV1=Math.Max(0,sprintDebtV1-1);
                if(!sprinting && catchingBreathV1 && BurstTicks>=RestartBurst)
                    catchingBreathV1=false;
            }
        }

        // Store by actor ID so substitutions and saved matches retain the correct legs.
        public string[] footballers;
        public int[] legacyFaces;
        public int[] pace=new int[32], burst=new int[32];
        public void SetRunner(int id,int acceleration,int speed)
        {
            pace??=new int[32]; burst??=new int[32];
            pace[id-1]=speed; burst[id-1]=acceleration;
        }
        static int RatingOrDefault(int[] values,int id) =>
            values!=null && id>0 && id<=values.Length && values[id-1]>0 ? Math.Min(99,values[id-1]) : 70;

        // Millimetres per 60 Hz tick. Stamina delays distance fatigue (9% cap).
        int TopSpeed(int slot)
        {
            int rating=RatingOrDefault(pace,squad[slot].id);
            int top=145+(rating-70)*3/5;
            int endurance=slot==User && Manual ? 1600000+(stamina-65)*15000 : 1600000;
            top=top*(100-Math.Min(9,tired[slot]/endurance))/100;
            return slot==User && Manual && lowEnergy && SprintLoad>0 ? top*90/100 : top;
        }
        public int SprintSpeed => TopSpeed(User);

        // Normalised pull is shared by committed touches and live stick corrections.
        // The curve starts at rest and leaves a small cost even for an elite dribbler.
        const int CarryMinPercent=94, CarrySkillRange=4, PullCurve=400;
        int CarrySpeed(int pull)
        {
            int response=pull+PullCurve*pull*(1000-pull)/1000000;
            int ceiling=CarryMinPercent+Math.Clamp(dribbling,0,100)*CarrySkillRange/100;
            return SprintSpeed*ceiling*response/100000;
        }

        Point Accelerate(int slot,Point desired,int elapsed,bool closing)
        {
            var actor=squad[slot];
            var current=new Point(actor.vx,actor.vy);
            int change=Distance(current,desired);
            // Strong first steps taper near top speed. Reversing spends the same vector budget.
            int rating=RatingOrDefault(burst,actor.id);
            int rate=115+rating*2;
            if(current.X*desired.X+current.Y*desired.Y<0)
            {
                // A committed marker brakes on the existing stride. Restore the usual
                // quick pivot at low speed. Only the observed chase vector matters.
                if(!closing || current.SquaredDistance(default)<=60*60) rate+=90;
            }
            else if(current.SquaredDistance(default)>100*100) rate=rate*2/3;
            if(closing && slot>=12 && ControllingTouch && lastMove==MatchAction.Carry &&
                !GoalSide(slot) && StyleAt(slot)!=DefenderStyle.None)
            {
                // Agility affects the plant on recovery, never the sprint ceiling.
                int turn=RatingOrDefault(agilityV1,actor.id);
                if(current.X*desired.X+current.Y*desired.Y<=0) rate=rate*(130+turn)/200;
            }
            if(slot==User && ControllingTouch && lastMove==MatchAction.Carry)
            {
                if(tick-controlStart<ControlStrideTicks) rate=rate*(1000-settleV1)/1000;
                // Only charge for changing direction. Straight bursts still use acceleration.
                int speed=Distance(default,current), target=Distance(default,desired);
                if(speed>0 && target>0)
                {
                    int dot=current.X*desired.X+current.Y*desired.Y;
                    int cut=Math.Clamp(100-dot*100/(speed*target),0,100);
                    rate+=rate*(2*agility+balance-205)*cut/60000;
                }
            }
            if(slot==User && ControllingTouch && lastMove==MatchAction.Feint &&
                tick>=feintUntil && tick<feintUntil+12 && dribbleMove!=DribbleMove.BodyFeint)
                rate=rate*(95+TechniqueSkill/3+(dribbleMove==DribbleMove.StopGo ? 30 : 0))/100;
            if(slot==User && Manual && heavyLegs) rate=rate*85/100;
            return current.Towards(desired,Math.Max(1,rate*elapsed/100),change);
        }
        public int lastPlanTick;
        // Actor IDs identify shirts and faces. Swap the starter onto the bench
        // without changing either player's identity or consuming a substitution.
        public int restedActor,startingReserve;
        internal void RotateStarter(int shirt,int reserve)
        {
            if(shirt<2 || shirt>11 || shirt==User+1 || reserve<12 || reserve>16 || tick!=0 || restedActor!=0)
                throw new InvalidOperationException("Invalid starting rotation");
            restedActor=shirt;
            startingReserve=reserve+11;
            squad[shirt-1].id=startingReserve;
        }

        // Index by registered shirt, even when a reserve starts in another position.
        public int[] clubMinutes;
        public int missingBenchActor;
        public static int ShirtNumber(int actor) => actor<=11 ? actor : actor<=27 ? actor-11 : actor-16;
        internal void TrackClubMinutes(int absentShirt)
        {
            clubMinutes=new int[17];
            for(int i=0;i<11;i++) clubMinutes[ShirtNumber(squad[i].id)]=90;
            missingBenchActor=absentShirt>11 ? absentShirt+11 : absentShirt>0 ? startingReserve : 0;
        }

        int BenchSize(int side) => side==0 && missingBenchActor!=0 ? 4 : 5;

        void ReplaceActor(int side,int index,int minute)
        {
            int id=23+side*5+subs[side]++;
            if(side==0 && missingBenchActor!=0 && id>=missingBenchActor) id++;
            if(id==startingReserve) id=restedActor;
            if(side==0 && clubMinutes?.Length==17)
            {
                clubMinutes[ShirtNumber(squad[index].id)]=minute;
                clubMinutes[ShirtNumber(id)]=90-minute;
            }
            squad[index].id=id;
        }

        bool Started(int actor) => actor==startingReserve || actor<=22 && actor!=restedActor;

        void ManagedSubstitution()
        {
            if(!Manual || (minuteLimit!=30 && minuteLimit!=60) || Minute<minuteLimit) return;
            offMinute=minuteLimit;
            ReplaceActor(0,User,offMinute);
            windows[0]++;
            tired[User]=cards[User]=steerX=steerY=callUntil=0;
            sprinting=requestChange=false;
            timeline[entries++%timeline.Length]=$"{offMinute}'   No. 7 off · managed minutes";
        }
        public int offMinute, wonTouches, userPasses;
        public bool testimonialV1;

        internal static FullMatch Farewell(int seed)
        {
            var game=Start(seed);
            game.testimonialV1=true;
            game.period=2;
            game.periodTick=42*60*Hz;
            game.tick=Half+game.periodTick;
            game.hold=0;
            game.restart=Restart.None;
            game.goals[0]=game.goals[1]=1;
            for(int i=0;i<22;i++)
            {
                int k=i%11,d=game.Direction(i/11);
                game.Place(i,Width[k]*1000*d,Depth[k]*1000*d);
            }
            // The right midfielder turns into space with No. 7 outside him.
            game.Place(9,-12000,-9500);
            game.Place(User,-24500,-17500);
            game.Place(13,-22000,-23500);
            game.Claim(9);
            game.Log("Testimonial   /   One last run");
            return game;
        }

        public bool widePlaymakerV1;
        public bool OnPitch => squad[User].id==7;
        public int nextMoment,launchHeight;
        public string[] timeline=new string[8];
        public int entries;
        public int seed,random,tick,period=1,periodTick,added,owner,team,age,lastKicker,receiver=-1;
        public int x,y,height,originX,originY,targetX,targetY,rise,bend,flight,duration,offside;
        public KeeperOutcome keeperOutcome;
        public int missedPokes, screens, delays, challengeStart;
        public bool poked, challenged, followUp, counter;
        public bool DefensiveView => defending || challenged || counter;
        public bool Challenging => duelUntil>tick && team==1 && owner>=11 && !delegated;
        public int ChallengeGap => Distance(At(squad[User]),Ball);
        const int PokeReach=950, PokeTicks=8, JockeyTicks=30, MissTicks=42;
        public bool loose,secondChance;
        public int keeperIndex,keeperSide,saveTick,parries,catches;
        public int saveHeight,saveOffset,blockTick,blocker,blockHeight,blockSide;
        public int reboundShooter=-1,strikeX,strikeY,contactFlight;
        public bool LiveBlock => loose && !poked && !touchRace && blockTick>0 && blockTick>saveTick && reboundShooter>=0;
        public bool FollowingShot => loose && !touchRace && !poked && reboundShooter==User;
        public int decisions,completed,tackles,losses,scored,stoppages,eventCount,callUntil,carryUntil;
        // Zero means no live final pass, including in saves from before ME-08.
        public int finalReceiverV1,createdShotsV1,assistsV1;
        public bool cutbackReceiptV1;
        public int steerX,steerY,carryX,carryY,hold,shotSide,shotPower=75,shotLevel,duelUntil;
        public bool knockout;
        public bool clubCup,returnLeg;
        public int aggregateLead;
        public bool pending,defending,finished,interval,shot,shield,delegated,penalties,celebrate,inAir,exempt;
        public string news;
        public Situation scenario;
        public Restart restart,launchRestart;
        public MatchAction lastMove;
        public ShotMethod method;
        public bool chipped;
        public int Direction(int side) => (period==1 ? 1 : -1)*(side==0 ? 1 : -1);
        public int Minute => (period-1)*45+periodTick/(60*Hz);
        public int Rating => Math.Clamp(60+Math.Min(10,Math.Max(0,completed-createdShotsV1))+
            Math.Min(6,2*(createdShotsV1-assistsV1))+7*assistsV1+Math.Min(8,2*tackles+screens+delays)+9*scored-2*losses-Math.Min(6,missedPokes),10,100);
        public bool Practice => scenario!=Situation.League;
        public Point Ball => new Point(x,y);
        public bool Manual => OnPitch && cards[User]<2;
        int Roll(int count)
        {
            random=unchecked(random*1664525+1013904223);
            return (int)((uint)random>>8)%count;
        }

        public string TeamCode(int side)
        {
            string name=squad[side*11].team;
            // Domestic names share a district. Use the neighbourhood and club suffix.
            int first=name.IndexOf(' '),last=name.LastIndexOf(' ');
            if(first>=0 && last>first+2 && last+1<name.Length)
                return (name.Substring(first+1,2)+(name.EndsWith(" Stars",StringComparison.Ordinal) ? 'T' : name[last+1])).ToUpperInvariant();
            return name.Substring(0,Math.Min(3,name.Length)).ToUpperInvariant();
        }

        public bool awayFixture;
        // Snapshot at kickoff. Absent in legacy fixtures, drills and neutral games.
        public HomeSupport homeSupportV1;
        public bool HomeSide(int side) => !Practice && (!knockout || clubCup) && !penalties &&
            side==(awayFixture ? 1 : 0);
        public int ReceiveAllowance(int slot) => !shot && slot%11!=0 && slot/11==team && HomeSide(team)
            && !touchRace && !loose && !poked && (lastMove==MatchAction.Pass || lastMove==MatchAction.Through ||
                lastMove==MatchAction.Low || AerialDelivery(lastMove) || lastMove==MatchAction.Cutback)
            ? homeSupportV1.receiveMillimetres : 0;
        public static FullMatch Start(int seed,Situation scenario=Situation.League,bool awayFixture=false)
        {
            var m=new FullMatch { seed=seed,random=seed,scenario=scenario,awayFixture=awayFixture };
            for(int i=0;i<22;i++)
                m.squad[i]=new BreakActor { id=i+1, team=i<11 ? "Glasswater":"Kilnbridge",
                    foot=i%4==2 ? "L":"R" };
            // Exhibition defaults mirror the two opening clubs in data/clubs.json.
            m.usV1=new ClubPlan(55,72,20,"cutback");
            m.themV1=new ClubPlan(92,50,70,"counterpress");
            m.Kickoff(awayFixture ? 1 : 0);
            if (m.Practice) m.Prepare();
            return m;
        }

        void Log(string text)
        {
            news=text;
            if (text.StartsWith("Goal ·") || text=="Saved" || text=="Penalty" || text=="Parried" || text=="Offside")
                timeline[entries++%timeline.Length]=Minute+"'   "+text;
            highlights[eventCount++%highlights.Length]=Minute+"'  "+text;
        }
        void Place(int i,int px,int py)
        {
            ref var a=ref squad[i];
            a.x=px; a.y=py; a.vx=a.vy=a.faceX=0; a.faceY=Direction(i/11);
        }
        void Kickoff(int side)
        {
            for(int i=0;i<22;i++)
            {
                int k=i%11,d=Direction(i/11);
                Place(i,d*Width[k]*1000,d*(k==0 ? -49000 : Math.Min(-1600,Depth[k]*900-14000)));
            }
            SetPiece(Restart.Kickoff,side,0,0,side*11+8);
        }

        void Prepare()
        {
            restart=Restart.None; hold=0;
            for(int i=1;i<11;i++)
            {
                Place(i,Width[i]*900,18000+Depth[i]*900);
                Place(11+i,-Width[i]*900,26000-Depth[i]*600);
            }
            Place(11,0,49700);
            Place(8,-2300,41100);
            Place(7,-10000,35000);
            Place(User,8500,36200);
            Place(14,3400,40200);
            Place(15,-6600,39900);
            switch(scenario)
            {
                case Situation.Rebound:
                    // No. 8 drives the ball at goal. No. 7 races the retreating defence.
                    Place(7,0,35500); Place(8,-9400,38300);
                    Place(User,4000,45100); Place(14,12500,46700);
                    Claim(7);
                    Launch(MatchAction.Shoot);
                    targetX=1250; rise=1050; duration=33;
                    return;
                case Situation.Penalty: case Situation.Shootout:
                    penalties=scenario==Situation.Shootout;
                    Penalty(0); return;
                case Situation.FreeKick: SetPiece(Restart.FreeKick,0,-4200,30300,User); return;
                case Situation.Corner: SetPiece(Restart.Corner,0,34000,52000,User); return;
                case Situation.Throw: SetPiece(Restart.Throw,0,34000,23000,User); return;
                case Situation.GoalKick: Place(User,20000,-21500); SetPiece(Restart.GoalKick,0,5000,-46500,0); return;
                case Situation.OneOnOne:
                    Place(User,1500,42800); Place(11,0,47500); break;
                case Situation.Cross: Place(User,26300,42800); break;
                case Situation.ThroughBall:
                    Place(8,1000,38000); Place(14,-5000,40500); Place(15,8500,40600); Place(User,13900,28000); break;
                case Situation.Aerial:
                    Place(User,2300,42400); Place(6+11,6400,35000);
                    Place(10,-19600,43500); Claim(10); Launch(MatchAction.Loft,User); return;
                case Situation.PlayOn:
                    Place(User,6100,30700); Place(14,6300,30200);
                    Claim(User); pending=true; Offence(14,ContactGrade.Reckless,true); return;
                case Situation.Escape:
                    Place(User,8000,36600); Place(14,9600,38100); break;
                case Situation.Distribution:
                    Place(User,15200,30500); Place(7,4300,36700); Place(8,-2900,40200); break;
                case Situation.ScreenPass:
                    Place(User,6800,12200); Place(18,8700,11100);
                    Claim(18); defending=pending=true; Log("Cover the return"); return;
                case Situation.Press:
                case Situation.Interception:
                    Place(User,8500,8700); Place(18,8700,11100);
                    Claim(18); defending=pending=true; Log("Close down No. 8"); return;
            }
            Claim(User); pending=true; Log("No. 7 in possession");
        }

        void Claim(int i)
        {
            breakActorV1=!Practice && Manual && !delegated && restart==Restart.None &&
                team==0 && i>=12 && !shot && (owner==User || owner<0 && (lastKicker==User || poked)) ?
                squad[i].id : 0;
            plantUntilV1=0;
            presserV1=coverV1=0; doublingV1=false;
            arrivalSpeedV1=settleV1=0;
            RecordDuty();
            EndMovement(i);
            finalReceiverV1=0;
            cutbackReceiptV1=false;
            if(i!=User || receiver!=User || restart!=Restart.None) ClearPreparedTouch();
            ballFoot=Boot.Auto;
            if(i==User && owner<0 && flight>0 && restart==Restart.None)
            {
                int lateral=(x-squad[i].x)*Direction(0);
                if(Math.Abs(lateral)>90) ballFoot=lateral<0 ? Boot.Left : Boot.Right;
            }
            returningV1=returningV1 && i==User && receiver==User && !loose && restart==Restart.None;
            regathered=touchRace && i==User;
            if(regathered) wonTouches++;
            secondChance=loose && !touchRace && !poked && i/11==team;
            counter=challenged && i==User;
            nextChallenge=0; feintUntil=0; touchRace=poked=challenged=followUp=false; duelUntil=0;
            loose=false; reboundShooter=-1;
            if(i!=ReturnPartner || receiver!=i || team!=0 || restart!=Restart.None) returnRunUntil=0;
            if(i!=User || receiver!=User || team!=0 || restart!=Restart.None) readIncoming=false;
            owner=i; team=i/11; age=flight=height=offside=duration=0;
            x=squad[i].x; y=squad[i].y; receiver=-1; shot=shield=inAir=false;
            carryUntil=0;
        }
        void SetPiece(Restart kind,int side,int px,int py,int taker)
        {
            Stoppage();
            if(cards[taker]>=2) taker=Nearest(side,new Point(px,py));
            restart=kind; pending=defending=loose=challenged=false;
            keeperOutcome=KeeperOutcome.None;
            Place(taker,px,py); Claim(taker);
            int d=Direction(side);
            if (kind==Restart.FreeKick)
                for(int i=0;i<3;i++) Place((1-side)*11+3+i,Math.Clamp(px+(i-1)*700,-34000,34000),Math.Clamp(py+9150*d,-51900,51900));
            if (kind==Restart.Corner)
            {
                Place(side*11+8,d*3000,d*45500);
                Place(side*11+9,-d*5400,d*42800);
                Place((1-side)*11+4,d*2400,d*47300);
            }
            if (kind==Restart.Throw && taker!=side*11+7) Place(side*11+7,px-Math.Sign(px)*6800,Math.Clamp(py+d*2400,-51000,51000));
            if (kind==Restart.GoalKick) Place(side*11+3,-d*9800,-d*35000);
            if (kind==Restart.FreeKick || kind==Restart.Indirect || kind==Restart.Corner ||
                kind==Restart.Throw || kind==Restart.GoalKick)
                RespectRestart(side,kind,px,py);
            hold=Hz; stoppages++;
            Log(kind.ToString());
            if (taker==User && Manual && !delegated) pending=true;
        }
        void Penalty(int side)
        {
            int d=Direction(side);
            for(int i=0;i<22;i++)
                if(i%11!=0) Place(i,Width[i%11]*850,(29000-(i/11)*3000+(i%11)*140)*d);
            Place((1-side)*11,0,51900*d);
            SetPiece(Restart.Penalty,side,0,41000*d,side*11+6);
        }
        public void NextHalf()
        {
            if (!interval) return;
            interval=false; period=2; periodTick=stoppages=added=0;
            sprintDebtV1=0; catchingBreathV1=sprinting=false;
            Substitute(0,true); Substitute(1,true);
            Kickoff(awayFixture ? 0 : 1);
        }
        void Substitute(int side,bool atBreak)
        {
            if (subs[side]>=BenchSize(side) || !atBreak && windows[side]>=3) return;
            int replacements=atBreak ? 1 : Math.Min(2,BenchSize(side)-subs[side]);
            for(int r=0;r<replacements;r++)
            {
                int id=-1;
                for(int i=side*11+1;i<(side+1)*11;i++)
                    if (i!=User && Started(squad[i].id) && cards[i]<2 && (id<0 || tired[i]>tired[id])) id=i;
                if (side==0 && atBreak && requestChange && Manual)
                {
                    id=User; offMinute=45; steerX=steerY=callUntil=0;
                    requestChange=false;
                    timeline[entries++%timeline.Length]="45'   No. 7 substituted";
                }
                if (id<0) break;
                ReplaceActor(side,id,Math.Min(90,Minute));
                tired[id]=cards[id]=0;
            }
            if (!atBreak) windows[side]++;
        }
        public int Nearest(int side,Point point,int skip=-1)
        {
            long best=long.MaxValue; int at=side*11;
            for(int i=side*11;i<side*11+11;i++)
            {
                if (i==skip || cards[i]>=2) continue;
                long gap=At(squad[i]).SquaredDistance(point);
                if (gap<best) { best=gap; at=i; }
            }
            return at;
        }

        int OnsideLimit(int side)
        {
            int d=Direction(side),first=int.MinValue,second=int.MinValue;
            for(int i=(1-side)*11;i<(2-side)*11;i++)
            {
                if (cards[i]>=2) continue;
                int line=squad[i].y*d;
                if(line>first) { second=first; first=line; }
                else second=Math.Max(second,line);
            }
            return Math.Max(0,Math.Max(second,d*y));
        }

        public int OffsideMask(int side)
        {
            int d=Direction(side),limit=OnsideLimit(side),mask=0;
            for(int i=side*11;i<(side+1)*11;i++)
                if (squad[i].y*d>limit) mask|=1<<i;
            return mask;
        }

        bool BlocksLane(Point from,Point end,int length,Point player)
        {
            long dx=end.X-from.X,dy=end.Y-from.Y;
            long rx=player.X-from.X,ry=player.Y-from.Y;
            long along=(rx*dx+ry*dy)/length;
            return along>0 && along<length && Math.Abs(rx*dy-ry*dx)<length*(900+along/9);
        }

        bool LaneBlocked(Point end,int length,int skip=-1)
        {
            if(length<=0) return true;
            for(int i=(1-team)*11;i<(2-team)*11;i++)
            {
                if(i!=skip && cards[i]<2 && recovery[i]<=tick && BlocksLane(Ball,end,length,At(squad[i])))
                    return true;
            }
            return false;
        }

        const int ThroughLead=5200, OfferRange=28000, OfferRoom=2400, OfferLead=3000, OfferBonus=3200;
        const int CallBonus=12000, RunBonus=6500, RunReadInterval=Hz/5;
        bool PlayerOutlet => team==0 && Manual && !delegated && Containing && restart==Restart.None;

        // Check the actual delivery target, but judge offside at the instant of release.
        bool ClearOffer(bool forward,out Point target)
        {
            target=At(squad[User],PassDrill.Reaction);
            if(!Available(User) || (OffsideMask(team)&(1<<User))!=0) return false;
            if(forward) target=new Point(target.X,target.Y+Direction(team)*ThroughLead);
            int gap=Distance(Ball,target);
            return gap>=LinkSpace && gap<=OfferRange && Math.Abs(target.X)<34000 &&
                Math.Abs(target.Y)<52000 && !LaneBlocked(target,gap) &&
                Distance(target,At(squad[Nearest(1,target)]))>=OfferRoom;
        }

        bool PositiveRun(int d) => steerY*d>250 && squad[User].vy*d>0;

        bool ReadRun(int d)
        {
            if(!PlayerOutlet || ChoosingRun || inAir || age>=ReleaseAfter || age%RunReadInterval>=6 ||
                !PositiveRun(d) || !ClearOffer(false,out var target) || (target.Y-y)*d<OfferLead)
                return false;
            RecogniseMovement();
            // Leave the existing finishing and wide-delivery decisions in charge near goal.
            int square=SquareOption(0);
            return square<0 || square==User;
        }

        int Outlet(bool forward)
        {
            int choice=-1,best=int.MinValue,d=Direction(team);
            for(int i=team*11+1;i<team*11+11;i++)
            {
                if (i==owner || cards[i]>=2) continue;
                var pos=At(squad[i]);
                int gap=Distance(Ball,pos);
                if(gap<1800) continue;
                int space=Distance(pos,At(squad[Nearest(1-team,pos)]));
                int progress=d*(pos.Y-y);
                int value=progress*(forward ? 2 : 1)-gap/2-Math.Abs(gap-12000)
                    +Math.Min(space,8000)*2+Roll(16500);
                if(i==User && PlayerOutlet)
                {
                    if((offside&(1<<User))!=0 || recovery[User]>tick) continue;
                    if(ClearOffer(forward,out var target))
                    {
                        RecogniseMovement();
                        if((target.Y-y)*d>=OfferLead && target.Y*d>0)
                            value+=PositiveRun(d) ? RunBonus : OfferBonus;
                        if(callUntil>tick) value+=CallBonus;
                    }
                }
                if(gap>35000) value-=55000;
                if(Containing)
                {
                    value+=OutletPreference(i,gap,progress);
                    if(LaneBlocked(pos,gap)) value-=BlockedLanePenalty;
                    if(i==lastKicker && callUntil<=tick) value-=16000;
                }
                if(value>best) { best=value; choice=i; }
            }
            return choice<0 ? team*11 : choice;
        }

        // Real decision time is separate from the accelerated fixture clock.
        public const int MaxPower=100;
        const int TightGap=1000, ClearGap=10000, TightTenths=16, ClearTenths=40;
        public double decisionElapsed;
        public bool shotSelected;
        [Serializable]
        public struct KickDraft
        {
            public bool active;
            public MatchAction action;
            public ShotMethod style;
            public int side,level,target;
        }
        public KickDraft kickDraft;
        // Preserve pressure interpolation, with a reading allowance and slower real-time pace.
        const double ReadSeconds=1, DecisionPace=2.5;
        public double DecisionSeconds => ReadSeconds+DecisionPace*PressureSeconds;
        public double PressureSeconds
        {
            get
            {
                if(restart!=Restart.None) return ClearTenths/10.0;
                int gap=ClearGap;
                for(int i=11;i<22;i++)
                    if(cards[i]<2) gap=Math.Min(gap,Distance(At(squad[User]),At(squad[i])));
                int scaled=Math.Max(0,gap-TightGap)*(ClearTenths-TightTenths)/(ClearGap-TightGap);
                return (TightTenths+scaled)/10.0;
            }
        }
        public bool overhit;

        public bool Timeout()
        {
            if(EntranceTrial && pending) entranceExpired=true;
            if(defending) return Choose(MatchAction.Recover);
            if(shotSelected) return Choose(MatchAction.Shoot,0,0,MaxPower+1);
            if(restart==Restart.None) return Choose(MatchAction.Cushion);
            if(restart==Restart.Penalty) return Choose(MatchAction.Shoot,0,0,MaxPower+1);
            return Choose(MatchAction.Pass);
        }

        public int returnRunUntil;
        public int returnPartnerV1;
        public bool returnCalledV1, returningV1;
        // Earlier saves only opened a run for the overlapping fullback.
        int ReturnPartner => returnPartnerV1>0 ? returnPartnerV1 : 1;
        public bool LinkedPlay => Manual && !delegated && !interval && !finished &&
            (ChoosingRun || loose || owner<0 && (lastKicker==User || returningV1 && IncomingPass) ||
             owner==User && (carryUntil>tick || regathered || secondChance || counter || returningV1 && readIncoming));

        public bool ChoosingRun => returnRunUntil>tick && !delegated && Manual && !interval && !finished &&
            restart==Restart.None && team==0 && !loose && (owner==ReturnPartner || owner<0 && lastKicker==User && receiver==ReturnPartner);

        // Intent belongs to this incoming delivery only. Looking never changes pass accuracy.
        public bool readIncoming;
        const int ReadingTicks=Hz*12/10;
        bool IncomingPass => (!Practice || receptionDrillV1) && Manual && !delegated && team==0 && owner<0 &&
            !loose && !shot && receiver==User && duration>flight && !finished && !interval;
        public bool ReadingWindow => IncomingPass && duration-flight<=ReadingTicks &&
            (!keyMoments || callUntil>tick || readIncoming || tick>=nextMoment && targetY*Direction(0)>13500);

        // One instruction for the current ground delivery. Pass is the zero value
        // in older saves and therefore never means a prepared touch.
        public MatchAction firstTouchV1;
        public int firstSideV1,firstLevelV1;
        public bool kickQueuedV1;
        public int kickReceiverV1,kickPowerV1,passAxisXV1,passAxisYV1;
        public ShotMethod kickStyleV1;
        public bool TouchPrepared => kickQueuedV1 || firstTouchV1==MatchAction.Carry ||
            firstTouchV1==MatchAction.Cushion || firstTouchV1==MatchAction.Push;
        public bool CanPrepareTouch => ReadingWindow && !AerialDelivery(lastMove) && restart==Restart.None;

        public bool PrepareTouch(MatchAction action,int side,int level)
        {
            if(kickQueuedV1 || !CanPrepareTouch || action!=MatchAction.Carry && action!=MatchAction.Push &&
                action!=MatchAction.Cushion) return false;
            firstTouchV1=action;
            firstSideV1=action==MatchAction.Cushion ? 0 : Math.Clamp(side,-1000,1000);
            firstLevelV1=action==MatchAction.Cushion ? 0 : Math.Clamp(level,-1000,1000);
            RequestReception();
            return true;
        }

        // Commit to a player identity, never a stale slot. An interception spends no action.
        public bool QueuePass(int slot,int power,int axisX=0,int axisY=0)
        {
            if(!CanPrepareTouch || kickQueuedV1 || !CanTarget(slot) || !Available(slot)) return false;
            ClearPreparedTouch();
            kickQueuedV1=true; kickReceiverV1=squad[slot].id;
            passAxisXV1=Math.Clamp(axisX,-1000,1000);
            passAxisYV1=Math.Clamp(axisY,-1000,1000);
            kickPowerV1=Math.Clamp(power,1,100);
            RequestReception();
            return true;
        }

        public bool QueueShot(int side,int level,int power,ShotMethod style)
        {
            if(!CanPrepareTouch || kickQueuedV1 || !AllowsShot(style)) return false;
            ClearPreparedTouch();
            kickQueuedV1=true; firstTouchV1=MatchAction.Shoot;
            firstSideV1=Math.Clamp(side,-1000,1000); firstLevelV1=Math.Clamp(level,-1000,1200);
            kickPowerV1=Math.Clamp(power,1,MaxPower+1); kickStyleV1=style;
            RequestReception();
            return true;
        }

        void ExecuteReceipt()
        {
            pending=true; readIncoming=false;
            if(!kickQueuedV1) Choose(firstTouchV1,firstSideV1,firstLevelV1);
            else if(firstTouchV1==MatchAction.Shoot)
                Choose(MatchAction.Shoot,firstSideV1,firstLevelV1,kickPowerV1,kickStyleV1);
            else for(int i=0;i<11;i++)
                if(squad[i].id==kickReceiverV1 && Available(i))
                {
                    DeliverPad(i,kickPowerV1,passAxisXV1,passAxisYV1);
                    break;
                }
        }

        void ClearPreparedTouch()
        {
            passAxisXV1=passAxisYV1=0;
            kickQueuedV1=false; kickReceiverV1=kickPowerV1=0; kickStyleV1=default;
            firstTouchV1=default;
            firstSideV1=firstLevelV1=0;
        }

        public void RequestReception()
        {
            if(IncomingPass)
                readIncoming=true;
        }

        const int ReceivePressure=3400, LatePressure=1250, AttackLine=33000;
        bool ReceivingDecision()
        {
            if(Practice) return age==0;
            if(cutbackReceiptV1 && y*Direction(0)>=CutbackDepth) return true;
            if(counter || secondChance || regathered || callUntil>tick || readIncoming)
                return true;
            int progress=y*Direction(0);
            if(keyMoments) return age==0 && tick>=nextMoment && progress>13500;
            if(steerX!=0 || steerY!=0 || inAir || progress>=AttackLine) return true;
            // A routine touch can develop into a duel. Check before contest or release.
            return GapTo(Nearest(1,Ball))<=(age==0 ? ReceivePressure : LatePressure);
        }

        public void Call()
        {
            if(!Manual) return;
            callUntil=tick+4*Hz+(communication-65)*2;
            if(ChoosingRun) returnCalledV1=true;
        }
        public bool Choose(MatchAction action,int side=0,int level=0,int power=75,ShotMethod type=ShotMethod.Normal) =>
            ChooseCore(action,side,level,power,type,DribbleMove.BodyFeint);

        bool ChooseCore(MatchAction action,int side,int level,int power,ShotMethod type,DribbleMove move)
        {
            if(action==MatchAction.Feint && !Allows((Technique)move) ||
                action==MatchAction.Shoot && !AllowsShot(type)) return false;
            if(!pending || finished || interval) return false;
            bool defensive=action==MatchAction.Contain || action==MatchAction.Tackle ||
                action==MatchAction.Screen || action==MatchAction.Recover || action==MatchAction.Slide;
            if(defending)
            {
                if(!defensive || recovery[User]>tick || owner<11 || !Manual) return false;
                if(action==MatchAction.Slide && (Sliding || restart!=Restart.None || inAir)) return false;
                decisionElapsed=0;
                nextMoment=tick+4*60*Hz;
                challengeStart=tick;
                challengeFoot=(x-squad[User].x)*Direction(0)>=0 ? 1 : 0;
                challengeVictim=owner;
                duelUntil=tick+(action==MatchAction.Tackle ? PokeTicks : JockeyTicks);
                challenged=true; lastMove=action; pending=defending=false; decisions++;
                if(action==MatchAction.Slide)
                {
                    int dx=x-squad[User].x,dy=y-squad[User].y;
                    if(Math.Abs(side)+Math.Abs(level)>=250)
                    {
                        dx=Math.Clamp(side,-1000,1000)*Direction(0);
                        dy=Math.Clamp(level,-1000,1000)*Direction(0);
                    }
                    CommitSlide(User,dx,dy);
                    return true;
                }
                Log(action==MatchAction.Contain ? "Jockeying" : action==MatchAction.Screen ?
                    "Screening return" : action==MatchAction.Recover ? "Recovering goal-side" : "Standing tackle");
                return true;
            }
            if(action==MatchAction.Head && !inAir) return false;
            if(owner!=User || defensive || shotSelected && action!=MatchAction.Shoot) return false;
            if (restart!=Restart.None && (action==MatchAction.Push || action==MatchAction.Feint)) return false;
            if (restart==Restart.Penalty && action!=MatchAction.Shoot) return false;
            if (restart==Restart.Throw && action!=MatchAction.Pass && action!=MatchAction.Through) return false;
            if (restart==Restart.Indirect && (action==MatchAction.Shoot || action==MatchAction.Head)) return false;
            if (restart!=Restart.None && (action==MatchAction.Carry || action==MatchAction.Shield)) return false;
            nextMoment=tick+4*60*Hz;
            returningV1=false; pending=counter=false; decisions++; hold=0;
            shotSide=Math.Clamp(side,-1000,1000); shotLevel=Math.Clamp(level,-1000,1200);
            decisionElapsed=0;
            shotSelected=false; kickDraft=default;
            overhit=action==MatchAction.Shoot && power>MaxPower;
            shotPower=Math.Clamp(power,1,MaxPower); method=type;
            regathered=secondChance=false;
            if(!Practice && (action==MatchAction.Carry || action==MatchAction.Push ||
                action==MatchAction.Feint || action==MatchAction.Shield))
            {
                carryAttemptsV1++;
                reviewingCarryV1=true;
            }
            if(action==MatchAction.Push) { lastMove=action; PushAhead(side,level); return true; }
            if(action==MatchAction.Carry || action==MatchAction.Shield || action==MatchAction.Cushion || action==MatchAction.Feint)
            {
                if(action==MatchAction.Carry || action==MatchAction.Feint)
                    ballFoot=Math.Abs(side)<120 ? Boot.Auto : side<0 ? Boot.Left : Boot.Right;
                settleV1=age<ControlStrideTicks ? SettleDistance() : 0;
                arrivalSpeedV1=0;
                controlStart=tick;
                shield=action==MatchAction.Shield;
                exitLane=Math.Sign(side);
                shownLean=feintUntil=0;
                if(action==MatchAction.Feint) BeginFeint(side);
                carryUntil=tick+(shield ? Hz : action==MatchAction.Cushion ? 15 : 40);
                carryX=side; carryY=level; lastMove=action; inAir=false; height=0;
                Log(shield ? "Shielding" : action==MatchAction.Feint ? "Body feint" : "Close control");
            }
            else Launch(action,targetSlot>0 || targetSlot==0 && passWeight>0 ? targetSlot : -1);
            return true;
        }

        void Launch(MatchAction action,int specified=-1,int throughLead=ThroughLead)
        {
            cutbackReceiptV1=false;
            launchRestart=restart;
            int d=Direction(team);
            duelUntil=0; followUp=counter=false;
            lastMove=action;
            secondChance=false;
            keeperOutcome=KeeperOutcome.None;
            bool human=owner==User && Manual && !delegated && (Practice || !keyMoments || tick<nextMoment);
            strikeFoot=human && action!=MatchAction.Head && restart!=Restart.Throw ? ContactFoot : Boot.Auto;
            observedTurnV1=0;
            shot=action==MatchAction.Shoot || action==MatchAction.Head;
            if(!shot || penalties || restart!=Restart.None || team!=0 || owner==User ||
                finalReceiverV1!=squad[owner].id) finalReceiverV1=0;
            if(finalReceiverV1!=0) createdShotsV1++;
            scannedPass=false; deliverySpread=0;
            underhit=false;
            airLoss=shotSpread=0;
            chipped=human && shot && method==ShotMethod.Chip;
            exempt=restart==Restart.Throw || restart==Restart.Corner || restart==Restart.GoalKick;
            offside=exempt ? 0 : OffsideMask(team)&~(1<<owner);
            originX=x; originY=y; launchHeight=height; rise=bend=0;
            int speed=275;
            if(shot)
            {
                if(owner==User && OnPitch && !penalties) attemptsV1++;
                shots[team]++;
                int aim=human ? shotSide*4 : restart==Restart.Penalty ?
                    (Roll(2)==0 ? -1 : 1)*(2350+Roll(1700)) : Roll(13001)-6500;
                bool settled=false;
                if(!human && !Practice && restart==Restart.None && Math.Abs(x)<=FinishWidth && y*d>FinishDepth)
                    aim=AimAtOpening(aim,out settled);
                targetX=d*aim; targetY=d*52111;
                var style=human ? method : ShotMethod.Normal;
                speed=(style==ShotMethod.Power ? 505 : style==ShotMethod.Finesse ? 345 :
                    style==ShotMethod.Chip ? 275 : style==ShotMethod.LowDriven ? 470 : 390)*
                    (75+(human ? shotPower : Roll(55)+45))/150;
                bool leftFoot=strikeFoot==Boot.Auto ? squad[owner].foot=="L" : strikeFoot==Boot.Left;
                bend=(style==ShotMethod.Trivela ? -1400 : style==ShotMethod.Finesse ? 1700 : 0)*d*
                    (leftFoot ? -1 : 1);
                rise=human ? GoalHeight(shotLevel,style) : 150+Roll(restart==Restart.Penalty ? 2100 : 3100);
                if(settled) rise=rise*PlacedHeightPercent/100;
                if(human && action==MatchAction.Head && ratedPlayer)
                {
                    int error=(100-heading)*Distance(Ball,new Point(targetX,targetY))/650;
                    targetX+=(Roll(1001)-500)*error/500;
                    rise=Math.Max(110,rise+(Roll(1001)-500)*error/750);
                }
                if(human && action==MatchAction.Shoot)
                {
                    StrikeContact(ref speed);
                    if(overhit)
                    {
                        // Carry the miss through normal flight, including blocks and restarts.
                        int side=shotSide==0 ? (leftFoot ? -1 : 1) : Math.Sign(shotSide);
                        targetX=d*side*5350;
                        targetY=d*52111;
                        underhit=false;
                    }
                }
                else overhit=false;
                receiver=-1;
            }
            else
            {
                passes[team]++;
                if(owner==User && OnPitch) userPasses++;
                receiver=specified>=0 ? specified : Outlet(action==MatchAction.Through);
                if (specified<0 && (action==MatchAction.Low || AerialDelivery(action) || action==MatchAction.Cutback))
                {
                    int runner=action==MatchAction.Cutback ? CutbackRunner() : team*11+8;
                    receiver=runner>=0 ? runner : team*11+9;
                }
                if (specified<0 && scenario==Situation.ThroughBall && action==MatchAction.Through && owner==User) receiver=8;
                if (specified<0 && restart==Restart.Throw && action==MatchAction.Pass) receiver=team*11+7;
                if (receiver==owner || cards[receiver]>=2) receiver=Outlet(false);
                var goal=observedDelivery ?? At(squad[receiver],PassDrill.Reaction);
                bool intoSpace=human && specified>=0 && (passAxisXV1!=0 || passAxisYV1!=0) &&
                    !AimsAtFeet(receiver,passAxisXV1,passAxisYV1);
                if(intoSpace)
                    goal=PadDestination(goal);
                targetX=goal.X; targetY=goal.Y;
                if(action==MatchAction.Through) { if(!intoSpace) targetY+=d*throughLead; speed=ThroughSpeed; }
                if(human && specified>=0 && passWeight>0) speed=passWeight==1 ? 210 : passWeight==3 ? 405 : speed;
                if(action==MatchAction.Loft || action==MatchAction.Clear) { rise=3300; speed=310; }
                if(action==MatchAction.Clear) targetY+=d*15000;
                if(action==MatchAction.Lob) { rise=2800; speed=330; }
                if(action==MatchAction.Driven) { rise=850; speed=425; }
                if(action==MatchAction.Early)
                {
                    rise=2100; speed=355;
                    // Lead the runner towards goal only on assisted deliveries.
                    if(!intoSpace) targetY=d*Math.Min(51900,targetY*d+ThroughLead);
                }
                if(action==MatchAction.Low) speed=380;
                if(action==MatchAction.Cutback)
                {
                    int drop=Practice || restart!=Restart.None ? 6500 : Math.Clamp((y-targetY)*d,BackMin,BackMax);
                    targetY=y-d*drop;
                }
                if(strikeFoot!=Boot.Auto) speed=speed*(200-WeakPenalty)/200;
                if(human && specified>=0 && deliveryPower>0)
                    speed=speed*(50+deliveryPower)/125;
                PlaceDelivery(action,human);
            }
            duration=Math.Max(1,(Distance(Ball,new Point(targetX,targetY))+speed-1)/speed);
            if(airLoss>0) duration=duration*1000/(1000-airLoss);
            returningV1=ChoosingRun && owner==ReturnPartner && receiver==User && action==MatchAction.Pass;
            bool overlap=receiver==1 && (action==MatchAction.Pass || action==MatchAction.Through) &&
                (targetX-x)*d>1000 && (targetY-y)*d>1000 && x*d>WideChannel;
            bool shortPass=action==MatchAction.Pass && receiver>0 && receiver<11 && GapTo(receiver)<=LinkRange;
            bool link=!Practice && human && restart==Restart.None && (shortPass || overlap);
            returnPartnerV1=link ? receiver : 0;
            returnRunUntil=link ? tick+duration+ReturnTicks : 0;
            returnCalledV1=false;
            ClearPreparedTouch();
            readIncoming=returningV1 || PlayerOutlet && receiver==User &&
                (action==MatchAction.Pass || action==MatchAction.Through) && PositiveRun(d);
            RecordDuty();
            flankV1.actor=0;
            ReleaseMovement();
            lastKicker=owner; flight=0; owner=-1; restart=Restart.None; shield=inAir=false;
            Log(shot ? (human ? method.ToString()+" shot" : "Shot") : action.ToString());
        }

        void EndKick(bool goal)
        {
            penKicks[team]++;
            if(goal) penGoals[team]++;
            int left0=Math.Max(0,5-penKicks[0]),left1=Math.Max(0,5-penKicks[1]);
            bool complete=penKicks[0]+penKicks[1]<=10 ?
                penGoals[0]>penGoals[1]+left1 || penGoals[1]>penGoals[0]+left0 :
                penKicks[0]==penKicks[1] && penGoals[0]!=penGoals[1];
            if(complete) { finished=true; Log("Shootout complete"); return; }
            Penalty(1-team);
        }

        // Use only observations up to contact. A shot aimed at either corner must
        // leave a set keeper in the same pose through the reaction interval.
        // Near goal a six-tick planning interval can consume the whole save window.
        // Use only the launch position and the observed ball path, never the aim.
        const int CloseRange=14000, SetReach=650, DiveReach=1500;
        // Lateral disagreement between the most recent stride of the ball and
        // its average path. Saved so a mid-flight reload preserves the read.
        public int observedTurnV1;
        bool CloseOpenShot => shot && launchRestart==Restart.None && !penalties &&
            Distance(new Point(originX,originY),new Point(0,Direction(team)*52111))<=CloseRange;
        // Even a lower-rated keeper can begin a reaction within 13 ticks.
        int ReactionTicks(int slot) => PassDrill.Reaction-Math.Max(-1,KeeperDelta(slot,1)/12);

        void CloseKeeperStep(int slot)
        {
            ref var keeper=ref squad[slot];
            int px=keeper.x,py=keeper.y,speed=0;
            ReadShot(slot,ref px,ref py,ref speed);
            var target=new Point(px,py);
            var here=At(keeper);
            var step=here.Towards(target,speed,Distance(here,target));
            keeper.vx=step.X-keeper.x; keeper.vy=step.Y-keeper.y;
            keeper.faceX=x-keeper.x; keeper.faceY=y-keeper.y;
        }

        void ReadShot(int i,ref int px,ref int py,ref int speed)
        {
            if (flight<ReactionTicks(i)+(CloseOpenShot ? 0 : 1))
            {
                px=squad[i].x;
                py=squad[i].y;
                return;
            }
            int d=Direction(i/11);
            int closing=Math.Max(1,Math.Abs(y-originY));
            int ticksLeft=Math.Abs(squad[i].y-y)*flight/closing;
            // Read the observed path farther ahead when there is time for a lateral step.
            int horizon=Math.Min(Practice ? 6 : 9,ticksLeft);
            px=Math.Clamp(x+(x-originX)*horizon/flight,-3540,3540);
            py=-d*50600;
            // Footwork varies by fixture and contact, independent of hidden aim or power.
            int readiness=(int)((uint)unchecked(seed*2654435761L+(tick-flight)*7919L)%41);
            if(CloseOpenShot)
            {
                // Plant on the current line and drive laterally towards the crossing.
                py=squad[i].y;
                // Take adjustment steps while a bending flight is still changing
                // the crossing estimate. No knowledge of the selected technique.
                speed=48+readiness*5/2;
                if(observedTurnV1>45) speed=Math.Min(speed,36+readiness/2);
                return;
            }
            speed=lastKicker==User && airLoss>0 ? 34+readiness : 74;
            // A set keeper can push off explosively late in a close-range flight.
            // Use observed closing speed, never the requested goal coordinates.
            if(lastKicker==User && airLoss>0 && ticksLeft<=14 && flight<=35)
                speed+=readiness*3/2;
        }

        bool TryParry(int i,Point before)
        {
            var keeper=At(squad[i]);
            int pace=Distance(before,Ball);
            int lateral=x-keeper.X;
            keeperIndex=i;
            saveTick=tick; saveHeight=height; saveOffset=lateral;
            keeperSide=Math.Sign(lateral);
            int hands=KeeperDelta(i,0);
            bool stretched=Math.Abs(lateral)>740+hands*4 || height>1850+hands*5;
            if (!stretched && pace<=435+hands*2)
            {
                keeperOutcome=KeeperOutcome.Caught;
                catches++;
                return false;
            }

            // The direction comes from visible contact geometry, never runner locations.
            if (keeperSide==0) keeperSide=x>=before.X ? 1 : -1;
            int push=Math.Clamp(pace*9,2600,5400);
            keeperOutcome=KeeperOutcome.Parried;
            parries++;
            recovery[i]=tick+(stretched ? 54 : 38);
            StartRebound(i);
            targetX=x+keeperSide*push;
            targetY=y-Direction(team)*(1800+push/3);
            rise=550; duration=28;
            Log("Parried");
            return true;
        }

        void StartRebound(int contact)
        {
            finalReceiverV1=0;
            reboundShooter=lastKicker; strikeX=originX; strikeY=originY; contactFlight=flight;
            loose=true; shot=false; receiver=-1; lastKicker=contact; flight=0;
            originX=x; originY=y; launchHeight=height; bend=0;
            underhit=chipped=false;
        }

        const int BlockPace=350, BlockRecovery=18;
        bool DeflectShot(int i,Point before)
        {
            int pace=Distance(before,Ball);
            if(Practice || pace<BlockPace) return false;
            // A struck shin or body sends the ball back off the facing surface.
            int offset=x-squad[i].x;
            blockTick=tick; blocker=i; blockHeight=height;
            blockSide=Math.Sign(offset);
            if(blockSide==0) blockSide=x>=before.X ? 1 : -1;
            int travel=Math.Clamp(pace*8,2400,4600);
            int glance=Math.Clamp(Math.Abs(offset),100,650);
            recovery[i]=tick+BlockRecovery;
            StartRebound(i);
            targetX=x+blockSide*travel*glance/700;
            targetY=y-Direction(team)*travel*(1100-glance)/1000;
            rise=Math.Clamp(height/3+pace/2,180,750);
            duration=22;
            Log("Shot deflected");
            return true;
        }

        void ResolveFlight()
        {
            int d=Direction(team);
            var before=Ball;
            flight++;
            long arc=4L*flight*(duration-flight);
            long square=(long)duration*duration;
            // A poked ball skids fastest at impact. Retain the endpoint
            // and arrival tick so the chasing players can still contest it.
            int AdvanceAxis(int start,int end) => start+(end-start)*flight/duration+
                (loose && poked ? (int)((long)(end-start)*arc/(8*square)) : 0)+
                (shot ? (int)((long)(end-start)*airLoss*arc/(4000*square)) : 0);
            x=AdvanceAxis(originX,targetX)+(int)(bend*arc/square);
            y=AdvanceAxis(originY,targetY);
            if(shot) observedTurnV1=Math.Abs(x-before.X-(x-originX)/flight);
            height=shot ? rise*flight/duration+(int)(9810L*flight*(duration-flight)/(2*Hz*Hz)) :
                (int)(rise*arc/square);
            if(shot && chipped)
                height+=(int)(1800*arc/square);
            height+=launchHeight*(duration-flight)/duration;
            if(shot && airLoss>0) height=Math.Max(0,height);
            if(lastMove==MatchAction.Loft && rise>0) height+=1250*flight/duration;
            int winner=-1,earliest=int.MaxValue;
            for(int i=0;i<22;i++)
            {
                if(touchRace && i==lastKicker && flight<duration) continue;
                if (cards[i]>=2 || recovery[i]>tick || i==lastKicker && !poked && !touchRace && !LiveBlock || shot && i/11==team) continue;
                // A keeper distributing from the hands releases above the immediate press.
                if(!loose && lastKicker%11==0 && flight<PassDrill.Reaction && i/11!=team) continue;
                bool keeper=i%11==0 && Math.Abs(squad[i].x)<20160 && squad[i].y*Direction(i/11)<-35500;
                if (height>(keeper ? 2350 : 1910)) continue;
                int reach=keeper ? 1260 : 650+ReceiveAllowance(i);
                if(i==User && Manual && team!=0 && !keeper) reach=InterceptionReach;
                if(keeper && shot && (!Practice || CloseOpenShot))
                {
                    // Until he can react, only contact within his set stance counts.
                    int extension=Math.Clamp(flight-ReactionTicks(i),0,10);
                    reach=CloseOpenShot ? Math.Min(DiveReach,SetReach+104*extension) : SetReach+61*extension;
                }
                if(keeper && shot && (airLoss>0 || !Practice))
                    reach-=Math.Clamp((height-1500)/2,0,420);
                var pos=At(squad[i]);
                if(Math.Abs(pos.X-x)>reach+650 || Math.Abs(pos.Y-y)>reach+650) continue;
                int dx=x-before.X,dy=y-before.Y;
                int t=(int)Math.Clamp(((long)(pos.X-before.X)*dx+(long)(pos.Y-before.Y)*dy)*1024/
                    Math.Max(1,dx*dx+dy*dy),0,1024);
                var closest=new Point(before.X+dx*t/1024,before.Y+dy*t/1024);
                if (closest.SquaredDistance(pos)>(long)reach*reach || t>=earliest) continue;
                earliest=t; winner=i;
            }
            // A single-kick drill stops after the keeper pushes the ball clear.
            // League penalties still allow a live follow-up and shootouts use EndKick.
            if(scenario==Situation.Penalty && loose && keeperOutcome==KeeperOutcome.Parried &&
                (winner>=0 || flight>=duration))
            {
                finished=true;
                Log("Parried");
                return;
            }
            if(winner>=0)
            {
                if(lastKicker==User && winner>=11 && !poked && (!shot || penalties))
                    Signal(shot ? Setback.Save : touchRace ? Setback.HeavyTouch : Setback.Interception,winner);
                if(penalties) { EndKick(false); return; }
                if(lastKicker==User && (offside&(1<<winner))!=0) Signal(Setback.Offside,winner);
                if ((offside&(1<<winner))!=0)
                { SetPiece(Restart.Indirect,1-team,x,y,(1-team)*11+4); Log("Offside"); return; }
                bool aerial=height>950;
                bool supplied=!loose && !shot && !touchRace && !poked && lastKicker==User &&
                    OnPitch && winner/11==team && winner!=User;
                if(supplied) completed++;
                if (!shot && !poked && lastKicker==User && OnPitch && winner/11!=team) losses++;
                if (shot && winner%11==0 && TryParry(winner,before)) return;
                if(shot && winner%11!=0 && DeflectShot(winner,before)) return;
                if(shot && lastKicker==User && winner>=11)
                    Signal(winner%11==0 ? Setback.Save : Setback.Block,winner);
                if(touchRace && lastKicker<0 && winner>=11) Signal(Setback.HeavyTouch,winner);
                if(FollowingShot && winner>=11 && !Practice)
                    Signal(Setback.ReboundCleared,winner);
                bool collected=loose,fromPoke=poked,fromTouch=touchRace;
                bool screened=winner==User && team==1 && !loose && receiver==11 && challenged;
                if(screened) screens++;
                Log(shot ? (winner%11==0 ? "Saved" : "Blocked") :
                    winner/11!=team ? "Intercepted" : aerial ? "Aerial duel" : "Received");
                int contactHeight=height;
                int delivery=winner==User && team==0 && lastKicker!=User && !collected && !shot && !aerial ? Distance(before,Ball) : 0;
                Claim(winner); inAir=aerial && winner%11!=0;
                arrivalSpeedV1=delivery;
                cutbackReceiptV1=!collected && lastMove==MatchAction.Cutback && winner/11==lastKicker/11;
                if(supplied && lastMove!=MatchAction.Clear) finalReceiverV1=squad[winner].id;
                if(TouchPrepared)
                {
                    // The swept contact chose the winner first. Keep the normal
                    // aerial decision if the delivery arrived above boot height.
                    if(!inAir && Manual && !delegated && readIncoming)
                    {
                        ExecuteReceipt();
                    }
                    ClearPreparedTouch();
                }
                if(inAir) height=contactHeight;
                if(screened) Log("Return intercepted");
                if(fromTouch) Log(regathered ? "Touch recovered" : "Race lost");
                else if(fromPoke) Log(team==0 ? "Poke recovered" : "Runner recovered");
                else if(collected) Log(secondChance ? "Rebound won" : "Rebound cleared");
                return;
            }
            if(Math.Abs(y)>52110)
            {
                if(Math.Abs(x)<3550 && height<2330 && shot)
                {
                    if(penalties) { EndKick(true); return; }
                    keeperOutcome=KeeperOutcome.Beaten;
                    Stoppage(); goals[team]++;
                    if(finalReceiverV1!=0 && team==0 && lastKicker>=0 && squad[lastKicker].id==finalReceiverV1)
                        assistsV1++;
                    finalReceiverV1=0;
                    if(lastKicker==User && OnPitch)
                    {
                        scored++;
                        if(!delegated && lastMove==MatchAction.Shoot)
                        {
                            if(method==ShotMethod.Finesse) successfulMoves|=TechniqueBook.Bit(Technique.Curl);
                            if(method==ShotMethod.Chip) successfulMoves|=TechniqueBook.Bit(Technique.Chip);
                        }
                    }
                    Log("Goal · "+squad[team*11].team);
                    celebrate=true; hold=Hz*2; shot=false; duration=0;
                    return;
                }
                // SetPiece resets the flight. Keep the same verdict for the live cue and result.
                bool aboveBar=height>=2330;
                if(lastKicker==User)
                    Signal(shot ? (aboveBar ? Setback.Over : Setback.Wide) : touchRace ? Setback.HeavyTouch : Setback.PassOut);
                if(penalties) { EndKick(false); return; }
                bool wide=shot;
                int attacking=y*Direction(0)>0 ? 0 : 1;
                if(lastKicker/11==attacking) SetPiece(Restart.GoalKick,1-attacking,0,46500*Math.Sign(y),(1-attacking)*11);
                else SetPiece(Restart.Corner,attacking,34000*(x<0 ? -1 : 1),52000*Math.Sign(y),attacking*11+6);
                if(wide) { keeperOutcome=KeeperOutcome.Wide; Log(aboveBar ? "Over the bar" : "Shot wide"); }
                return;
            }
            if(Math.Abs(x)>34110)
            {
                if(lastKicker==User) Signal(shot ? Setback.Wide : touchRace ? Setback.HeavyTouch : Setback.PassOut);
                int side=1-lastKicker/11; SetPiece(Restart.Throw,side,34000*Math.Sign(x),y,side*11+5); return; }
            if(flight>=duration)
            {
                if(shot && underhit && lastKicker==User) Signal(Setback.Short);
                if(shot && underhit) { shot=false; loose=true; Log("Shot falls short"); }
                int a=Nearest(0,Ball),b=Nearest(1,Ball);
                int closest=At(squad[a]).SquaredDistance(Ball)<=At(squad[b]).SquaredDistance(Ball) ? a : b;
                // Leave the ball live. The next contact must pass the same eligibility,
                // reach, recovery and offside checks as a ball in motion.
                originX=targetX=x; originY=targetY=y; rise=bend=launchHeight=0;
                flight=0; duration=1; receiver=closest; lastKicker=-1;
            }
        }

        // One defender engages. Cover protects the central route to goal.
        const int FarPostWidth=6500, FarPostDepth=42300, WideChannel=11500, RunStart=16500;
        const int StandOff=1750, CoverDepth=5200;
        const int ChallengeInterval=72, TouchReach=720, ChallengePercent=11;
        const int PressStart=98, PressDuration=24, PressOdds=13;
        const int ReleaseAfter=175, ReleaseBy=340, BlockedLanePenalty=42000;
        const int BoxFoulOdds=35, FoulOdds=3;
        // Stable for the whole possession, including a mid-press save.
        bool StepIn => age>=PressStart && age<PressStart+PressDuration &&
            unchecked(seed+tick-age)%PressOdds==0;
        public int nextChallenge;
        bool LiveControl => owner==User && Manual && !delegated && carryUntil>=tick;
        bool Containing => !Practice && owner>=0 && owner%11!=0 && !LiveControl;
        bool GoalSide(int slot) => (squad[slot].y-y)*Direction(team)>=-200;

        const int ReadDeliveryTicks=18, InterceptStride=98, InterceptReach=650;
        const int ForecastTicks=30, TurnTicks=6, MarkDepth=1700, InsideChannel=19000;
        const int BoxThreatLine=26000;

        const int ThroughRead=12, ThroughForecast=48, CoverRadius=13000;
        bool ReadingThrough => !Practice && owner<0 && !shot && !loose && launchRestart==Restart.None &&
            lastMove==MatchAction.Through && flight>=ThroughRead && rise==0 && height<=550 &&
            y*Direction(team)>10000 && (y-originY)*Direction(team)>0;

        bool CanRecover(int i) => cards[i]<2 && recovery[i]<=tick && !(i==User && Manual && !delegated);

        // Pick a visible forward run near the travelled line. Never read the intended recipient.
        int TrackThrough(int interceptor,out Point mark)
        {
            mark=Ball;
            if(!ReadingThrough) return -1;
            int d=Direction(team),best=-1,priority=0;
            for(int j=team*11+1;j<team*11+11;j++)
            {
                var a=squad[j];
                int ahead=(a.y-y)*d;
                if(cards[j]>=2 || recovery[j]>tick || j==lastKicker || ahead<0 || ahead>OfferRange) continue;
                int offset=Math.Abs(a.x-x-(int)((long)(x-originX)*(a.y-y)/(y-originY)));
                if(offset>5000) continue;
                int value=6000+Math.Max(0,a.vy*d)*20-offset-ahead/6;
                if(value<=priority) continue;
                priority=value;
                mark=new Point(a.x*9/10,a.y+d*MarkDepth);
            }
            if(priority==0) return -1;
            int closest=CoverRadius;
            for(int i=(1-team)*11+1;i<(2-team)*11;i++)
            {
                if(i==interceptor || !CanRecover(i)) continue;
                int gap=Distance(At(squad[i]),mark);
                if(gap>=closest) continue;
                best=i; closest=gap;
            }
            return best;
        }

        // Read the travelled line of a ground delivery. Only one outfielder steps out.
        int ReadGroundPass(out Point meet)
        {
            meet=Ball;
            if(Practice || owner>=0 || loose || shot || launchRestart!=Restart.None ||
                flight<ReadDeliveryTicks && !ReadingThrough || height>550 || rise!=0) return -1;
            int d=Direction(team);
            bool wide=(lastMove==MatchAction.Cutback || lastMove==MatchAction.Low) &&
                d*originY>BoxThreatLine && Math.Abs(originX)>WideChannel;
            bool inside=(lastMove==MatchAction.Pass || lastMove==MatchAction.Through) &&
                y*d>BoxThreatLine && Math.Abs(x)<18000 && (y-originY)*d>0;
            bool through=ReadingThrough;
            if(!wide && !inside && !through) return -1;
            int side=1-team,remaining=duration-flight;
            for(int dt=6;dt<remaining && dt<=(through ? ThroughForecast : ForecastTicks);dt+=6)
            {
                meet=new Point(x+(x-originX)*dt/flight,y+(y-originY)*dt/flight);
                int best=-1;
                long closest=long.MaxValue;
                for(int i=side*11+1;i<side*11+11;i++)
                {
                    if(!CanRecover(i)) continue;
                    int stride=through ? TopSpeed(i) : InterceptStride;
                    int limit=dt*stride+InterceptReach;
                    var defender=squad[i];
                    long gap=At(defender).SquaredDistance(meet);
                    if(gap>=closest || gap>=(long)limit*limit) continue;
                    int approach=(meet.X-defender.x)*defender.vx+(meet.Y-defender.y)*defender.vy;
                    if(approach<0)
                    {
                        int reach=limit-TurnTicks*stride;
                        if(gap>(long)reach*reach) continue;
                    }
                    best=i; closest=gap;
                }
                if(best>=0) return best;
            }
            return -1;
        }

        const int ChannelWidth=10500, ChannelLead=9500, CheckBehind=4200, LineBuffer=900;
        const int TrackRadius=12000, TrackLead=2200;

        const int RunBias=12;
        int RunPreference(int slot)
        {
            int id=squad[slot].id;
            int ability=RatingOrDefault(burst,id)+RatingOrDefault(pace,id);
            if(footballers==null || id<1 || id>footballers.Length || string.IsNullOrEmpty(footballers[id-1]))
                return ability;
            // Career identities survive transfers. Never use platform string hashes or consume a match roll.
            int tendency=0;
            foreach(char c in footballers[id-1]) tendency=(tendency*31+c)%(2*RunBias+1);
            return ability+tendency-RunBias;
        }

        // Allocate once before moving either side. Keep a short outlet if one midfielder is missing.
        int ChannelRunner()
        {
            if(Practice || owner<0 || owner%11==0 || restart!=Restart.None || Math.Abs(x)>WideChannel)
                return -1;
            int d=Direction(team), progress=y*d;
            if(progress<RunStart || progress>=FinishDepth || OnsideLimit(team)<=progress+LineBuffer) return -1;
            int left=team*11+7,right=team*11+9;
            if(!Available(left) || !Available(right)) return -1;
            int preference=RunPreference(left)-RunPreference(right);
            if(preference==0) return x*d>=0 ? left : right;
            return preference>0 ? left : right;
        }

        void Plan()
        {
            int elapsed=Math.Clamp(tick-lastPlanTick,1,6);
            lastPlanTick=tick;
            bool driving=owner==User && Manual && !delegated && carryUntil>=tick &&
                (lastMove==MatchAction.Carry || lastMove==MatchAction.Feint && tick>=feintUntil);
            bool steering=Manual && !delegated && (steerX!=0 || steerY!=0);
            int press=Nearest(1-team,Ball);
            var landing=new Point(targetX,targetY);
            int runner=loose ? Nearest(team,landing) : -1;
            int challenger=loose ? Nearest(1-team,landing,poked ? -1 : lastKicker) : -1;
            int cover=Nearest(1-team,Ball,press);
            bool supporting=Coordinate(ref press,ref cover,out var help);
            bool tracking=ReadCarrier(press,out var approach);
            int interceptor=ReadGroundPass(out var meet);
            int marker=TrackThrough(interceptor,out var mark);
            bool wideFlight=!Practice && !shot && !loose && owner<0 && launchRestart==Restart.None &&
                Math.Abs(originX)>WideChannel && originY*Direction(team)>BoxThreatLine;
            int channel=ChannelRunner();
            // Snapshot the winger before either flank is replanned.
            var wingPlan=ReadFlank(press,cover);
            bool contain=Containing;
            // Capture the incoming stride before either side is replanned.
            int leadX=contain ? squad[owner].vx*6 : 0;
            int leadY=contain ? squad[owner].vy*6 : 0;
            for(int i=0;i<22;i++)
            {
                int side=i/11,k=i%11,d=Direction(side);
                ref var a=ref squad[i];
                if (cards[i]>=2 || recovery[i]>tick) { a.vx=a.vy=0; continue; }
                bool attack=side==team;
                int depth=Depth[k];
                if(!attack && (k==6 || k==10)) depth=1;
                if(!attack && k==5) depth=-12;
                int px=Width[k]*d*(attack ? 1000 : 780)+x/5;
                int py=depth*d*1000+y/2+(attack ? 1500 : -5800)*d;
                // Check towards midfield in possession. Live steering and ball races override this base shape.
                if(i==User && Manual && widePlaymakerV1 && attack && !Practice)
                {
                    px=InsideChannel*d+x/5;
                    py=Depth[9]*d*1000+y/2+1500*d;
                }
                if(!Practice && !shot && !loose && k!=0)
                {
                    int intent=Intent(side);
                    if(attack && (k==6 || k==10) && !(i==User && Manual && widePlaymakerV1))
                    {
                        int lane=WingLane(side);
                        if(intent>0 && y*d>RunStart) lane=Math.Min(lane,intent==2 ? 10500 : 15500);
                        px=Math.Sign(Width[k])*d*lane+x/5;
                    }
                    if(k>=5) py+=d*intent*(attack ? 2100 : 1500);
                    if(!attack && (k==3 || k==4)) py+=d*intent*700;
                }
                if(attack && (k==1 || k==2) && Math.Sign(px)==Math.Sign(x))
                {
                    py+=d*(Practice ? 10800 : 10800+Intent(side)*2500);
                    int wingerSlot=side*11+(k==1 ? 6 : 10);
                    if(!Practice && Intent(side)>=0 && y*d>RunStart && Math.Abs(x)>WideChannel && !shot && !loose &&
                        (owner==wingerSlot || receiver==wingerSlot || owner==i || receiver==i))
                    {
                        px=Math.Sign(x)*OutsideLane;
                        py=d*Math.Min(OnsideLimit(side)-900,y*d+11500);
                    }
                }
                if(!Practice && attack && Math.Abs(x)>WideChannel && y*d>RunStart)
                {
                    // One late runner. Leave the other midfielder behind the attack.
                    if(k==(x*d>0 ? 9 : 7) && y*d>26000)
                    {
                        px=Math.Sign(x)*5500;
                        int arrival=Math.Min(40000,y*d-BackMin-LineBuffer);
                        py=d*Math.Min(OnsideLimit(side)-LineBuffer,Math.Max(y*d-SupportDepth,arrival));
                    }
                    int partner=side*11+(k==6 ? 1 : 2);
                    if((k==6 && x*d>0 || k==10 && x*d<0) && lastKicker==i &&
                        (owner==partner || receiver==partner))
                    {
                        px=Math.Sign(x)*12000;
                        py=d*Math.Min(OnsideLimit(side)-900,y*d+5500);
                    }
                }
                if(!Practice && attack && (k==6 || k==10) && y*d>RunStart &&
                    x*Math.Sign(Width[k])*d < -WideChannel)
                {
                    // The near winger supplies width. The far winger attacks the back post.
                    px=Math.Sign(Width[k])*d*FarPostWidth;
                    py=d*Math.Min(FarPostDepth,OnsideLimit(side)-900);
                }
                if(attack && k==8 && Math.Abs(x)>18000 && y*d>22000)
                {
                    px=Math.Sign(x)*3400;
                    // Hold the near-post run level with the defence until the ball is released.
                    py=d*(Practice || owner<0 ? 44400 : Math.Min(44400,OnsideLimit(side)-LineBuffer));
                }
                if(channel>=0 && attack && (k==7 || k==9))
                {
                    px=Math.Sign(Width[k])*d*ChannelWidth;
                    py=i==channel ? d*Math.Min(OnsideLimit(side)-LineBuffer,y*d+ChannelLead) : y-d*CheckBehind;
                }
                if(channel>=0 && !attack && k==5 && i!=press && i!=cover &&
                    Distance(At(a),At(squad[channel]))<=TrackRadius)
                {
                    // Stay inside the runner and goal-side. Press and cover retain priority.
                    px=squad[channel].x*4/5;
                    py=squad[channel].y-d*TrackLead;
                }
                bool markBox=!attack && (wideFlight ||
                    contain && Math.Abs(x)>WideChannel && y*d< -BoxThreatLine);
                int flank=wideFlight ? originX : x;
                if(markBox && (k==3 || k==4) && i!=press && i!=cover)
                {
                    // The ball-side centre back takes the striker, the other tracks the far run.
                    bool near=Math.Sign(Width[k]*d)==Math.Sign(flank);
                    int slot=team*11+(near ? 8 : flank*d<0 ? 10 : 6);
                    var threat=squad[slot];
                    if(cards[slot]<2 && -threat.y*d>BoxThreatLine && Math.Abs(threat.x)<18000)
                    {
                        px=threat.x+Math.Clamp((flank-threat.x)/5,-600,600);
                        py=threat.y-d*MarkDepth;
                    }
                }
                if(markBox && k==5 && i!=press && i!=cover)
                {
                    // The holding midfielder screens the late run from the goal side.
                    int lateSlot=team*11+(flank*d<0 ? 9 : 7);
                    var late=squad[lateSlot];
                    if(cards[lateSlot]<2)
                    {
                        px=(px+2*late.x)/3;
                        py=(py+2*(late.y-d*1500))/3;
                    }
                }
                if((contain || wideFlight) && !attack && (k==1 || k==2) && i!=press)
                {
                    // The opposite shirt on this flank runs in the other direction.
                    int wing=team*11+(k==1 ? 10 : 6);
                    var winger=squad[wing];
                    if(cards[wing]<2 && -winger.y*d>BoxThreatLine && Math.Abs(winger.x)<InsideChannel &&
                        (!markBox || Math.Sign(winger.x)==Math.Sign(flank)))
                    {
                        px=winger.x-Math.Clamp(winger.x/6,-1400,1400);
                        py=winger.y-d*1400;
                    }
                    else if(cards[wing]<2 && Math.Abs(winger.x)>14000)
                    {
                        px=(px+2*winger.x)/3;
                        py=(py+winger.y-d*3000)/2;
                    }
                }
                if(i==wingPlan.slot) { px=wingPlan.x; py=wingPlan.y; }
                if(!attack && i==cover)
                {
                    px=contain ? x-Math.Clamp(x/3,-4400,4400) : x/2;
                    py=y-d*(contain ? CoverDepth : 5400);
                }
                px=Math.Clamp(px,-30600,30600); py=Math.Clamp(py,-46700,46700);
                int speed=Math.Max(78,90-tired[i]/900000);
                if(k==0)
                {
                    px=Math.Clamp(x/4,-3250,3250);
                    px=px*(100+KeeperDelta(i,3)/2)/100;
                    py=-d*(Math.Abs(y)>37000 ? 49700 : 45900);
                    speed=65+KeeperDelta(i,3)/3;
                }
                if (!attack && k==0 && owner>=0 && d*y< -44000) { px=x; py=y; speed=100; }
                if(k==0 && !attack && shot)
                {
                    if(CloseOpenShot) continue;
                    ReadShot(i,ref px,ref py,ref speed);
                }
                if (i==press && !attack && k!=0 && (owner<0 || owner%11!=0))
                {
                    px=x; py=y; speed=94;
                    if(!Practice && LiveControl && !GoalSide(i) && Distance(At(a),Ball)<2400)
                    {
                        // Recover to a shoulder before challenging a player moving away.
                        px+=a.x<x ? -600 : 600;
                        py-=d*900;
                    }
                    int radius=PressRadius(side);
                    int gap=Distance(At(a),Ball);
                    // Close an exposed reception, then jockey again once the carrier settles.
                    bool trigger=contain && age<PressDuration && gap>2600 && gap<=radius && GoalSide(i) &&
                        (height>250 || squad[owner].faceY*d>0 || Math.Abs(x)>27500);
                    if(trigger)
                    {
                        px-=Math.Clamp(x/14,-800,800);
                        speed=Math.Min(TopSpeed(i),108);
                    }
                    if(contain && !trigger && !(StepIn && GoalSide(i)))
                    {
                        // Shade inside and match the carrier's stride instead of running through him.
                        px-=Math.Clamp(x/12,-650,650);
                        py-=d*StandOff;
                        if(gap<radius)
                        {
                            // Plan six ticks at a time. Track a moving target without overshooting.
                            px+=leadX;
                            py+=leadY;
                            if(!GoalSide(i) && gap<2800)
                                px+=a.x<x ? -1500 : 1500;
                            speed=Math.Min(speed,Distance(At(a),new Point(px,py))/6);
                        }
                    }
                }
                if (i==runner || i==challenger) { px=landing.X; py=landing.Y; speed=112; }
                if(i==interceptor)
                {
                    px=meet.X; py=meet.Y;
                    speed=Math.Min(ReadingThrough ? TopSpeed(i) : InterceptStride,Distance(At(a),meet)/6);
                }
                if(i==marker)
                {
                    px=mark.X; py=mark.Y;
                    speed=Math.Min(TopSpeed(i),Distance(At(a),mark)/6);
                }
                if(i==receiver)
                {
                    bool adjusting=lastMove==MatchAction.Through && deliverySpread>0 && flight<ThroughRead;
                    px=adjusting ? requestedPassX : targetX;
                    py=adjusting ? requestedPassY : targetY;
                    speed=RunStride;
                }
                if(i==owner && k!=0)
                {
                    int lane=Math.Abs(a.x)>14000 ? 6000*Math.Sign(a.x) : 0;
                    px=lane; py=d*52000; speed=57;
                    if(contain && GoalSide(press) && Distance(At(squad[press]),Ball)<2600)
                    {
                        px=Math.Abs(x)>30000 ? x-Math.Sign(x)*3000 :
                            x+(squad[press].x>x ? -3000 : 3000);
                        py=y+d*1300;
                        speed=35;
                    }
                    // A goal-side jockey slows the carrier only inside the closing lane.
                    if(challenged && !delegated && lastMove==MatchAction.Contain &&
                        ChallengeGap<=ContainReach && (y-squad[User].y)*Direction(0)>0) speed=28;
                    if (i==User && carryUntil>=tick)
                    {
                        if (shield)
                        {
                            px=steering ? x+steerX*4 : 2*x-squad[press].x;
                            py=steering ? y+steerY*4 : 2*y-squad[press].y;
                            speed=38;
                        }
                        else if(lastMove==MatchAction.Cushion) { px=x; py=y; speed=0; }
                        else if(feintUntil>tick) { px=x; py=y; speed=0; }
                        else if(feintUntil>0)
                        {
                            int width=dribbleMove==DribbleMove.StopGo ? Math.Abs(carryX)*2 :
                                dribbleMove==DribbleMove.Cut ? 4200 : 3400;
                            int exitDepth=dribbleMove==DribbleMove.Cut ? 900 :
                                dribbleMove==DribbleMove.StopGo ? 4800 : 2800;
                            px=x+d*exitLane*width; py=y+d*exitDepth; speed=100;
                        }
                        else if(carryX!=0 || carryY!=0)
                        { px=x+carryX*d*10; py=y+carryY*d*10; }
                    }
                }
                bool reacting=i==feintMarker && MarkerCommitted;
                if(reacting)
                {
                    px=readX; py=readY;
                    int stride=feintRead==MarkerRead.Step ? 108 : feintRead==MarkerRead.Shift ? 85 : 54;
                    speed=Math.Min(stride,Distance(At(a),new Point(px,py))/6);
                }
                if(i==User && challenged && owner>=11 && !delegated)
                {
                    px=x; py=y-d*1250; speed=78;
                    if(lastMove==MatchAction.Screen)
                    {
                        var keeper=At(squad[11]);
                        var lane=Ball.Towards(keeper,1800,Distance(Ball,keeper));
                        px=lane.X; py=lane.Y; speed=108;
                    }
                    if(lastMove==MatchAction.Recover) { py=y-d*3500; speed=132; }
                    if(lastMove==MatchAction.Tackle && duelUntil>tick) { py=y; speed=105; }
                }
                // Complete the strike before chasing a rebound. Manual steering still wins.
                if(shot && i==lastKicker && i==User && Manual && !delegated)
                {
                    px=targetX; py=targetY;
                    speed=flight<18 ? 0 : flight<30 ? 36 : 72;
                }
                bool chasing=touchRace && (i==runner || i==challenger || i==receiver || i==press || i==User);
                if(touchRace && i==User) { px=landing.X; py=landing.Y; }
                bool closing=i==press && k!=0 && owner==User && (driving || steering && !shield)
                    && !reacting && !ShowingFeint;
                bool running=chasing || closing || i==User && (driving || LiveControl && shield);
                if(chasing || closing) speed=TopSpeed(i);
                if(supporting && i==cover)
                {
                    px=help.X; py=help.Y;
                    speed=Math.Min(TopSpeed(i),Distance(At(a),help)/6);
                    running=true;
                }
                if(closing && tracking)
                {
                    px=approach.X; py=approach.Y;
                    speed=Math.Min(speed,Distance(At(a),approach)/6);
                }
                if(i==14 && familyLaneV1!=0 && EntranceTrial && lessonAttempt==1 && owner==User)
                {
                    // Press into the reversed lane or drop to screen it, leaving the other exit open.
                    px=squad[User].x+familyLaneV1*(familyPressV1 ? 450 : 1800);
                    py=squad[User].y+(familyPressV1 ? 500 : 4200);
                }
                if(driving && i==User)
                {
                    int pull=lastMove==MatchAction.Feint && carryX==0 && carryY==0 ? 1000 :
                        Math.Min(1000,Distance(default,new Point(carryX,carryY)));
                    speed=CarrySpeed(pull);
                }
                if(i==User && steering && !ShowingFeint && !(owner==User && shield))
                {
                    px=a.x+steerX*10; py=a.y+steerY*10;
                    int pull=Math.Min(1000,Distance(default,new Point(steerX,steerY)));
                    int effort=(sprinting || touchRace) && CanSprint ? 100 : JogPercent;
                    speed=owner==User ? CarrySpeed(pull) : SprintSpeed*effort*pull/100000;
                    running=true;
                }
                if(i==User && Manual && !delegated && !CanSprint)
                    speed=Math.Min(speed,SprintSpeed*JogPercent/100);
                if(penalties || restart==Restart.Penalty)
                    if (k!=0) { a.vx=a.vy=0; continue; }
                var here=At(a);
                var target=new Point(px,py);
                var next=here.Towards(target,speed,Distance(here,target));
                int vx=next.X-a.x, vy=next.Y-a.y;
                bool recovering=i==marker || i==interceptor && ReadingThrough;
                if(running || recovering)
                {
                    var stride=Accelerate(i,new Point(vx,vy),elapsed,closing || recovering);
                    vx=stride.X; vy=stride.Y;
                }
                else if(i==User && Manual && heavyLegs)
                {
                    vx-=(vx-a.vx)*5/100;
                    vy-=(vy-a.vy)*5/100;
                }
                a.vx=vx; a.vy=vy;
                if (!(i==User && ControllingTouch) && (a.vx!=0 || a.vy!=0)) { a.faceX=a.vx; a.faceY=a.vy; }
                if(reacting || i==User && challenged && owner>=11 || contain && i==press)
                { a.faceX=x-a.x; a.faceY=y-a.y; }
            }
        }

        const int DeliveryLine=33700, DeliveryWidth=16200, OutsideLane=30200;
        const int BackMin=2500, BackMax=15500, SupportDepth=8500, BylineApproach=35500;
        const int BoxEntry=40000, ResetAfter=90, ReturnTicks=Hz*6/5;

        bool Available(int slot) => slot!=owner && cards[slot]<2 && recovery[slot]<=tick;

        public int CutbackRunner()
        {
            if(Practice || restart!=Restart.None) return team*11+9;
            int choice=-1,best=int.MinValue,d=Direction(team);
            for(int i=team*11+1;i<team*11+11;i++)
            {
                if(!Available(i) || (squad[i].y-y)*d>0) continue;
                var pos=At(squad[i],PassDrill.Reaction);
                int drop=(y-pos.Y)*d;
                if(drop<BackMin || drop>BackMax || Math.Abs(pos.X)>14000 || pos.Y*d<22000) continue;
                int gap=Distance(Ball,pos);
                if(LaneBlocked(pos,gap)) continue;
                int room=Distance(pos,At(squad[Nearest(1-team,pos)]));
                int value=Math.Min(room,6000)-Math.Abs(drop-SupportDepth)/2-Math.Abs(pos.X)/3;
                if(CutbackFinish(pos,room,d)) value+=FinishBonus;
                if(value>best) { best=value; choice=i; }
            }
            return choice;
        }

        int OverlapTarget()
        {
            int wing=owner%11,d=Direction(team);
            if(wing!=6 && wing!=10) return -1;
            int slot=team*11+(wing==6 ? 1 : 2);
            var pos=At(squad[slot],PassDrill.Reaction);
            if(!Available(slot) || (OffsideMask(team)&(1<<slot))!=0 ||
                (pos.Y-y)*d<1000 || (pos.X-x)*Math.Sign(x)<1000 ||
                Distance(pos,At(squad[Nearest(1-team,pos)]))<1800 ||
                LaneBlocked(pos,Distance(Ball,pos))) return -1;
            return slot;
        }

        void WideAttack()
        {
            int overlap=OverlapTarget();
            if(overlap>=0) { Launch(MatchAction.Pass,overlap); return; }
            int back=CutbackRunner();
            bool pressed=GapTo(Nearest(1-team,Ball))<3500;
            int depth=y*Direction(team);
            if(!pressed && depth<BoxEntry && age<ReleaseAfter) return;
            if(back>=0 && depth>BylineApproach && (pressed || depth>42000))
            { Launch(MatchAction.Cutback,back); return; }

            int far=CrossTarget(),nine=team*11+8;
            bool striker=Available(nine) && (OffsideMask(team)&(1<<nine))==0 &&
                squad[nine].y*Direction(team)>DeliveryLine;
            var target=At(squad[nine]);
            int room=Distance(target,At(squad[Nearest(1-team,target)]));
            if(striker && room>1300 && !LaneBlocked(target,GapTo(nine)))
            { Launch(MatchAction.Low,nine); return; }
            if(far>=0 || striker && !pressed && room>900)
            { Launch(MatchAction.Loft,far>=0 ? far : nine); return; }
            if(back>=0 && depth>BylineApproach) { Launch(MatchAction.Cutback,back); return; }
            // Let runners arrive. If the box stays closed, recycle possession.
            if(age>=(pressed ? ResetAfter : ReleaseAfter)) Launch(MatchAction.Pass);
        }

        int CrossTarget()
        {
            // Only switch away from the striker for a reachable, onside runner in more space.
            int runner=team*11+(x*Direction(team)<0 ? 6 : 10);
            int beyond=OffsideMask(team);
            var far=At(squad[runner]);
            if(cards[runner]>=2 || recovery[runner]>tick || Math.Abs(far.X)>14000 ||
                far.Y*Direction(team)<33000 || (beyond&(1<<runner))!=0) return -1;
            int striker=team*11+8;
            var near=At(squad[striker]);
            int room=Distance(far,At(squad[Nearest(1-team,far)]));
            if(cards[striker]>=2 || (beyond&(1<<striker))!=0 ||
                room>Distance(near,At(squad[Nearest(1-team,near)]))+1000) return runner;
            return -1;
        }

        const int GoalLine=52111, FinishWidth=12000, FinishDepth=40000;
        const int GoalChannel=2300, ClosePressure=1600, SquareRange=14500;
        const int HeadingHeight=1500, ShootingSpace=1650;
        const int ChannelCredit=100, CentralCredit=100, RecycleAfter=2*Hz;
        public event Action<int,int,int,int,MatchAction> FinishRead;

        // Keeper positioning affects the save. Only outfield cover removes a shooting lane.
        int OpenChannels(Point from,out int mask)
        {
            mask=0;
            int d=Direction(team),open=0;
            for(int side=-1;side<=1;side++)
            {
                var post=new Point(side*GoalChannel,d*GoalLine);
                int length=Distance(from,post);
                long dx=post.X-from.X,dy=post.Y-from.Y;
                bool blocked=false;
                for(int i=(1-team)*11+1;i<(2-team)*11;i++)
                {
                    if(cards[i]>=2 || recovery[i]>tick) continue;
                    long rx=squad[i].x-from.X,ry=squad[i].y-from.Y;
                    long along=rx*dx+ry*dy;
                    if(along<=0 || along>=(long)length*length) continue;
                    if(Math.Abs(rx*dy-ry*dx)<(long)length*InterceptReach)
                    { blocked=true; break; }
                }
                if(!blocked) { open++; mask|=1<<(side+1); }
            }
            return open;
        }

        // Use the same available lanes as FinishOrCombine, in pitch coordinates.
        // Resolve placement once with the existing draw. Never adjust after launch.
        const int PlacedHeightPercent=90, PlacedSpace=3000, PlacedRange=11000;
        int AimAtOpening(int draw,out bool settled)
        {
            settled=false;
            int channels=OpenChannels(Ball,out int mask);
            if(channels==0) return draw;
            int d=Direction(team);
            int keeper=squad[(1-team)*11].x;
            int side=Math.Abs(keeper)>500 ? -Math.Sign(keeper) : draw<0 ? -d : d;
            bool Open(int lane) => (mask & (1<<(lane+1)))!=0;
            if(!Open(side)) side=Open(-side) ? -side : 0;
            int room=GapTo(Nearest(1-team,Ball));
            int depth=Math.Max(0,GoalLine-y*d);
            settled=!inAir && channels==3 && room>=PlacedSpace && depth<=PlacedRange &&
                Math.Abs(x)<=Math.Max(3500,depth*19/20);
            int spread=1850+depth/10+Math.Max(0,3000-room)/2+(inAir ? 600 : 0);
            int skill=Specialist(finishingV1,owner);
            if(skill>0) spread=spread*(270-skill)/200;
            int error=(Math.Abs(draw)-3250)*spread/3250;
            return side*GoalChannel*d+error;
        }

        int SquareOption(int channels)
        {
            int best=-1,score=0,d=Direction(team),beyond=OffsideMask(team);
            for(int i=team*11+1;i<team*11+11;i++)
            {
                if(!Available(i) || (beyond&(1<<i))!=0) continue;
                var pos=At(squad[i],PassDrill.Reaction);
                int gap=Distance(Ball,pos);
                if(gap<2200 || gap>SquareRange || pos.Y*d<FinishDepth ||
                    Math.Abs(pos.X)>8000 || LaneBlocked(pos,gap)) continue;
                int room=Distance(pos,At(squad[Nearest(1-team,pos)]));
                if(room<ClosePressure) continue;
                int clear=OpenChannels(pos,out _);
                if(clear==0 || clear<=channels && Math.Abs(pos.X)+2500>=Math.Abs(x)) continue;
                int value=clear*3000+Math.Min(room,4500)-Math.Abs(pos.X)-gap/4;
                if(value>score) { best=i; score=value; }
            }
            return best;
        }

        bool FinishOrCombine()
        {
            int depth=GoalLine-y*Direction(team);
            int channels=OpenChannels(Ball,out _);
            int room=GapTo(Nearest(1-team,Ball));
            // At a tight angle favour a square ball. A central finish stays viable near the line.
            bool angle=Math.Abs(x)<=Math.Max(3500,depth*19/20);
            // A clear view of both posts gives more margin for a quick strike.
            int needed=ShootingSpace-(channels==3 ? ChannelCredit : 0)-
                (Math.Abs(x)<3500 ? CentralCredit : 0);
            bool balanced=inAir ? height>=HeadingHeight && room>ClosePressure : room>needed;
            void Release(MatchAction action,int slot=-1)
            {
                FinishRead?.Invoke(channels,room,depth,height,action);
                Launch(action,slot);
            }
            if(channels>=2 && angle && balanced)
            {
                Release(inAir ? MatchAction.Head : MatchAction.Shoot);
                return true;
            }
            int runner=SquareOption(channels);
            if(runner<0)
            {
                if(inAir || channels>0 || age<RecycleAfter) return false;
                int support=CutbackRunner();
                if(support<0) return false;
                Release(MatchAction.Cutback,support);
                return true;
            }
            Release(MatchAction.Pass,runner);
            return true;
        }

        const int LinkRange=18000, LinkSpace=1800, SettleTicks=Hz/3;
        bool CanReturn(int d)
        {
            if(!ChoosingRun || owner!=ReturnPartner || inAir) return false;
            int earlier=squad[owner].id==9 && PositiveRun(d) && PlayerOutlet &&
                ClearOffer(false,out _) ? partnerReadV1 : 0;
            if(age<SettleTicks-earlier) return false;
            var target=At(squad[User],PassDrill.Reaction);
            if(!returnCalledV1 && (steerY*d<=250 || (target.Y-y)*d<=0)) return false;
            int gap=Distance(Ball,target);
            return gap>=2000 && gap<=LinkRange && (OffsideMask(team)&(1<<User))==0 &&
                Distance(target,At(squad[Nearest(1,target)]))>=LinkSpace && !LaneBlocked(target,gap);
        }

        const int CutbackDepth=35000, CutbackWidth=7500, FinishBonus=3500;
        const int ThroughSpeed=345, RunStride=116, MinLead=1800, RunCheck=30;
        bool CutbackFinish(Point pos,int room,int d) =>
            pos.Y*d>=CutbackDepth && Math.Abs(pos.X)<=CutbackWidth && room>=PlacedSpace &&
            Math.Abs(pos.X)<=Math.Max(3500,GoalLine-pos.Y*d) && OpenChannels(pos,out _)>=2;

        // Aim ahead of a moving runner only when they can reach the ball before cover.
        bool SplitDefence(int d)
        {
            int best=-1,score=0,lead=0,beyond=OffsideMask(team);
            for(int i=team*11+6;i<team*11+11;i++)
            {
                if(!Available(i) || (beyond&(1<<i))!=0 || squad[i].vy*d<35) continue;
                var pos=At(squad[i],PassDrill.Reaction);
                if((pos.Y-y)*d<OfferLead || Math.Abs(pos.X)>FinishWidth) continue;
                int ticks=Distance(Ball,pos)/ThroughSpeed;
                int advance=Math.Min(ThroughLead,(ticks-PassDrill.Reaction)*RunStride);
                if(advance<MinLead) continue;
                var target=new Point(pos.X,pos.Y+d*advance);
                int depth=target.Y*d,gap=Distance(Ball,target);
                if(depth<BoxThreatLine || depth>45000 || gap>OfferRange || LaneBlocked(target,gap)) continue;
                int room=Distance(target,At(squad[Nearest(1-team,target)]));
                if(room<OfferRoom || room<gap*InterceptStride/ThroughSpeed) continue;
                int value=depth-Math.Abs(pos.X)/2+Math.Min(room,6000);
                if(value>score) { score=value; best=i; lead=advance; }
            }
            if(best<0) return false;
            Launch(MatchAction.Through,best,lead);
            return true;
        }

        void AI()
        {
            int d=Direction(team);
            if(restart==Restart.Penalty) { Launch(MatchAction.Shoot); return; }
            if(restart!=Restart.None)
            {
                if (restart==Restart.GoalKick && scenario==Situation.GoalKick) Launch(MatchAction.Pass,User);
                else if (restart==Restart.FreeKick && y*d>26000 && Roll(2)==0) Launch(MatchAction.Shoot);
                else if (restart==Restart.Corner) Launch(MatchAction.Loft);
                else Launch(MatchAction.Pass);
                return;
            }
            if (owner%11==0) { if(age>180) Launch(MatchAction.Pass,team*11+1+Roll(4)); return; }
            bool inRange=y*d>FinishDepth && Math.Abs(x)<FinishWidth;
            if(inAir && inRange)
            {
                if(!Containing) { Launch(MatchAction.Head); return; }
                if(FinishOrCombine()) return;
            }
            if(scenario==Situation.ScreenPass && owner==18 && age==30 && passes[1]==0)
            { Launch(MatchAction.Pass,11); return; }
            if(!inRange && QuickOutlet()) return;
            if(!inRange && CanReturn(d)) { Launch(MatchAction.Pass,User); return; }
            if(Containing && cutbackReceiptV1 && (owner!=User || !Manual || delegated) && !inAir && age>=PassDrill.Reaction &&
                age<PassDrill.Reaction+6 && CutbackFinish(Ball,GapTo(Nearest(1-team,Ball)),d))
            { Launch(MatchAction.Shoot); return; }
            if (age<44 || carryUntil>tick) return;
            if(inRange)
            {
                if(!Containing && (age>135 || Roll(40)==0)) { Launch(MatchAction.Shoot); return; }
                if(Containing && age%Hz<6 && FinishOrCombine()) return;
            }
            if(d*y>DeliveryLine && Math.Abs(x)>DeliveryWidth)
            {
                if(Containing) WideAttack();
                else Launch(Roll(2)==0 ? MatchAction.Low : MatchAction.Loft);
            }
            else if(!inRange && ReadRun(d)) Launch(MatchAction.Pass,User);
            else if(Containing && !inRange && !inAir && !ChoosingRun && age>=2*RunCheck &&
                age%RunCheck<6 && y*d>10000 && SplitDefence(d)) return;
            else
            {
                int urgency=Intent(team);
                int tempo=urgency*25+(PlanFor(team).coach==CoachPlan.Transition ? 18 : 0);
                if(age>(Containing ? ReleaseBy-tempo : 215) ||
                    age>(Containing ? ReleaseAfter-tempo : 78) && (callUntil>tick && team==0 || Roll(15)==0))
                    Launch((!Containing || y*d<=10000) && Roll(10)==0 ? MatchAction.Through : MatchAction.Pass);
            }
        }

        // One committed step. Resolve on the first reachable tick, even for a young possession.
        bool Challenge()
        {
            if(!challenged || delegated || owner<11 || duelUntil==0 || Sliding) return false;
            if(lastMove!=MatchAction.Tackle)
            {
                if(tick<duelUntil) return false;
                duelUntil=0;
                if(lastMove==MatchAction.Contain && ChallengeGap<=ContainReach &&
                    (y-squad[User].y)*Direction(0)>0 && !followUp)
                {
                    delays++;
                    followUp=pending=defending=true;
                    Log("Runner contained");
                    return true;
                }
                return false;
            }
            int gap=ChallengeGap;
            if(gap>TackleReach && tick<duelUntil) return false;
            duelUntil=0;
            if(gap>TackleReach || shield || height>550)
            {
                Signal(Setback.MissedTackle,owner);
                recovery[User]=tick+MissTicks; missedPokes++;
                Log(shield ? "Shield held" : "Missed tackle");
                return true;
            }
            int d=Direction(team);
            if((y-squad[User].y)*d>550)
            {
                recovery[User]=tick+MissTicks;
                Offence(User,ContactGrade.Careless,false);
                Log("Foul from behind");
                return true;
            }
            int side=x>=squad[User].x ? 1 : -1;
            recovery[owner]=tick+18;
            recovery[User]=tick+6;
            tackles++;
            lastKicker=User; owner=receiver=-1;
            offside=flight=launchHeight=height=bend=0;
            carryUntil=0; inAir=shot=false;
            originX=x; originY=y;
            targetX=x+side*1650; targetY=y-d*1250;
            duration=14; rise=120;
            loose=poked=true;
            Log("Ball poked free");
            return true;
        }

        void Contest()
        {
            if(SlideContact() || Challenge()) return;
            var contact=TouchPoint;
            int rival=Nearest(1-team,contact,SlideVisible ? slideV1.slot : -1);
            long gap=At(squad[rival]).SquaredDistance(contact);
            if (owner%11==0 || gap>4000000 || age<28 || recovery[rival]>tick) return;
            if(rival==User && challenged && !delegated)
            {
                // A jockey cannot steal automatically or prevent a teammate closing in.
                rival=Nearest(1-team,Ball,User);
                gap=At(squad[rival]).SquaredDistance(Ball);
                if(recovery[rival]>tick) return;
            }
            if (!delegated && Manual && (!keyMoments || tick>=nextMoment && y*Direction(0)<-26000) &&
                rival==User && duelUntil<tick && owner!=User &&
                (Practice || GoalSide(User) && (gap<=1150*1150 ||
                    gap<=1600*1600 && (y*Direction(0)<-26000 || steerX!=0 || steerY!=0))))
            { pending=defending=true; Log("Defensive decision"); return; }
            bool protectedSide=ControllingTouch && BodyBetween(rival,contact);
            int radius=shield && protectedSide ? Math.Clamp(580-Leverage(rival)*3,430,TouchReach) : TouchReach;
            if(gap>radius*radius || !Practice && LiveControl && protectedSide && !GoalSide(rival)) return;
            bool contain=Containing;
            if(contain)
            {
                // A controlled touch does not grant a free tackle on every simulation tick.
                if(tick<nextChallenge || height>550 || !GoalSide(rival)) return;
                nextChallenge=tick+ChallengeInterval;
                if(Roll(100)>=ChallengePercent) return;
            }
            bool insideBox=y*Direction(team)>=35500 && Math.Abs(x)<=20160;
            int foulOdds=insideBox ? BoxFoulOdds : FoulOdds;
            if(Roll(contain ? foulOdds : 85)==0)
            {
                int severity=Roll(60);
                Offence(rival,severity==0 && rival%11!=0 ? ContactGrade.Excessive :
                    severity<10 && rival%11!=0 ? ContactGrade.Reckless : ContactGrade.Careless,
                    squad[owner].vy*Direction(team)>0);
                return;
            }
            if(rival==User && OnPitch) tackles++;
            if(owner==User && OnPitch) { Signal(Setback.Dispossessed,rival); losses++; }
            recovery[owner]=tick+60;
            Claim(rival);
            duelUntil=0;
            Log("Tackle");
        }

        void StepPlay()
        {
            if(TouchPrepared && !CanPrepareTouch) ClearPreparedTouch();
            if(finished || interval || pending && !delegated) return;
            if (pending) { pending=defending=false; duelUntil=tick+Hz; }
            if (celebrate)
            {
                if(--hold<=0) { celebrate=false; Kickoff(1-team); }
                return;
            }
            tick++; periodTick++;
            if (!penalties && !Practice)
            {
                UpdateTactics();
                ManagedSubstitution();
                if(periodTick==Half) added=Math.Clamp(stoppages/10,1,5)*60*Hz;
                if(periodTick>=Half+added && !shot && !loose && !Advantage)
                {
                    Stoppage();
                    if(period==1) { interval=true; Log("Half time"); }
                    else if(knockout && goals[0]+aggregateLead==goals[1])
                    {
                        penalties=true;
                        Penalty(0);
                    }
                    else { finished=true; Log("Full time"); }
                    return;
                }
                if(period==2 && bookingMask==0 && (periodTick==15*60*Hz || periodTick==30*60*Hz))
                { Substitute(0,false); Substitute(1,false); }
            }
            if(hold>0) { hold--; return; }
            if(restart!=Restart.None) { AI(); return; }
            if(owner==User && Manual && !delegated && carryUntil==0 && ReceivingDecision())
            { readIncoming=false; pending=true; return; }
            DirectCarry();
            bool read=ShowingFeint && tick==controlStart+ReadDelay;
            if(read) ReadBody();
            bool planFeint=ShowingFeint && tick==controlStart+1 || read ||
                ControllingTouch && lastMove==MatchAction.Feint && tick==feintUntil+CommitTicks;
            if(plantUntilV1==tick+PlantTicks || planFeint || (Challenging && tick==challengeStart+1) || tick==feintUntil || tick%6==0 || age==0 && owner>=0 || flight==0 && owner<0) Plan();
            if(CloseOpenShot) CloseKeeperStep((1-team)*11);
            SlideStride();
            ChopStride();
            for(int i=0;i<22;i++)
            {
                ref var a=ref squad[i];
                // A challenge may end between planning ticks. Clear the last stride immediately.
                if(recovery[i]>tick) { a.vx=a.vy=0; continue; }
                int oldX=a.x,oldY=a.y;
                a.x=Math.Clamp(a.x+a.vx,-34000,34000);
                a.y=Math.Clamp(a.y+a.vy,-52000,52000);
                if(i==User && Manual)
                {
                    bool moving=a.x!=oldX || a.y!=oldY;
                    bool requested=sprinting && (steerX!=0 || steerY!=0) && !shield;
                    bool fastTouch=(ControllingTouch || touchRace) &&
                        Distance(default,new Point(a.vx,a.vy))>SprintSpeed*JogPercent/100;
                    UpdateSprint(moving && (requested || fastTouch));
                }
                AdvanceStride(i,a.x-oldX,a.y-oldY);
                tired[i]+=Math.Max(Math.Abs(a.vx),Math.Abs(a.vy));
            }
            if(ControllingTouch)
            {
                TurnIntoStride();
                ResolveShoulders();
                RememberCarry();
            }
            if(owner<0) ResolveFlight();
            else
            {
                possession[team]++;
                age++;
                if(inAir && age>6) { height=0; inAir=false; }
                x=squad[owner].x; y=squad[owner].y;
                if (owner==User && carryUntil==tick && !delegated && Manual) { RecordBreak(); pending=true; return; }
                if(tick%6==0)
                {
                    ObserveMovement();
                    ObserveFlank();
                }
                ReadSlide();
                Contest();
                if(owner>=0 && !pending && restart==Restart.None && tick%6==0) AI();
            }
            CheckAdvantage();
            if (Practice && !penalties && (tick>=Hz*18 && !loose && !shot || celebrate || !shot && shots[0]>0 && owner>=11))
            { Stoppage(); finished=true; }
        }
    }
}
