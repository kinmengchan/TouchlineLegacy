using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    [Serializable]
    public struct FlankReport
    {
        public int actor,startX,startY,markerX,markerY,markerVx,markerId,started,receiver;
        public int trend,reader,expires,decoys,recoveries,overlaps,anticipations;
        public int supportDepth;
        public int lastOutlet,lastThreat,lastPartner;
        public bool wasOffside,tracking,learned,followed,covered,supported,anticipated;
        public bool HasEvidence => decoys+recoveries+overlaps+anticipations>0;
    }

    public sealed partial class FullMatch
    {
        public FlankReport flankV1;
        public int rivalShirtsV1;
        const int WingBack=1, OppositeBack=13;

        bool FlankLive => !Practice && Manual && !delegated && owner>=0 && owner%11!=0 &&
            restart==Restart.None && !inAir && recovery[User]<=tick;

        // Find a progressive, legal outlet. In defence only count a previously open lane.
        int FlankOutlet(int blocker,bool blocked)
        {
            int mask=OffsideMask(team);
            for(int i=team*11+8;i<=team*11+10;i++)
            {
                if(!Available(i) || (mask&(1<<i))!=0) continue;
                var end=At(squad[i]);
                int gap=Distance(Ball,end);
                if((end.Y-y)*Direction(team)<OfferLead || gap<LinkSpace || gap>OfferRange ||
                    Math.Abs(end.X)>18000 || BlocksLane(Ball,end,gap,At(squad[blocker]))!=blocked ||
                    LaneBlocked(end,gap,blocker) ||
                    Distance(end,At(squad[Nearest(1-team,end,blocker)]))<OfferRoom) continue;
                return i;
            }
            return -1;
        }

        void ObserveFlank()
        {
            if(!FlankLive || owner==User) return;
            ref var f=ref flankV1;
            var wing=squad[User];
            var back=squad[OppositeBack];
            int d=Direction(0);
            if(f.actor!=squad[owner].id)
            {
                if(Math.Abs(steerX)+Math.Abs(steerY)<250) return;
                f.actor=squad[owner].id;
                f.started=tick;
                f.startX=wing.x; f.startY=wing.y;
                f.markerX=back.x; f.markerY=back.y; f.markerVx=back.vx; f.markerId=back.id;
                f.wasOffside=false;
                f.tracking=f.learned=f.followed=f.covered=f.supported=f.anticipated=false;
                f.receiver=team==1 ? FlankOutlet(User,false) :
                    Available(OppositeBack) ? FlankOutlet(OppositeBack,true) : -1;
                return;
            }
            if(tick-f.started>2*Hz) return;
            int lateral=(wing.x-f.startX)*d;
            if(team==0 && !f.learned && Math.Abs(lateral)>=1800 && steerX*lateral*d>0 &&
                wing.x*d>4000 && Distance(At(back),At(wing))<14000 && Available(OppositeBack))
            {
                // Learn once per carrier from the actual run, never the queued pass.
                int side=Math.Sign(lateral);
                f.trend=f.reader==back.id && tick<f.expires && Math.Sign(f.trend)==side ? 2*side : side;
                f.reader=back.id; f.expires=tick+90*Hz;
                f.learned=true;
            }
            int i=f.receiver;
            if(i<0 || f.covered || !Available(i) || (OffsideMask(team)&(1<<i))!=0) return;
            var end=At(squad[i]);
            int gap=Distance(Ball,end);
            if(gap<LinkSpace || gap>OfferRange || (end.Y-y)*Direction(team)<OfferLead) return;
            if(team==1)
            {
                var start=new Point(f.startX,f.startY);
                if((wing.y-f.startY)*d> -1500 || BlocksLane(Ball,end,gap,start) ||
                    !BlocksLane(Ball,end,gap,At(wing)) || LaneBlocked(end,gap,User) ||
                    Distance(end,At(squad[Nearest(0,end,User)]))<OfferRoom) return;
                f.recoveries++; f.lastThreat=squad[i].id;
            }
            else
            {
                // A marker leaving independently for the carrier is not a decoy.
                if(!f.followed || Nearest(1,Ball)==OppositeBack || x*d>=back.x*d || lateral<2500 || back.id!=f.markerId || !Available(OppositeBack) ||
                    (back.x-f.markerX)*d<1400 || Distance(At(back),At(wing))>9000 ||
                    !BlocksLane(Ball,end,gap,new Point(f.markerX,f.markerY)) ||
                    LaneBlocked(end,gap) || Distance(end,At(squad[Nearest(1,end)]))<OfferRoom) return;
                f.decoys++; f.lastOutlet=squad[i].id;
            }
            f.covered=true;
        }

        (int slot,int x,int y) ReadFlank(int press,int cover)
        {
            ref var f=ref flankV1;
            var none=(-1,0,0);
            if(!FlankLive || team!=0 || owner==User || f.actor!=squad[owner].id ||
                tick-f.started>2*Hz || y*Direction(0)<RunStart || y*Direction(0)>CutbackDepth) return none;
            int d=Direction(0);
            var wing=squad[User];
            var back=squad[OppositeBack];
            int shift=(wing.x-f.startX)*d;
            if(shift< -1200 && wing.x*d>0 && wing.x*d<WideChannel+5000 && Available(WingBack) &&
                Intent(0)>=0 && x*d>0 && Available(5) && squad[5].y*d<y*d)
            {
                int id=squad[owner].id;
                bool rival=(rivalShirtsV1&(1<<ShirtNumber(id)))!=0;
                bool creator=RatingOrDefault(throughPassingV1,id)>=80;
                int depth=rival ? 4500 : creator ? 10000 : 7500;
                f.supportDepth=depth;
                if(!f.supported) { f.overlaps++; f.supported=true; f.lastPartner=id; }
                return (WingBack,d*OutsideLane,d*Math.Min(OnsideLimit(0)-900,y*d+depth));
            }
            if(press==OppositeBack || cover==OppositeBack || !Available(OppositeBack) ||
                back.id!=f.markerId || Distance(At(wing),At(back))>12000 || wing.x*d<5000) return none;
            if(shift>1200 && wing.vx*d>0 && wing.x*d>back.x*d && x*d<back.x*d && f.markerVx*d<=0)
            {
                if(f.tracking && back.vx*d>0) f.followed=true;
                if(back.vx*d<=0) f.tracking=true;
                return (OppositeBack,wing.x-d*1300,wing.y+d*1800);
            }
            f.tracking=false;
            if(f.reader!=back.id || tick>=f.expires || Math.Abs(f.trend)<2 || f.learned || Math.Abs(wing.vx)<30) return none;
            if(!f.anticipated) { f.anticipated=true; f.anticipations++; }
            return (OppositeBack,wing.x+d*Math.Sign(f.trend)*1200,wing.y+d*2200);
        }
    }
}
