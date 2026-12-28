using System;

namespace Touchline.Domain
{
    // The observer is at eye height. Compare projected lateral separation with a torso radius.
    public struct ScanMemory
    {
        public BreakActor Last { get; private set; }
        public int Tick { get; private set; }
        public bool Visible { get; private set; }
        public int Occlusions { get; private set; }
        public int Remaining(int now) => Last.id==0 ? 0 : Math.Clamp(90-(now-Tick),0,90);

        public static bool Blocks(BreakActor observer,BreakActor actor,BreakActor b,int radius=240)
        {
            if(b.id==0) return false;
            long dx=actor.x-observer.x,dy=actor.y-observer.y;
            long length=dx*dx+dy*dy;
            long x=b.x-observer.x,y=b.y-observer.y;
            long along=x*dx+y*dy;
            if(along<=0 || along>=length) return false;
            return Math.Abs(x*dy-y*dx)<radius*Math.Sqrt(length);
        }

        public void ObserveSquad(FullMatch game,int slot,bool inView)
        {
            var observer=game.squad[FullMatch.User];
            var actor=game.squad[slot];
            bool blocked=false;
            if(inView)
                for(int i=0;i<game.squad.Length;i++)
                    if(game.cards[i]<2 && Blocks(observer,actor,game.squad[i]))
                    { blocked=true; break; }
            if(blocked && Visible) Occlusions++;
            Visible=inView && !blocked;
            if(Visible) { Last=actor; Tick=game.tick; }
        }

        public void Observe(int tick,BreakActor observer,BreakActor actor,bool inFrustum,
            BreakActor blocker,BreakActor other)
        {
            bool blocked=inFrustum && (Blocks(observer,actor,blocker) || Blocks(observer,actor,other));
            if (blocked && Visible) Occlusions++;
            Visible=inFrustum && !blocked;
            if (Visible) { Last=actor; Tick=tick; }
        }
    }
}
