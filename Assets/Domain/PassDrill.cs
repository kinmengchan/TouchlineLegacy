using System;
using System.Linq;

namespace Touchline.Domain
{
    public readonly struct Point
    {
        public readonly int X, Y;
        public Point(int x, int y) { X = x; Y = y; }

        public long SquaredDistance(Point other)
        {
            long x = X - other.X, y = Y - other.Y;
            return x * x + y * y;
        }

        // Round the full displacement from the origin, avoiding cumulative drift.
        public Point Towards(Point target, int distance, int length) =>
            distance >= length ? target : new Point(
                X + (int)((long)(target.X - X) * distance / length),
                Y + (int)((long)(target.Y - Y) * distance / length));
    }

    public readonly struct Marker
    {
        public readonly int Id;
        public readonly Point Position;
        public readonly Point Velocity; // mm/tick during reaction
        public Marker(int id, Point position, Point velocity = default)
        {
            Id = id;
            Position = position;
            Velocity = velocity;
        }

        public Point At(int tick) => new Point(
            Position.X + Velocity.X * Math.Min(tick, PassDrill.Reaction),
            Position.Y + Velocity.Y * Math.Min(tick, PassDrill.Reaction));
    }

    public enum Result { Flying, Received, Intercepted, Missed }

    // One committed pass at tick zero. All coordinates and travel are in mm.
    public sealed class PassDrill
    {
        public const int Hz = 60, Reaction = 12;
        const int BallStep = 250, DefenderStep = 100, ControlRadius = 500;
        readonly Point origin, target, receiver;
        readonly Marker[] defenders;
        readonly int length;
        public int Tick { get; private set; }
        public Point Ball { get; private set; }
        public Result Outcome { get; private set; }
        public int Interceptor { get; private set; } = -1;
        public ulong Hash { get; private set; } = 14695981039346656037UL;

        public PassDrill(int seed, Point from, Point aim, Point recipient, params Marker[] markers)
        {
            Ball = origin = from;
            target = aim;
            receiver = recipient;
            defenders = markers.OrderBy(m => m.Id).ToArray();
            length = (int)Math.Ceiling(Math.Sqrt(from.SquaredDistance(aim)));
            if (length == 0) throw new ArgumentException("A pass needs a direction.");
            Mix(seed);
            Mix(from); Mix(aim); Mix(recipient);
            foreach (var m in defenders) { Mix(m.Id); Mix(m.Position); Mix(m.Velocity); }
        }

        public double MarginSeconds()
        {
            double margin = double.PositiveInfinity;
            for (int d = 0; ; d = Math.Min(d + 500, length))
            {
                Point sample = origin.Towards(target, d, length);
                foreach (var m in defenders)
                {
                    double reach = Math.Sqrt(sample.SquaredDistance(m.At(Reaction)));
                    margin = Math.Min(margin, Reaction + reach / DefenderStep - (double)d / BallStep);
                }
                if (d == length) return margin / Hz;
            }
        }

        public void Step()
        {
            Tick++;
            if (Outcome == Result.Flying)
            {
                int end = Math.Min(length, Tick * BallStep);
                // Sweep the flight in millimetre order. After reaction the reachable
                // disc expands at 100/250 of ball speed. Compare without division.
                for (int d = (Tick - 1) * BallStep + 1; d <= end; d++)
                {
                    Ball = origin.Towards(target, d, length);
                    long radiusScaled = (long)(d - Reaction * BallStep) * DefenderStep;
                    if (radiusScaled < 0) continue;
                    foreach (var m in defenders)
                    {
                        if (Ball.SquaredDistance(m.At(Reaction)) * BallStep * BallStep >
                            radiusScaled * radiusScaled) continue;
                        Outcome = Result.Intercepted;
                        Interceptor = m.Id;
                        break;
                    }
                    if (Outcome == Result.Intercepted) break;
                }
                if (Outcome == Result.Flying && end == length)
                    Outcome = Ball.SquaredDistance(receiver) <= ControlRadius * ControlRadius
                        ? Result.Received : Result.Missed;
            }
            Mix(Tick); Mix(Ball); Mix((int)Outcome); Mix(Interceptor);
        }

        void Mix(Point p) { Mix(p.X); Mix(p.Y); }
        void Mix(int value) => Hash = unchecked((Hash ^ (uint)value) * 1099511628211UL);
    }
}
