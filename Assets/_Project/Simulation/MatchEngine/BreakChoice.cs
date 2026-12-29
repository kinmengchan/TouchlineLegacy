using System;

namespace Touchline.Domain
{
    public struct Sighting
    {
        public BreakActor Last { get; private set; }
        public int Tick { get; private set; }
        public int Cue { get; private set; }
        public void See(BreakActor actor, int tick)
        {
            if (Last.id != actor.id || tick-Tick >= 90 ||
                Last.vx*actor.vx + Last.vy*actor.vy <= 0 && (Last.vx != actor.vx || Last.vy != actor.vy))
                Cue = tick;
            Last = actor;
            Tick = tick;
        }

        public BreakActor? Estimate(int now)
        {
            int age = now-Tick;
            if (Last.id == 0 || age < 0 || age >= 90) return null;
            var value = Last;
            value.x += Math.Min(30,age)*value.vx;
            value.y += Math.Min(30,age)*value.vy;
            if (age >= 30) value.vx = value.vy = 0;
            return value;
        }

        public bool Ready(int now, int rating, int passer, Rehearsal pattern = default)
        {
            if (!Estimate(now).HasValue) return false;
            int ticks = 18-(12*(Math.Clamp(rating,1,99)-1)+49)/98;
            if (now-Tick < 30 && pattern.From == passer && pattern.To == Last.id &&
                pattern.Direction == Math.Sign(Last.vy) && pattern.Direction != 0)
                ticks -= Rehearsal.Advance(pattern.Chemistry,pattern.Reps);
            return now-Cue >= Math.Max(3,ticks);
        }
    }

    public struct Rehearsal
    {
        public int From, To, Direction, Chemistry, Reps;
        public static int Advance(int chemistry,int reps) =>
            (6*Math.Clamp(chemistry,0,100)*Math.Clamp(reps,0,3)+150)/300;
    }

    public readonly struct Meeting
    {
        public readonly Point Target;
        public readonly int Arrival;
        public readonly int? Margin, Pressure;
        public static int Distance(Point a, Point b) => (int)Math.Ceiling(Math.Sqrt(a.SquaredDistance(b)));
        public static Point At(BreakActor a, int ticks = 0) =>
            new Point(a.x+a.vx*ticks,a.y+a.vy*ticks);

        public Meeting(Point ball, BreakActor runner, int preparation, BreakActor? marker)
        {
            int Flight(Point end) => (Distance(ball,end)+249)/250;
            Target = At(runner,preparation+Flight(At(runner)));
            Target = At(runner,preparation+Flight(Target));
            Arrival = preparation+Flight(Target);
            Margin = Pressure = null;
            if (!marker.HasValue) return;
            var defender = marker.Value;
            int length = Distance(ball,Target);
            for (int d=0;;d=Math.Min(length,d+500))
            {
                var sample = ball.Towards(Target,d,length);
                int contact = 12+(Distance(At(defender,12),sample)+99)/100;
                int margin = contact-preparation-(d+249)/250;
                Margin = Math.Min(Margin ?? int.MaxValue,margin);
                if (d == length) { Pressure = margin; break; }
            }
        }
    }

    public enum BreakAction { Settle, Carry, Pass, Shot }
    public readonly struct Preference
    {
        public readonly int Risk, Tempo, Initiative;
        public Preference(int risk, int tempo, int initiative)
        {
            Risk = Math.Clamp(risk,-100,100);
            Tempo = Math.Clamp(tempo,-100,100);
            Initiative = Math.Clamp(initiative,-100,100);
        }
        public static Preference Creator => new Preference(50,100,-100);
        public static Preference Patient => new Preference(0,-100,100);
        public static Preference Secure => new Preference(-100,0,-100);
    }

    public readonly struct Option
    {
        public readonly BreakAction Action;
        public readonly int C,R,P,B,Setup,Target,Adjusted;
        public int Score => 35*C+25*R+20*P+20*B;

        public Option(BreakAction action,int c,int r,int p,int b,Preference style = default,
            int setup = 0,int target = 0,int instruction = 0,bool called = false)
        {
            Action = action;
            Setup = setup;
            Target = target;
            C = Math.Clamp(c,0,100);
            R = Math.Clamp(r,0,100);
            P = Math.Clamp(p,0,100);
            B = Math.Clamp(b,0,100);
            int tags = action switch
            {
                BreakAction.Pass => style.Risk+style.Tempo-style.Initiative,
                BreakAction.Carry => style.Initiative-style.Tempo,
                BreakAction.Shot => style.Initiative,
                _ => -style.Risk
            };
            Adjusted = 35*C+25*R+20*P+20*B+Math.Clamp(2*tags,-400,400)
                +Math.Clamp(instruction,-200,200)+(called && action == BreakAction.Pass ? 100 : 0);
        }

        // Caller supplies feasible contacts only, including the previous intention if still safe.
        public static Option Pick(ReadOnlySpan<Option> options, Option? previous = null)
        {
            if (options.Length == 0) throw new ArgumentException("No feasible contacts");
            var best = options[0];
            foreach (var o in options) if (o.Score > best.Score) best = o;
            int floor = best.Score-800;
            Option? held = null;
            foreach (var o in options)
            {
                if (o.Score < floor) continue;
                if (previous?.Action == o.Action && previous?.Target == o.Target) held = o;
                if (o.Adjusted > best.Adjusted || o.Adjusted == best.Adjusted &&
                    (o.Setup,o.Action,o.Target).CompareTo((best.Setup,best.Action,best.Target)) < 0) best = o;
            }
            return held.HasValue && held.Value.Adjusted >= best.Adjusted-200 ? held.Value : best;
        }
    }
}
