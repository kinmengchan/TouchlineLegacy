using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    public enum ContactGrade { Fair, Careless, Reckless, Excessive }

    public sealed partial class FullMatch
    {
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
                cards[slot]>=2 || sight.Tick>tick || sight.Remaining(tick)==0 ||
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
