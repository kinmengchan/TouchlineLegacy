using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    [Serializable]
    public struct RunLink
    {
        public int available, recognised, selected, reached;
    }

    [Serializable]
    public struct MovementReport
    {
        public RunLink[] links;
        public int offers, process, reached, best, minute, passer;
        public int offsideMinute;
        // One episode per carrier possession. Keep the strongest sample across saves.
        public int actor, startX, startY, quality, delivery;
        public bool seen;
        public int Score => (process*100/85+100)/(offers+2);
    }

    public sealed partial class FullMatch
    {
        public MovementReport movementV1;
        public int partnerReadV1;

        void ObserveMovement()
        {
            if(!PlayerOutlet || owner==User || inAir || Math.Abs(steerX)+Math.Abs(steerY)<250) return;
            ref var report=ref movementV1;
            var runner=squad[User];
            var passer=squad[owner];
            if(report.actor!=passer.id)
            {
                report.actor=passer.id;
                report.startX=runner.x;
                report.startY=runner.y;
                report.quality=0;
                report.seen=false;
                return;
            }
            if(Distance(new Point(report.startX,report.startY),At(runner))<1200 || !Available(User)) return;
            if((OffsideMask(0)&(1<<User))!=0)
            {
                if(GapTo(User)<=OfferRange && report.quality==0)
                {
                    report.offsideMinute=Minute+1;
                    flankV1.wasOffside=true;
                }
                return;
            }
            if(!ClearOffer(false,out var target)) return;
            long facing=(long)passer.faceX*(target.X-x)+(long)passer.faceY*(target.Y-y);
            if(facing<0 && (age<SettleTicks || GapTo(Nearest(1,Ball))<OfferRoom)) return;

            int d=Direction(0);
            int timing=age<ReleaseAfter ? 20 : 12;
            int space=Math.Min(25,Distance(target,At(squad[Nearest(1,target)]))/200);
            int role=target.X*d>=WingLane(0)/2 || target.Y*d>=CutbackDepth ? 20 : 10;
            int quality=timing+20+space+role;
            if(report.links==null || report.links.Length<33) Array.Resize(ref report.links,33);
            if(report.quality==0)
            {
                report.links[passer.id].available++;
                report.offers++;
            }
            if(quality<=report.quality) return;
            report.process+=quality-report.quality;
            report.quality=quality;
            if(quality>report.best)
            {
                report.best=quality;
                report.minute=Minute+1;
                report.passer=passer.id;
            }
        }

        void RecogniseMovement()
        {
            ref var r=ref movementV1;
            if(r.quality==0 || r.seen || owner<0 || squad[owner].id!=r.actor) return;
            r.links[r.actor].recognised++;
            r.seen=true;
        }

        void ReleaseMovement()
        {
            ref var r=ref movementV1;
            if(r.quality>0 && r.actor==squad[owner].id && !shot && receiver==User &&
                (OffsideMask(0)&(1<<User))==0 && ClearOffer(false,out _))
            {
                RecogniseMovement();
                r.links[r.actor].selected++;
                r.delivery=r.actor;
            }
            r.actor=r.quality=0;
        }

        void EndMovement(int winner=-1)
        {
            ref var r=ref movementV1;
            if(r.delivery!=0 && winner==User && receiver==User && !loose && restart==Restart.None)
            {
                r.links[r.delivery].reached++;
                r.reached++;
            }
            flankV1.actor=0;
            r.actor=r.quality=r.delivery=0;
        }
    }
}
