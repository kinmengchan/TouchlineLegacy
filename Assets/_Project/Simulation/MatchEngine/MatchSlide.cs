using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    public enum SlideResult { None, Committed, Ball, Miss, Chopped, Foul }

    [Serializable]
    public struct SlideDuel
    {
        public SlideResult result;
        public bool armed,rear,backChop;
        public int slot,actor,victim,start,plant,dx,dy,reach,finish,chop,side,runX,runY;
    }

    public sealed partial class FullMatch
    {
        public SlideDuel slideV1;
        public bool chopDrillV1;
        public int[] tacklingV1,readingV1,agilityV1;
        public void SetDuelProfile(int id,int tackle,int read,int turn)
        {
            if(id<1 || id>32) return;
            if(tacklingV1==null || tacklingV1.Length<32) Array.Resize(ref tacklingV1,32);
            if(readingV1==null || readingV1.Length<32) Array.Resize(ref readingV1,32);
            if(agilityV1==null || agilityV1.Length<32) Array.Resize(ref agilityV1,32);
            tacklingV1[id-1]=tackle; readingV1[id-1]=read; agilityV1[id-1]=turn;
        }

        public static FullMatch ChopDrill(int seed)
        {
            var g=Start(seed,Situation.Escape);
            g.Place(User,8000,29500);
            // Leave one close escape before the leading boot reaches a straight carry.
            const int approachGap=5970;
            g.Place(14,8000,29500+approachGap);
            g.squad[User].vy=88;
            g.squad[14].vy=-75;
            g.Claim(User);
            g.chopDrillV1=true;
            return g;
        }

        const int GlideTicks=23;
        public bool Sliding => slideV1.result==SlideResult.Committed;
        public bool SlideVisible => slideV1.result!=SlideResult.None && slideV1.slot>=0 &&
            slideV1.slot<22 && squad[slideV1.slot].id==slideV1.actor &&
            (Sliding || tick<slideV1.finish+25);
        public bool CuttingAcross => slideV1.chop>0 && tick>=slideV1.chop && tick<slideV1.chop+ChopTicks &&
            ControllingTouch && slideV1.victim==User;

        void CommitSlide(int slot,int dx,int dy)
        {
            int id=squad[slot].id;
            int read=slot==User ? anticipation : RatingOrDefault(readingV1,id);
            int skill=slot==User ? tackling : RatingOrDefault(tacklingV1,id);
            int length=Math.Max(1,Distance(default,new Point(dx,dy)));
            slideV1=new SlideDuel {
                result=SlideResult.Committed,slot=slot,actor=id,victim=owner,start=tick,
                rear=(y-squad[slot].y)*Direction(team)>500 && Math.Abs(x-squad[slot].x)<680,
                plant=tick+(slot==User ? 4 : 19)+(70-read)/15,
                dx=dx*1000/length,dy=dy*1000/length,reach=850+skill*5
            };
            if(slot==User) duelUntil=slideV1.plant+GlideTicks;
            else carryUntil=Math.Max(carryUntil,slideV1.plant+GlideTicks+8);
            Log("Slide committed");
        }

        // Commit only to a visible, exposed forward stride. No access to the future exit.
        void ReadSlide()
        {
            if(SlideVisible || !ControllingTouch || lastMove!=MatchAction.Carry || Practice && !trapDrillV1 && !chopDrillV1 && defenderDrillV1==DefenderStyle.None ||
                tick-controlStart<4 || tick-controlStart>28 || tick%2!=0 || shield || inAir) return;
            var runner=squad[User];
            if(runner.vy*Direction(0)<35 || Distance(Ball,TouchPoint)<870) return;
            int i=Nearest(1,TouchPoint);
            if(i<12 || recovery[i]>tick || !GoalSide(i)) return;
            var defender=squad[i];
            int gap=GapTo(i);
            if(gap<3000 || gap>7500 || !RisksSlide(i,gap) || defender.vy*Direction(0)>85) return;
            // Project the observed stride into the tackling lane, including diagonal approaches.
            var target=TouchPoint;
            int lateral=Math.Abs(defender.x-x);
            int lead=lateral<1800 ? 8 : 24;
            int dx=target.X+runner.vx*lead-defender.x;
            int dy=target.Y+runner.vy*lead-defender.y;
            if(lateral<1800 ? gap>4300+runner.vy*Direction(0)*40 :
                Distance(default,new Point(dx,dy))>4180 || dy*Direction(0)>600) return;
            CommitSlide(i,dx,dy);
            int speed=Math.Max(1,Distance(default,new Point(runner.vx,runner.vy)));
            slideV1.runX=runner.vx*1000/speed;
            slideV1.runY=runner.vy*1000/speed;
        }

        void SlideStride()
        {
            ref var s=ref slideV1;
            if(!Sliding) return;
            if(owner!=s.victim || squad[s.slot].id!=s.actor || restart!=Restart.None || delegated ||
                recovery[s.slot]>tick || cards[s.slot]>=2)
            {
                FinishSlide(SlideResult.Miss);
                return;
            }
            int glide=tick-s.plant;
            int speed=glide<0 ? 27 : Math.Max(32,178-6*glide);
            ref var a=ref squad[s.slot];
            a.vx=s.dx*speed/1000; a.vy=s.dy*speed/1000;
            a.faceX=s.dx; a.faceY=s.dy;
            // A flick cannot retrieve an exposed ball. Keep the challenge
            // live until the runner actually catches up to the last touch.
            if(s.victim==User && s.chop==tick && touchTickV2==tick-1 &&
                Ball.SquaredDistance(new Point(touchXV2,touchYV2))>ChopRange*ChopRange)
                s.chop++;
            if(s.victim!=User || s.side!=0 || !Allows(Technique.Cut) || !ControllingTouch) return;
            int across=(s.runY*steerX-s.runX*steerY)/1000;
            // Compare against the approach at commitment, before steering
            // changes the runner's facing. A diagonal uses its stronger axis.
            int back=-(s.runX*steerX+s.runY*steerY)/1000;
            int intent=Math.Max(Math.Abs(across),back);
            if(intent<420) s.armed=true;
            if(!s.armed || intent<680 || tick<=s.start+1) return;
            s.backChop=back>Math.Abs(across);
            s.side=s.backChop && Math.Abs(across)<120 ? (Preferred==Boot.Right ? -1 : 1) : Math.Sign(across);
            s.chop=tick+2+(100-TechniqueSkill)/12;
            Log(s.backChop ? "Back chop" : "Chop");
        }

        void ChopStride()
        {
            if(!CuttingAcross) return;
            var s=slideV1;
            ref var runner=ref squad[User];
            int speed=74+(agility+balance)/4;
            // Keep the exit after a flick is released. Carry uses team space.
            int exitX=s.backChop ? -s.runX : s.runY*s.side;
            int exitY=s.backChop ? -s.runY : -s.runX*s.side;
            carryX=exitX*Direction(0);
            carryY=exitY*Direction(0);
            runner.vx=exitX*speed/1000;
            runner.vy=exitY*speed/1000;
        }

        const int ChopRange=650,ChopStep=315,ChopTicks=13;
        int ChopLead => 410+(100-dribbling)*2;

        Point ChopContact()
        {
            var s=slideV1;
            int elapsed=tick-s.chop;
            int reach=ChopLead;
            int lateral=s.side*Math.Min(1000,(elapsed+1)*200)*reach/1000;
            int forward=Math.Max(0,300-elapsed*145);
            if(s.backChop)
            {
                // Pass inside the standing boot, then release down the reverse lane.
                forward=550-(550+reach)*Math.Min(8,elapsed)/8;
                lateral=s.side*24*Math.Min(elapsed,Math.Max(0,10-elapsed));
            }
            var runner=squad[User];
            var target=new Point(Math.Clamp(runner.x+(s.runY*lateral+s.runX*forward)/1000,-34000,34000),
                Math.Clamp(runner.y+(-s.runX*lateral+s.runY*forward)/1000,-52000,52000));
            // Limit travel in world space so the ball cannot snap back from
            // the previous stride. Repeated reads in one tick must agree.
            var previous=new Point(touchXV2,touchYV2);
            if(touchTickV2==tick) return previous;
            if(touchTickV2!=tick-1 || touchTickV2<=controlStart) return target;
            int gap=Distance(previous,target);
            return gap<=ChopStep ? target : previous.Towards(target,ChopStep,gap);
        }

        void FinishSlide(SlideResult result)
        {
            ref var s=ref slideV1;
            s.result=result; s.finish=tick;
            int turn=s.slot==User ? agility : RatingOrDefault(agilityV1,s.actor);
            if(squad[s.slot].id==s.actor)
            {
                recovery[s.slot]=Math.Max(recovery[s.slot],tick+(result==SlideResult.Ball ? 32 : 57)-turn/5);
                squad[s.slot].vx=squad[s.slot].vy=0;
            }
            if(s.slot==User) duelUntil=0;
        }

        // At close range the contest ends before full extension. Scale the
        // first strides from the committed reach, keeping the 70-rated baseline.
        static int SlideReach(int reach,int glide)
        {
            const int baseline=1200,extension=135;
            int perTick=Math.Clamp(extension+(reach-baseline)/2,50,190);
            return Math.Min(reach,420+glide*perTick);
        }

        bool SlideContact()
        {
            ref var s=ref slideV1;
            if(!Sliding || s.victim!=owner) return false;
            int glide=tick-s.plant;
            if(glide<0) return false;
            var a=squad[s.slot];
            var point=TouchPoint;
            int dx=point.X-a.x,dy=point.Y-a.y;
            int along=(dx*s.dx+dy*s.dy)/1000;
            int cross=Math.Abs(dx*s.dy-dy*s.dx)/1000;
            bool behind=s.rear || (y-a.y)*Direction(team)>500;
            bool body=GapTo(s.slot)<590;
            if(body && (behind || cross>410 || shield))
            {
                int offender=s.slot;
                FinishSlide(SlideResult.Foul);
                Offence(offender,behind ? ContactGrade.Reckless : ContactGrade.Careless,false);
                return true;
            }
            if(!behind && (!shield || owner==User && !BodyBetween(s.slot,point)) && height<=550 && cross<=410 && along>=0 &&
                along<=SlideReach(s.reach,glide))
            {
                int tackler=s.slot;
                FinishSlide(SlideResult.Ball);
                if(tackler==User) tackles++;
                else losses++;
                recovery[owner]=tick+10;
                lastKicker=tackler; owner=receiver=-1;
                shield=false;
                offside=flight=launchHeight=height=bend=0;
                carryUntil=0; inAir=shot=false;
                originX=x=point.X; originY=y=point.Y;
                targetX=x+s.dx*3; targetY=y+s.dy*3;
                duration=16; rise=140;
                loose=poked=true;
                Log("Slide   /   Loose ball");
                return true;
            }
            if(glide<GlideTicks) return false;
            bool chop=s.chop>0 && tick>=s.chop && owner==User && GapTo(s.slot)>1150;
            FinishSlide(chop ? SlideResult.Chopped : SlideResult.Miss);
            if(s.slot==User) { missedPokes++; Signal(Setback.MissedTackle,owner); }
            Log(chop ? "Chop   /   Defender beaten" : "Slide missed");
            return false;
        }
    }
}
