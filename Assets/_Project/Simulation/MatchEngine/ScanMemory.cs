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

        public void Observe(int tick,BreakActor observer,BreakActor actor,bool inFrustum,
            BreakActor blocker,BreakActor other)
        {
            long dx=actor.x-observer.x,dy=actor.y-observer.y;
            long length=dx*dx+dy*dy;
            bool Blocks(BreakActor b)
            {
                if (b.id==0) return false;
                long x=b.x-observer.x,y=b.y-observer.y;
                long along=x*dx+y*dy;
                if (along<=0 || along>=length) return false;
                long cross=x*dy-y*dx;
                return Math.Abs(cross)<240*Math.Sqrt(length);
            }
            bool blocked=inFrustum && (Blocks(blocker) || Blocks(other));
            if (blocked && Visible) Occlusions++;
            Visible=inFrustum && !blocked;
            if (Visible) { Last=actor; Tick=tick; }
        }
    }
}
