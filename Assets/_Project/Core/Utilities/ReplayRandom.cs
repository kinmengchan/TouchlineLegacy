namespace Touchline.Domain
{
    // Xorshift32 v1. Each subsystem owns its stream and saves State with the replay.
    public struct ReplayRandom
    {
        public uint State { get; private set; }

        public ReplayRandom(uint seed) => State = seed;

        public uint Next()
        {
            // The all-zero state is absorbing. Reserve a nonzero fallback for seed zero.
            uint x = State == 0 ? 0x9E3779B9u : State;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            return State = x;
        }
    }
}
