using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    public enum Situation { League, OneOnOne, ThroughBall, Finish, Cross, Aerial, Interception,
        Penalty, FreeKick, Corner, Throw, GoalKick, Shootout, Rebound, Press, ScreenPass, Escape, Distribution, PlayOn }
    public enum KeeperOutcome { None, Caught, Parried, Beaten, Wide }
    public enum Restart { None, Kickoff, Penalty, FreeKick, Indirect, Corner, Throw, GoalKick }
    public enum MatchAction { Pass, Through, Carry, Shield, Shoot, Low, Loft, Cutback, Clear, Tackle, Contain, Head, Cushion, Screen, Recover, Push, Feint }

    // Slots 0..10 and 11..21 own formation duties. Actor IDs survive changes of ends.
    // All continuation fields, including the random stream and the active flight, are serializable.
    [Serializable]
    public sealed partial class FullMatch
    {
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
        public int offMinute, wonTouches, userPasses;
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
        public int decisions,completed,tackles,losses,scored,stoppages,eventCount,callUntil,carryUntil;
        public int steerX,steerY,carryX,carryY,hold,shotSide,shotPower=75,shotLevel,duelUntil;
        public bool knockout;
        public bool pending,defending,finished,interval,shot,shield,delegated,penalties,celebrate,inAir,exempt;
        public string news;
        public Situation scenario;
        public Restart restart,launchRestart;
        public MatchAction lastMove;
        public ShotMethod method;
        public bool chipped;
        public int Direction(int side) => (period==1 ? 1 : -1)*(side==0 ? 1 : -1);
        public int Minute => (period-1)*45+periodTick/(60*Hz);
        public int Rating => Math.Clamp(60+Math.Min(10,completed)+Math.Min(8,2*tackles+screens+delays)+9*scored-2*losses-Math.Min(6,missedPokes),10,100);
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
        public static FullMatch Start(int seed,Situation scenario=Situation.League,bool awayFixture=false)
        {
            var m=new FullMatch { seed=seed,random=seed,scenario=scenario,awayFixture=awayFixture };
            for(int i=0;i<22;i++)
                m.squad[i]=new BreakActor { id=i+1, team=i<11 ? "Glasswater":"Kilnbridge",
                    foot=i%4==2 ? "L":"R" };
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
            regathered=touchRace && i==User;
            if(regathered) wonTouches++;
            secondChance=loose && !touchRace && !poked && i/11==team;
            counter=challenged && i==User;
            feintUntil=0; touchRace=poked=challenged=followUp=false; duelUntil=0;
            loose=false;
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
            Substitute(0,true); Substitute(1,true);
            Kickoff(awayFixture ? 0 : 1);
        }
        void Substitute(int side,bool atBreak)
        {
            if (subs[side]>=5 || !atBreak && windows[side]>=3) return;
            int replacements=atBreak ? 1 : Math.Min(2,5-subs[side]);
            for(int r=0;r<replacements;r++)
            {
                int id=-1;
                for(int i=side*11+1;i<(side+1)*11;i++)
                    if (i!=User && squad[i].id<=22 && cards[i]<2 && (id<0 || tired[i]>tired[id])) id=i;
                if (side==0 && atBreak && requestChange && Manual)
                {
                    id=User; offMinute=45; steerX=steerY=callUntil=0;
                    requestChange=false;
                    timeline[entries++%timeline.Length]="45'   No. 7 substituted";
                }
                if (id<0) break;
                squad[id].id=23+side*5+subs[side]++;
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

        public int OffsideMask(int side)
        {
            int d=Direction(side),first=int.MinValue,second=int.MinValue,mask=0;
            for(int i=(1-side)*11;i<(2-side)*11;i++)
            {
                if (cards[i]>=2) continue;
                int line=squad[i].y*d;
                if(line>first) { second=first; first=line; }
                else second=Math.Max(second,line);
            }
            int limit=Math.Max(0,Math.Max(second,d*y));
            for(int i=side*11;i<(side+1)*11;i++)
                if (squad[i].y*d>limit) mask|=1<<i;
            return mask;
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
                if(i==User && callUntil>tick && gap<36000) value+=25000;
                if(gap>35000) value-=55000;
                if(value>best) { best=value; choice=i; }
            }
            return choice<0 ? team*11 : choice;
        }

        // Real decision time is separate from the accelerated fixture clock.
        public const int MaxPower=100;
        const int TightGap=1000, ClearGap=10000, TightTenths=16, ClearTenths=40;
        public double decisionElapsed;
        public bool shotSelected;
        public double DecisionSeconds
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
            if(defending) return Choose(MatchAction.Recover);
            if(shotSelected) return Choose(MatchAction.Shoot,0,0,MaxPower+1);
            if(restart==Restart.None) return Choose(MatchAction.Cushion);
            if(restart==Restart.Penalty) return Choose(MatchAction.Shoot,0,0,MaxPower+1);
            return Choose(MatchAction.Pass);
        }

        public void Call() { if (Manual) callUntil=tick+4*Hz; }
        public bool Choose(MatchAction action,int side=0,int level=0,int power=75,ShotMethod type=ShotMethod.Normal)
        {
            if(!pending || finished || interval) return false;
            bool defensive=action==MatchAction.Contain || action==MatchAction.Tackle ||
                action==MatchAction.Screen || action==MatchAction.Recover;
            if(defending)
            {
                if(!defensive || recovery[User]>tick || owner<11 || !Manual) return false;
                decisionElapsed=0;
                nextMoment=tick+4*60*Hz;
                challengeStart=tick;
                duelUntil=tick+(action==MatchAction.Tackle ? PokeTicks : JockeyTicks);
                challenged=true; lastMove=action; pending=defending=false; decisions++;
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
            pending=counter=false; decisions++; hold=0;
            shotSide=Math.Clamp(side,-1000,1000); shotLevel=Math.Clamp(level,-1000,1200);
            decisionElapsed=0;
            shotSelected=false;
            overhit=action==MatchAction.Shoot && power>MaxPower;
            shotPower=Math.Clamp(power,1,MaxPower); method=type;
            regathered=secondChance=false;
            if(action==MatchAction.Push) { lastMove=action; PushAhead(side,level); return true; }
            if(action==MatchAction.Carry || action==MatchAction.Shield || action==MatchAction.Cushion || action==MatchAction.Feint)
            {
                shield=action==MatchAction.Shield;
                exitLane=Math.Sign(side);
                shownLean=action==MatchAction.Feint ? -exitLane*Direction(team) : 0;
                feintUntil=action==MatchAction.Feint ? tick+12 : 0;
                carryUntil=tick+(shield ? Hz : action==MatchAction.Cushion ? 15 : 40);
                carryX=side; carryY=level; lastMove=action; inAir=false; height=0;
                Log(shield ? "Shielding" : action==MatchAction.Feint ? "Body feint" : "Close control");
            }
            else Launch(action,targetSlot>0 || targetSlot==0 && passWeight>0 ? targetSlot : -1);
            return true;
        }

        void Launch(MatchAction action,int specified=-1)
        {
            launchRestart=restart;
            int d=Direction(team);
            duelUntil=0; followUp=counter=false;
            lastMove=action; lastKicker=owner;
            secondChance=false;
            keeperOutcome=KeeperOutcome.None;
            bool human=owner==User && Manual && !delegated && (Practice || !keyMoments || tick<nextMoment);
            shot=action==MatchAction.Shoot || action==MatchAction.Head;
            underhit=false;
            airLoss=shotSpread=0;
            chipped=human && shot && method==ShotMethod.Chip;
            exempt=restart==Restart.Throw || restart==Restart.Corner || restart==Restart.GoalKick;
            offside=exempt ? 0 : OffsideMask(team)&~(1<<owner);
            originX=x; originY=y; launchHeight=height; rise=bend=0;
            int speed=275;
            if(shot)
            {
                shots[team]++;
                int aim=human ? shotSide*4 : restart==Restart.Penalty ?
                    (Roll(2)==0 ? -1 : 1)*(2350+Roll(1700)) : Roll(13001)-6500;
                targetX=d*aim; targetY=d*52111;
                var style=human ? method : ShotMethod.Normal;
                speed=(style==ShotMethod.Power ? 505 : style==ShotMethod.Finesse ? 345 :
                    style==ShotMethod.Chip ? 275 : style==ShotMethod.LowDriven ? 470 : 390)*
                    (75+(human ? shotPower : Roll(55)+45))/150;
                bend=(style==ShotMethod.Trivela ? -1400 : style==ShotMethod.Finesse ? 1700 : 0)*d*
                    (squad[owner].foot=="L" ? -1 : 1);
                rise=human ? GoalHeight(shotLevel,style) : 150+Roll(restart==Restart.Penalty ? 2100 : 3100);
                if(human && action==MatchAction.Shoot)
                {
                    StrikeContact(ref speed);
                    if(overhit)
                    {
                        // Carry the miss through normal flight, including blocks and restarts.
                        int side=shotSide==0 ? (squad[owner].foot=="L" ? -1 : 1) : Math.Sign(shotSide);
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
                if (specified<0 && (action==MatchAction.Low || action==MatchAction.Loft || action==MatchAction.Cutback))
                    receiver=team*11+(action==MatchAction.Cutback ? 9 : 8);
                if (specified<0 && scenario==Situation.ThroughBall && action==MatchAction.Through && owner==User) receiver=8;
                if (specified<0 && restart==Restart.Throw && action==MatchAction.Pass) receiver=team*11+7;
                if (receiver==owner || cards[receiver]>=2) receiver=Outlet(false);
                var goal=At(squad[receiver],PassDrill.Reaction);
                targetX=goal.X; targetY=goal.Y;
                if(action==MatchAction.Through) { targetY+=d*5200; speed=345; }
                if(human && specified>=0 && passWeight>0) speed=passWeight==1 ? 210 : passWeight==3 ? 405 : speed;
                if(action==MatchAction.Loft || action==MatchAction.Clear) { rise=3300; speed=310; }
                if(action==MatchAction.Clear) targetY+=d*15000;
                if(action==MatchAction.Low) speed=380;
                if(action==MatchAction.Cutback) targetY=y-d*6500;
                if(human && specified>=0 && deliveryPower>0)
                    speed=speed*(50+deliveryPower)/125;
            }
            duration=Math.Max(1,(Distance(Ball,new Point(targetX,targetY))+speed-1)/speed);
            if(airLoss>0) duration=duration*1000/(1000-airLoss);
            flight=0; owner=-1; restart=Restart.None; shield=inAir=false;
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
        void ReadShot(int i,ref int px,ref int py,ref int speed)
        {
            if (flight<=PassDrill.Reaction)
            {
                px=squad[i].x;
                py=squad[i].y;
                return;
            }
            int d=Direction(i/11);
            int closing=Math.Max(1,Math.Abs(y-originY));
            int ticksLeft=Math.Abs(squad[i].y-y)*flight/closing;
            int horizon=Math.Min(6,ticksLeft);
            px=Math.Clamp(x+(x-originX)*horizon/flight,-3540,3540);
            py=-d*50600;
            // Footwork varies by fixture and contact, independent of hidden aim or power.
            int readiness=(int)((uint)unchecked(seed*2654435761L+(tick-flight)*7919L)%41);
            speed=lastKicker==User && airLoss>0 ? 34+readiness : 74;
        }

        bool TryParry(int i,Point before)
        {
            var keeper=At(squad[i]);
            int pace=Distance(before,Ball);
            int lateral=x-keeper.X;
            keeperIndex=i;
            saveTick=tick;
            keeperSide=Math.Sign(lateral);
            bool stretched=Math.Abs(lateral)>740 || height>1850;
            if (!stretched && pace<=435)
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
            loose=true; shot=false; receiver=-1; lastKicker=i; flight=0;
            originX=x; originY=y;
            targetX=x+keeperSide*push;
            targetY=y-Direction(team)*(1800+push/3);
            launchHeight=height; rise=550; bend=0; duration=28;
            Log("Parried");
            return true;
        }

        void ResolveFlight()
        {
            int d=Direction(team);
            var before=Ball;
            flight++;
            long arc=4L*flight*(duration-flight);
            long square=(long)duration*duration;
            int AdvanceAxis(int start,int end) => start+(end-start)*flight/duration+
                (shot ? (int)((long)(end-start)*airLoss*arc/(4000*square)) : 0);
            x=AdvanceAxis(originX,targetX)+(int)(bend*arc/square);
            y=AdvanceAxis(originY,targetY);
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
                if (cards[i]>=2 || recovery[i]>tick || i==lastKicker && !poked && !touchRace || shot && i/11==team) continue;
                // A keeper distributing from the hands releases above the immediate press.
                if(!loose && lastKicker%11==0 && flight<PassDrill.Reaction && i/11!=team) continue;
                bool keeper=i%11==0 && Math.Abs(squad[i].x)<20160 && squad[i].y*Direction(i/11)<-35500;
                if (height>(keeper ? 2350 : 1910)) continue;
                int reach=keeper ? 1260 : 650;
                if(keeper && shot && airLoss>0)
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
            if(winner>=0)
            {
                if(penalties) { EndKick(false); return; }
                if ((offside&(1<<winner))!=0)
                { SetPiece(Restart.Indirect,1-team,x,y,(1-team)*11+4); Log("Offside"); return; }
                bool aerial=height>950;
                if (!touchRace && !poked && lastKicker==User && OnPitch && winner/11==team) completed++;
                if (!shot && !poked && lastKicker==User && OnPitch && winner/11!=team) losses++;
                if (shot && winner%11==0 && TryParry(winner,before)) return;
                bool collected=loose,fromPoke=poked,fromTouch=touchRace;
                bool screened=winner==User && team==1 && !loose && receiver==11 && challenged;
                if(screened) screens++;
                Log(shot ? (winner%11==0 ? "Saved" : "Blocked") :
                    winner/11!=team ? "Intercepted" : aerial ? "Aerial duel" : "Received");
                int contactHeight=height;
                Claim(winner); inAir=aerial && winner%11!=0;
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
                    if(lastKicker==User && OnPitch) scored++;
                    Log("Goal · "+squad[team*11].team);
                    celebrate=true; hold=Hz*2; shot=false; duration=0;
                    return;
                }
                if(penalties) { EndKick(false); return; }
                bool wide=shot;
                int attacking=y*Direction(0)>0 ? 0 : 1;
                if(lastKicker/11==attacking) SetPiece(Restart.GoalKick,1-attacking,0,46500*Math.Sign(y),(1-attacking)*11);
                else SetPiece(Restart.Corner,attacking,34000*(x<0 ? -1 : 1),52000*Math.Sign(y),attacking*11+6);
                if(wide) { keeperOutcome=KeeperOutcome.Wide; Log("Shot wide"); }
                return;
            }
            if(Math.Abs(x)>34110)
            { int side=1-lastKicker/11; SetPiece(Restart.Throw,side,34000*Math.Sign(x),y,side*11+5); return; }
            if(flight>=duration)
            {
                if(shot && underhit) { shot=false; loose=true; Log("Shot falls short"); }
                int a=Nearest(0,Ball),b=Nearest(1,Ball);
                int closest=At(squad[a]).SquaredDistance(Ball)<=At(squad[b]).SquaredDistance(Ball) ? a : b;
                // Leave the ball live. The next contact must pass the same eligibility,
                // reach, recovery and offside checks as a ball in motion.
                originX=targetX=x; originY=targetY=y; rise=bend=launchHeight=0;
                flight=0; duration=1; receiver=closest; lastKicker=-1;
            }
        }

        void Plan()
        {
            int press=Nearest(1-team,Ball);
            var landing=new Point(targetX,targetY);
            int runner=loose ? Nearest(team,landing) : -1;
            int challenger=loose ? Nearest(1-team,landing,poked ? -1 : lastKicker) : -1;
            int cover=Nearest(1-team,Ball,press);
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
                if(attack && (k==1 || k==2) && Math.Sign(px)==Math.Sign(x)) py+=d*10800;
                if(attack && k==8 && Math.Abs(x)>18000 && y*d>22000) { px=Math.Sign(x)*3400; py=d*44400; }
                if(!attack && i==cover) { px=x/2; py=y-d*5400; }
                px=Math.Clamp(px,-30600,30600); py=Math.Clamp(py,-46700,46700);
                int speed=Math.Max(78,90-tired[i]/900000);
                if(k==0)
                {
                    px=Math.Clamp(x/4,-3250,3250);
                    py=-d*(Math.Abs(y)>37000 ? 49700 : 45900);
                    speed=65;
                }
                if (!attack && k==0 && owner>=0 && d*y< -44000) { px=x; py=y; speed=100; }
                if(k==0 && !attack && shot) ReadShot(i,ref px,ref py,ref speed);
                if (i==press && !attack && k!=0 && (owner<0 || owner%11!=0))
                { px=x; py=y; speed=94; }
                if (i==runner || i==challenger) { px=landing.X; py=landing.Y; speed=112; }
                if(i==receiver) { px=targetX; py=targetY; speed=116; }
                if(i==owner && k!=0)
                {
                    int lane=Math.Abs(a.x)>14000 ? 6000*Math.Sign(a.x) : 0;
                    px=lane; py=d*52000; speed=57;
                    // A goal-side jockey slows the carrier only inside the closing lane.
                    if(challenged && !delegated && lastMove==MatchAction.Contain &&
                        ChallengeGap<=1600 && (y-squad[User].y)*Direction(0)>0) speed=28;
                    if (i==User && carryUntil>tick)
                    {
                        if (shield) { px=2*x-squad[press].x; py=2*y-squad[press].y; speed=38; }
                        else if(feintUntil>tick) { px=x; py=y; speed=0; }
                        else if(feintUntil>0) { px=x+d*exitLane*3400; py=y+d*2800; speed=100; }
                        else if(carryX!=0 || carryY!=0)
                        { px=x+carryX*d*10; py=y+carryY*d*10; }
                    }
                }
                if(i==press && owner==User && feintUntil>0 && tick>=feintUntil && tick<feintUntil+12)
                { px=x+shownLean*1700; py=y; speed=85; }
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
                if(i==User && Manual && !delegated && (steerX!=0 || steerY!=0))
                { px=a.x+steerX*10; py=a.y+steerY*10; speed=sprinting ? 145 : 120; }
                if(penalties || restart==Restart.Penalty)
                    if (k!=0) { a.vx=a.vy=0; continue; }
                var here=At(a);
                var target=new Point(px,py);
                var next=here.Towards(target,speed,Distance(here,target));
                a.vx=next.X-a.x; a.vy=next.Y-a.y;
                if (a.vx!=0 || a.vy!=0) { a.faceX=a.vx; a.faceY=a.vy; }
                if(i==User && challenged && owner>=11) { a.faceX=x-a.x; a.faceY=y-a.y; }
            }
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
            if (inAir && y*d>40000 && Math.Abs(x)<12000) { Launch(MatchAction.Head); return; }
            if(scenario==Situation.ScreenPass && owner==18 && age==30 && passes[1]==0)
            { Launch(MatchAction.Pass,11); return; }
            if (age<44 || carryUntil>tick) return;
            if (d*y>40000 && Math.Abs(x)<12000 && (age>135 || Roll(40)==0))
                Launch(MatchAction.Shoot);
            else if (d*y>33700 && Math.Abs(x)>16200) Launch(Roll(2)==0 ? MatchAction.Low : MatchAction.Loft);
            else if(age>215 || age>78 && (callUntil>tick && team==0 || Roll(15)==0))
                Launch(Roll(10)==0 ? MatchAction.Through : MatchAction.Pass);
        }

        // One committed step. Resolve on the first reachable tick, even for a young possession.
        bool Challenge()
        {
            if(!challenged || delegated || owner<11 || duelUntil==0) return false;
            if(lastMove!=MatchAction.Tackle)
            {
                if(tick<duelUntil) return false;
                duelUntil=0;
                if(lastMove==MatchAction.Contain && ChallengeGap<=1600 &&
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
            if(gap>PokeReach && tick<duelUntil) return false;
            duelUntil=0;
            if(gap>PokeReach || shield || height>550)
            {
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
            if(Challenge()) return;
            int rival=Nearest(1-team,Ball);
            long gap=At(squad[rival]).SquaredDistance(Ball);
            if (owner%11==0 || gap>4000000 || age<28 || recovery[rival]>tick) return;
            if(rival==User && challenged && !delegated)
            {
                // A jockey cannot steal automatically or prevent a teammate closing in.
                rival=Nearest(1-team,Ball,User);
                gap=At(squad[rival]).SquaredDistance(Ball);
                if(recovery[rival]>tick) return;
            }
            if (!delegated && Manual && (!keyMoments || tick>=nextMoment && y*Direction(0)<-26000) && rival==User && duelUntil<tick && owner!=User && age>=18)
            { pending=defending=true; Log("Defensive decision"); return; }
            int radius=shield ? 430 : 720;
            if(gap>radius*radius) return;
            if(Roll(85)==0)
            {
                int severity=Roll(60);
                Offence(rival,severity==0 && rival%11!=0 ? ContactGrade.Excessive :
                    severity<10 && rival%11!=0 ? ContactGrade.Reckless : ContactGrade.Careless,
                    squad[owner].vy*Direction(team)>0);
                return;
            }
            if(rival==User && OnPitch) tackles++;
            if(owner==User && OnPitch) losses++;
            recovery[owner]=tick+60;
            Claim(rival);
            duelUntil=0;
            Log("Tackle");
        }

        public void Step()
        {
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
                if(periodTick==Half) added=Math.Clamp(stoppages/10,1,5)*60*Hz;
                if(periodTick>=Half+added && !shot && !loose && !Advantage)
                {
                    Stoppage();
                    if(period==1) { interval=true; Log("Half time"); }
                    else if(knockout && goals[0]==goals[1])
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
            if (owner==User && Manual && !delegated && age==0 && carryUntil<=tick &&
                (!keyMoments || secondChance || regathered || counter || tick>=nextMoment && y*Direction(0)>13500 || callUntil>tick))
            { pending=true; return; }
            if((Challenging && tick==challengeStart+1) || tick==feintUntil || tick%6==0 || age==0 && owner>=0 || flight==0 && owner<0) Plan();
            for(int i=0;i<22;i++)
            {
                ref var a=ref squad[i];
                // A challenge may end between planning ticks. Clear the last stride immediately.
                if(recovery[i]>tick) { a.vx=a.vy=0; continue; }
                a.x=Math.Clamp(a.x+a.vx,-34000,34000);
                a.y=Math.Clamp(a.y+a.vy,-52000,52000);
                tired[i]+=Math.Max(Math.Abs(a.vx),Math.Abs(a.vy));
            }
            if(owner<0) ResolveFlight();
            else
            {
                possession[team]++;
                age++;
                if(inAir && age>6) { height=0; inAir=false; }
                x=squad[owner].x; y=squad[owner].y;
                if (owner==User && carryUntil==tick && !delegated && Manual) { pending=true; return; }
                Contest();
                if(owner>=0 && !pending && restart==Restart.None && tick%6==0) AI();
            }
            CheckAdvantage();
            if (Practice && !penalties && (tick>=Hz*18 && !loose && !shot || celebrate || !shot && shots[0]>0 && owner>=11))
            { Stoppage(); finished=true; }
        }
    }
}
