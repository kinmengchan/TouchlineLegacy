using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    public enum ContactGrade { Fair, Careless, Reckless, Excessive }

    public sealed partial class FullMatch
    {
        // Indexed as SquadRecords.labels. Missing profiles keep legacy save behaviour.
        public int firstTouch=65,shortPass=65,longPass=65,crossing=65,tackling=65,heading=65,
            strength=65,stamina=65,anticipation=65,positioning=65,scanning=65,communication=65;
        public int[] keeperRatings,throughPassingV1;
        public void SetThroughPassing(int id,int value)
        {
            if(id<1 || id>32) return;
            // Unity may deserialize a missing array as empty. Retain any earlier actor entries.
            if(throughPassingV1==null || throughPassingV1.Length<32)
                Array.Resize(ref throughPassingV1,32);
            throughPassingV1[id-1]=value;
        }
        public bool ratedPlayer,scannedPass;
        public int deliverySpread,requestedPassX,requestedPassY;
        public void SetProfile(int id,int[] ratings)
        {
            if(ratings==null || ratings.Length<24 || id<1 || id>32) return;
            SetRunner(id,ratings[9],ratings[10]);
            SetStrength(id,ratings[13]);
            SetThroughPassing(id,ratings[2]);
            SetDuelProfile(id,ratings[6],ratings[15],ratings[11]);
            if(id==1 || id==12)
            {
                keeperRatings??=new int[8];
                Array.Copy(ratings,20,keeperRatings,id==1 ? 0 : 4,4);
            }
            if(id!=User+1) return;
            ratedPlayer=true;
            firstTouch=ratings[0]; shortPass=ratings[1]; longPass=ratings[2]; crossing=ratings[3];
            finishing=ratings[4]; dribbling=ratings[5]; tackling=ratings[6]; heading=ratings[7];
            weakFoot=ratings[8]; agility=ratings[11]; balance=ratings[12]; strength=ratings[13];
            stamina=ratings[14]; anticipation=ratings[15]; positioning=ratings[16];
            scanning=ratings[17]; composure=ratings[18]; communication=ratings[19];
        }
        int KeeperDelta(int slot,int attribute)
        {
            int index=slot/11*4+attribute;
            return keeperRatings?.Length==8 && keeperRatings[index]>0 ? keeperRatings[index]-65 : 0;
        }
        public int ScanTicks => ratedPlayer ? 40+scanning/2 : 90;
        public bool Remembers(ScanMemory sample) => sample.Tick<=tick && sample.Remaining(tick)>0 &&
            tick-sample.Tick<ScanTicks;
        public int InterceptionReach => 650+(anticipation-65)*3;
        public int TackleReach => PokeReach+(tackling-65)*3;
        public int ContainReach => 1600+(positioning-65)*5;
        // Sample actual pressure at contact. A beaten defender still recovering from
        // a challenge cannot spoil the kick, even if the animation is close by.
        const int PressureRadius=2300, ShortRange=12000, LongRange=24000;
        int ContactPressure()
        {
            if(restart!=Restart.None) return 0;
            int pressure=0;
            for(int i=11;i<22;i++)
                if(cards[i]<2 && recovery[i]<=tick)
                    pressure=Math.Max(pressure,PressureRadius-GapTo(i));
            return pressure;
        }

        public int DeliveryError(MatchAction action,int distance,bool seen,int power=75)
        {
            bool cross=action==MatchAction.Low || action==MatchAction.Loft || action==MatchAction.Cutback;
            int blend=Math.Clamp(distance-ShortRange,0,LongRange-ShortRange);
            int skill=cross ? crossing : action==MatchAction.Through || action==MatchAction.Clear ?
                longPass : shortPass+(longPass-shortPass)*blend/(LongRange-ShortRange);
            int error=distance*Math.Clamp(100-skill+WeakPenalty,1,120)/1000;
            // Hard deliveries trade accuracy for time. A sprinting cross also tests
            // balance. Apply these costs before scan and home adjustments.
            int pressure=ContactPressure()*(110-composure)/PressureRadius;
            int moving=Math.Min(145,Math.Abs(squad[User].vx)+Math.Abs(squad[User].vy));
            int stride=moving*(110-balance)/290;
            int driven=Math.Max(0,power-80);
            error=error*(100+pressure+stride+driven)/100;
            if(seen) error=error*(120-scanning)/150;
            return HomeSide(team) ? error-error*homeSupportV1.passErrorReductionPercent/100 : error;
        }
        const int ComfortableThrough=14000, ThroughPressure=3500;
        int ThroughError(int distance)
        {
            int pressure=0;
            for(int i=(1-team)*11;i<(2-team)*11;i++)
                if(cards[i]<2 && recovery[i]<=tick)
                    pressure=Math.Max(pressure,ThroughPressure-GapTo(i));
            int skill=RatingOrDefault(throughPassingV1,squad[owner].id);
            int difficulty=Math.Max(0,distance-ComfortableThrough)+pressure*3;
            return difficulty*(110-skill)/300;
        }

        void PlaceDelivery(MatchAction action,bool human)
        {
            requestedPassX=targetX; requestedPassY=targetY;
            scannedPass=observedDelivery.HasValue;
            deliverySpread=0;
            int distance=Distance(Ball,new Point(targetX,targetY));
            if(human && ratedPlayer && restart!=Restart.Throw)
                deliverySpread=DeliveryError(action,distance,scannedPass,deliveryPower);
            else if(owner%11==0 && keeperRatings?.Length==8 && keeperRatings[owner/11*4+2]>0)
                deliverySpread=distance*(35-KeeperDelta(owner,2))/1200;
            else if(!human && !Practice && owner%11!=0 && action==MatchAction.Through &&
                restart==Restart.None) deliverySpread=ThroughError(distance);
            if(deliverySpread==0) return;
            // Apply one seeded contact error, keeping receiver intent and interception physics intact.
            targetX+=(Roll(1001)-500)*deliverySpread/500;
            targetY+=(Roll(1001)-500)*deliverySpread/500;
        }

        public bool touchRace, regathered;
        public int shownLean, feintUntil, exitLane, passWeight, targetSlot=-1;
        public int advantageUntil, foulX, foulY, foulTeam, fouled, bookingMask, callbacks;
        public bool Advantage => advantageUntil>0;
        public int GapTo(int i) => Distance(At(squad[i]),Ball);
        public bool CanTarget(int i) => i>=0 && i<11 && i!=User && cards[i]<2 && GapTo(i)>500;

        public bool sprinting;
        int deliveryPower;
        Point? observedDelivery;
        public bool PassFromScan(int slot,ScanMemory sight,int power)
        {
            if(slot<0 || slot>=11 || slot==User || !pending || owner!=User || defending ||
                cards[slot]>=2 || !Remembers(sight) ||
                sight.Last.id!=squad[slot].id || shotSelected || restart!=Restart.None) return false;
            observedDelivery=Meeting.At(sight.Last,PassDrill.Reaction);
            targetSlot=slot; passWeight=2; deliveryPower=Math.Clamp(power,1,100);
            bool accepted=Choose(MatchAction.Pass,0,0,deliveryPower);
            targetSlot=-1; deliveryPower=0; observedDelivery=null;
            return accepted;
        }

        public static int GoalHeight(int level,ShotMethod style) =>
            style==ShotMethod.LowDriven ? 260+level*140/1000 : 1220+level*1070/1000;

        public bool Deliver(int slot,MatchAction action,int power)
        {
            if(!CanTarget(slot) || defending || !pending || owner!=User ||
                (action!=MatchAction.Pass && action!=MatchAction.Through && action!=MatchAction.Low &&
                 action!=MatchAction.Loft && action!=MatchAction.Cutback && action!=MatchAction.Clear)) return false;
            targetSlot=slot; passWeight=2;
            deliveryPower=Math.Clamp(power,1,100);
            bool accepted=Choose(action,0,0,deliveryPower);
            targetSlot=-1; deliveryPower=0;
            return accepted;
        }

        public bool Deliver(int slot,bool ahead,int weight)
        {
            if(!pending || defending || owner!=User || !CanTarget(slot) || weight<1 || weight>3 ||
                restart==Restart.Penalty || finished || interval) return false;
            targetSlot=slot; passWeight=weight;
            bool accepted=Choose(ahead ? MatchAction.Through : MatchAction.Pass);
            targetSlot=-1;
            return accepted;
        }

        void PushAhead(int side,int level)
        {
            int d=Direction(team);
            originX=x; originY=y;
            // Old saved commands contain just a lane. New drags supply a full direction.
            int lane=Math.Sign(side);
            if(level==0)
            {
                targetX=x+lane*d*1900; targetY=y+d*(lane==0 ? 2800 : 1950);
            }
            else
            {
                int length=Math.Max(1,Distance(new Point(0,0),new Point(side,level)));
                int distance=PushMin+(PushMax-PushMin)*Math.Min(1000,length)/1000;
                targetX=x+d*side*distance/length; targetY=y+d*level*distance/length;
            }
            loose=touchRace=true;
            receiver=lastKicker=owner; owner=-1;
            height=launchHeight=flight=offside=bend=carryUntil=0;
            duration=13; rise=80;
            inAir=shield=shot=false;
            // Contact is locked briefly in ResolveFlight, but the runner keeps moving.
            Log("Touch into space");
        }

        public int Cautions(int side)
        {
            int count=0;
            for(int i=11*side;i<11*(side+1);i++) if(cards[i]==1) count++;
            return count;
        }
        public int Dismissals(int side)
        {
            int count=0;
            for(int i=11*side;i<11*(side+1);i++) if(cards[i]>=2) count++;
            return count;
        }

        void RespectRestart(int side,Restart kind,int px,int py)
        {
            int d=Direction(side);
            for(int i=(1-side)*11;i<(2-side)*11;i++)
            {
                if(cards[i]>=2) continue;
                var a=squad[i];
                if(kind==Restart.GoalKick)
                {
                    if(Math.Abs(a.x)<=20160 && a.y*d<=-35500) Place(i,a.x,-d*35000);
                    continue;
                }
                int space=kind==Restart.Throw ? 2000 : 9150;
                int dx=a.x-px,dy=a.y-py;
                if((long)dx*dx+(long)dy*dy>=(long)space*space) continue;
                int sign=dx<0 ? -1 : 1;
                int left=px+sign*space;
                if(Math.Abs(left)>34000) left=px-sign*space;
                Place(i,left,a.y);
            }
        }

        void Stoppage()
        {
            EndMovement();
            slideV1=default;
            advantageUntil=0;
            for(int i=0;i<22;i++)
                if((bookingMask&(1<<i))!=0)
                {
                    cards[i]=Math.Min(2,cards[i]+1);
                    timeline[entries++%timeline.Length]=Minute+"'   "+(cards[i]==2 ? "Second yellow" : "Yellow")+"   /   "+squad[i].team;
                }
            bookingMask=0;
        }

        void Recall()
        {
            callbacks++;
            SetPiece(Restart.FreeKick,foulTeam,foulX,foulY,fouled);
            Log("Advantage recalled");
        }

        // Referee decisions use the contact point, before the carrier or defender moves again.
        public void Offence(int offender,ContactGrade grade,bool canPlayOn)
        {
            if(owner<0 || offender<0 || offender>=22 || offender/11==team ||
                grade==ContactGrade.Fair || restart!=Restart.None || finished || interval) return;
            if(Advantage) { Recall(); return; }
            foulX=x; foulY=y; fouled=owner; foulTeam=team;
            if(grade==ContactGrade.Reckless) bookingMask|=1<<offender;
            if(grade==ContactGrade.Excessive)
            {
                cards[offender]=2;
                timeline[entries++%timeline.Length]=Minute+"'   Red card   /   "+squad[offender].team;
            }
            if(Math.Abs(x)<=20160 && y*Direction(team)>=35500) { Penalty(team); return; }
            if(canPlayOn && grade!=ContactGrade.Excessive)
            {
                advantageUntil=tick+Hz*2;
                recovery[offender]=tick+Hz/2;
                Log("Advantage");
                return;
            }
            SetPiece(Restart.FreeKick,team,x,y,owner);
        }

        void CheckAdvantage()
        {
            if(!Advantage) return;
            if(team!=foulTeam) { Recall(); return; }
            if(shot || owner>=0 && (y-foulY)*Direction(team)>=3000)
                advantageUntil=0;
            else if(tick>=advantageUntil) Recall();
        }
    }
}
