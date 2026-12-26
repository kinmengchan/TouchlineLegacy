#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Touchline.Domain;
using UnityEngine;

namespace Touchline.Presentation
{
    // Build-time fixture adapter for the existing TL001 drill. No scene or frame input.
    public sealed class WingerSmoke : MonoBehaviour
    {
        [HideInInspector] public string fixture;

        // Field names are the JSON contract of data/winger.json.
#pragma warning disable CS0649
        [Serializable] class Attack { public int[] CM, RW, RB; }
        [Serializable] class Defence { public int[] CB, DM, GK, RCB; }
        [Serializable] class Side { public int[] LB; }
        [Serializable] class Variants { public Side inside, outside; }
        [Serializable] class Fixture
        {
            public int seed, hz;
            public string ballOwner;
            public Attack attack;
            public Defence defence;
            public Variants variants;
        }
#pragma warning restore CS0649

        static Point Metres(int[] p) => new Point(checked(p[0] * 1000), checked(p[1] * 1000));

        public static ulong ReplayPair(string json, bool outside, Result expected)
        {
            var w = JsonUtility.FromJson<Fixture>(json);
            if (w.seed != 71 || w.hz != PassDrill.Hz || w.ballOwner != "CM")
                throw new ArgumentException("Expected the original seed-71 CM drill.");

            var lb = outside ? w.variants.outside : w.variants.inside;
            // Match the runner's ordinal defender IDs, independent of JSON field order.
            var defenders = new[] {
                new Marker(0, Metres(w.defence.CB)), new Marker(1, Metres(w.defence.DM)),
                new Marker(2, Metres(w.defence.GK)), new Marker(3, Metres(lb.LB)),
                new Marker(4, Metres(w.defence.RCB))
            };
            var receiver = Metres(expected == Result.Intercepted ? w.attack.RW : w.attack.RB);
            var aim = expected == Result.Missed ? new Point(receiver.X, receiver.Y - 2000) : receiver;
            PassDrill StartDrill() => new PassDrill(w.seed, Metres(w.attack.CM), aim, receiver, defenders);
            var first = StartDrill();
            var second = StartDrill();
            for (int tick = 1; tick <= 600; tick++)
            {
                first.Step();
                second.Step();
                if (first.Tick != tick || second.Tick != tick || first.Hash != second.Hash)
                    throw new InvalidOperationException($"TL001 replay diverged at tick {tick}");
            }
            if (first.Outcome != expected || second.Outcome != expected)
                throw new InvalidOperationException($"Expected {expected}, got {first.Outcome} and {second.Outcome}");
            return first.Hash;
        }

        void Awake()
        {
            foreach (bool outside in new[] { false, true })
            foreach (var result in new[] { Result.Intercepted, Result.Received, Result.Missed })
            {
                ulong hash = ReplayPair(fixture, outside, result);
                string side = outside ? "outside" : "inside";
                Debug.Log($"TL002-A seed=71 ticks=600 runs=2 {side} {result} hash={hash:X16}");
            }
        }
    }
}
#endif
