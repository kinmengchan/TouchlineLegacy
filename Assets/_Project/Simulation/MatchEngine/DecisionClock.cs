using System;

namespace Touchline.Domain
{
    public enum ReceiveTiming { Guided, Standard, Untimed }

    // Split wall time at the start of a window, its deadline and each simulation step.
    public sealed class DecisionClock
    {
        const double SlowHz=9, Limit=4, Epsilon=1e-9;
        double fraction;
        int contact;
        public bool Active { get; private set; }
        public ReceiveTiming Mode { get; set; } = ReceiveTiming.Standard;
        public bool Untimed
        {
            get => Mode==ReceiveTiming.Untimed;
            set => Mode=value ? ReceiveTiming.Untimed : ReceiveTiming.Standard;
        }
        public bool Choosing => Active && Mode==ReceiveTiming.Guided && nearContact;
        bool nearContact;
        public void Approach(bool near) => nearContact=near;
        public double Elapsed { get; private set; }
        public bool TimedOut { get; private set; }
        public bool Start(int id)
        {
            if (id<=contact) return false;
            contact=id;
            nearContact=false;
            Active=true;
            TimedOut=false;
            Elapsed=0;
            return true;
        }
        public void End() => Active=false;

        public bool Next(ref double seconds)
        {
            while (seconds>Epsilon)
            {
                if (Active && (Untimed || Choosing)) { seconds=0; return false; }
                bool guided=Active && Mode==ReceiveTiming.Guided;
                double rate=guided ? PassDrill.Hz*.5 : Active ? SlowHz : PassDrill.Hz;
                double advance=Math.Min(seconds,(1-fraction)/rate);
                if (Active && !guided) advance=Math.Min(advance,Limit-Elapsed);
                seconds-=advance;
                fraction+=advance*rate;
                if (Active && !guided)
                {
                    Elapsed+=advance;
                    if (Elapsed>=Limit-Epsilon)
                    {
                        Active=false;
                        TimedOut=true;
                    }
                }
                if (fraction>=1-Epsilon)
                {
                    fraction=0;
                    return true;
                }
            }
            return false;
        }
    }
}

