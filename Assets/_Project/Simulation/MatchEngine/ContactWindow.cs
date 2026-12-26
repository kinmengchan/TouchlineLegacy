using System;

namespace Touchline.Domain
{
    [Flags]
    public enum ContactOptions { Routine=0, Return=1, Finish=2, Pressure=4, Contest=8, Carry=16 }

    public sealed class ContactWindow
    {
        public const int Horizon=PassDrill.Hz*6/5;
        public int Count { get; private set; }
        public int Tick { get; private set; }
        public Point Target { get; private set; }
        (int possession,int touch,BreakPhase phase,int revision) last;

        // The flight is bounded by the actual remaining distance. No extrapolation past a dead ball.
        public bool TryOpen(int possession,int touch,BreakPhase phase,int revision,int now,
            BreakActor player,Point ball,Point end,int ballStep,int maxSpeed,int acceleration,
            int radius,ContactOptions options)
        {
            var key=(possession,touch,phase,revision);
            if (options==ContactOptions.Routine || Count>0 && last==key) return false;
            if (acceleration<=0 || ballStep<0 || maxSpeed<=0 || radius<0)
                throw new ArgumentOutOfRangeException();
            int length=Meeting.Distance(ball,end);
            for (int t=0;t<=Horizon;t++)
            {
                var target=ball.Towards(end,ballStep*t,length);
                var projected=player;
                // Integrating existing velocity consumes the same acceleration budget on reversal.
                for (int j=0;j<t;j++)
                {
                    var here=Meeting.At(projected);
                    int gap=Meeting.Distance(here,target);
                    if (gap<=radius) break;
                    var desired=here.Towards(target,maxSpeed,gap);
                    var velocity=new Point(projected.vx,projected.vy);
                    var wanted=new Point(desired.X-here.X,desired.Y-here.Y);
                    var step=velocity.Towards(wanted,acceleration,Meeting.Distance(velocity,wanted));
                    projected.vx=step.X;
                    projected.vy=step.Y;
                    projected.x+=step.X;
                    projected.y+=step.Y;
                }
                if (Meeting.Distance(Meeting.At(projected),target)<=radius)
                {
                    last=key;
                    Count++;
                    Tick=now+t;
                    Target=target;
                    return true;
                }
                if (ballStep>0 && t*ballStep>=length) break;
            }
            return false;
        }
    }
}
