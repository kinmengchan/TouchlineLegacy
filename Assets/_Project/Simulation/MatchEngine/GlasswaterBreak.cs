using System;

namespace Touchline.Domain
{
    // Public fields form the v1 contract for both the Unity and standalone readers.
    // Millimetres, mm/tick and unnormalised facing. Attack is +Y, right is +X.
    [Serializable]
    public struct BreakActor
    {
        public int id, x, y, vx, vy, faceX, faceY;
        public string team, foot;

        internal void Validate(int shirt, string club)
        {
            if (id != shirt || team != club || (foot != "R" && foot != "L") ||
                (faceX == 0 && faceY == 0) || x < -34000 || x > 34000 || y < 0 || y > 52000)
                throw new ArgumentException($"Invalid starting actor #{shirt}");
        }

        internal void Mirror()
        {
            x = -x;
            vx = -vx;
            faceX = -faceX;
            foot = foot == "R" ? "L" : "R";
        }
    }

    [Serializable]
    public struct BreakVariant
    {
        public string name;
        public int seed;
        public BreakActor defender;
    }

    [Serializable]
    public sealed class GlasswaterFixture
    {
        public int version, hz, clockSeconds, homeGoals, awayGoals, ballOwner, ballX, ballY;
        public BreakActor carrier, winger, keeper;
        public BreakVariant[] variants;

        public GlasswaterBreak Load(string name, bool mirrored = false)
        {
            if (version != 1 || hz != PassDrill.Hz || clockSeconds != 87*60+12 ||
                homeGoals != 1 || awayGoals != 1 || ballOwner != carrier.id ||
                ballY <= winger.y || ballY > 52000 || ballX < -34000 || ballX > 34000)
                throw new ArgumentException("Invalid Glasswater starting state");
            carrier.Validate(8, "club0");
            winger.Validate(7, "club0");
            keeper.Validate(1, "club1");
            if (variants == null || variants.Length != 3)
                throw new ArgumentException("Expected three pressure variants");

            BreakVariant? selected = null;
            int seen = 0;
            foreach (var variant in variants)
            {
                int bit = variant.name switch { "close" => 1, "follow" => 2, "delay" => 4, _ => 0 };
                if (bit == 0 || (seen & bit) != 0 || variant.seed <= 0)
                    throw new ArgumentException("Invalid or duplicate pressure variant");
                seen |= bit;
                variant.defender.Validate(4, keeper.team);
                if (variant.name == name) selected = variant;
            }
            if (!selected.HasValue) throw new ArgumentOutOfRangeException(nameof(name));
            var state = new BreakState
            {
                Variant = name, Seed = selected.Value.seed, ClockTicks = clockSeconds * hz,
                HomeGoals = homeGoals, AwayGoals = awayGoals, BallOwner = ballOwner,
                Ball = new Point(ballX, ballY), Carrier = carrier, Winger = winger,
                Defender = selected.Value.defender, Keeper = keeper
            };
            if (mirrored) state.Mirror();
            return new GlasswaterBreak(state);
        }
    }

    public struct BreakState
    {
        public string Variant;
        public bool Mirrored;
        public int Seed, ClockTicks, HomeGoals, AwayGoals, BallOwner;
        public Point Ball;
        public int BallHeight; // Centre above turf in mm. Zero denotes a grounded ball.
        public BreakActor Carrier, Winger, Defender, Keeper;

        public void Mirror()
        {
            Mirrored = !Mirrored;
            Ball = new Point(-Ball.X, Ball.Y);
            Carrier.Mirror();
            Winger.Mirror();
            Defender.Mirror();
            Keeper.Mirror();
        }

        // Sample at teammate contact. A position alone never awards a free kick.
        // Actor Y represents the eligible body line for these point proxies.
        public bool InOffsidePositionAtRelease(int receiverId)
        {
            int y = receiverId == Winger.id ? Winger.y :
                receiverId == Carrier.id ? Carrier.y :
                throw new ArgumentOutOfRangeException(nameof(receiverId));
            return y > 0 && y > Ball.Y && y > Math.Min(Defender.y, Keeper.y);
        }
    }

    public sealed class GlasswaterBreak
    {
        readonly BreakState start;
        public BreakState State;

        internal GlasswaterBreak(BreakState start)
        {
            this.start = start;
            Reset();
        }

        public void Reset() => State = start;
    }
}
