using System;

namespace Touchline.Domain
{
    public enum SupportAction { Hold, Short, Wide, Penetrate, Cover }

    public readonly struct SupportClaim
    {
        public readonly int Id, Duty, Arrival;
        public readonly SupportAction Action;
        public readonly Point Target;

        public SupportClaim(BreakActor actor, SupportAction action, Point target, int duty, int speed)
        {
            Id = actor.id;
            Action = action;
            Target = target;
            Duty = duty;
            Arrival = (int)Math.Ceiling(Math.Sqrt(target.SquaredDistance(new Point(actor.x,actor.y)))/speed);
        }

        public bool Wins(SupportClaim other) => Duty != other.Duty ? Duty > other.Duty :
            Arrival != other.Arrival ? Arrival < other.Arrival : Id < other.Id;
    }

    // Claims are built from one observed picture. The human is never moved by this planner.
    public sealed class SupportPlan
    {
        public SupportClaim Current { get; private set; }
        public int LastReview { get; private set; } = -1;
        public const int Cadence = 6;

        public static SupportClaim Propose(BreakState s, BreakActor actor, RoleProfile role, int speed, SupportAction action)
        {
            int side = s.Mirrored ? -1 : 1;
            int wide = side*(12000+role.width*170);
            var point = action switch
            {
                SupportAction.Short => new Point(s.Ball.X+side*role.separation,s.Ball.Y-role.supportDepth),
                SupportAction.Wide => new Point(wide,s.Ball.Y-role.supportDepth),
                SupportAction.Penetrate => new Point((s.Ball.X+wide)/2,s.Ball.Y+role.separation),
                SupportAction.Cover => new Point(s.Ball.X/2,s.Ball.Y-role.separation),
                _ => new Point(actor.x,actor.y)
            };
            var target = new Point(Math.Clamp(point.X,-34000,34000),Math.Clamp(point.Y,0,52000));
            int duty = action == SupportAction.Wide && actor.id == s.Winger.id ||
                       action == SupportAction.Cover && actor.id == s.Carrier.id ? 2 : 1;
            return new SupportClaim(actor,action,target,duty,speed);
        }

        public SupportClaim Review(BreakState seen, BreakActor actor, SupportClaim occupied, RoleProfile role,
            int speed, bool turnover = false)
        {
            if (!turnover && LastReview >= 0 && seen.ClockTicks-LastReview < Cadence) return Current;
            LastReview = seen.ClockTicks;
            int gap = role.separation/2;
            bool Blocks(SupportClaim c) => Math.Abs(c.Target.X-occupied.Target.X)<gap &&
                Math.Abs(c.Target.Y-occupied.Target.Y)<gap && !c.Wins(occupied);
            int bestScore = int.MinValue;
            SupportClaim best = default;
            for (int i=0; i<= (int)SupportAction.Cover;i++)
            {
                var c = Propose(seen,actor,role,speed,(SupportAction)i);
                if (Blocks(c) || c.Arrival > 4*PassDrill.Hz) continue;
                int score = c.Duty*PassDrill.Hz - c.Arrival;
                if (c.Action == SupportAction.Hold) score += Cadence;
                if (c.Action == SupportAction.Penetrate && !turnover) score += PassDrill.Hz;
                if (c.Action == SupportAction.Cover && turnover) score += 4*PassDrill.Hz;
                if (Current.Id == actor.id && Current.Action == c.Action) score += PassDrill.Hz/2;
                if (score > bestScore) { best = c; bestScore = score; }
            }
            if (bestScore == int.MinValue)
            {
                var retreat = new Point(actor.x,actor.y < gap ? actor.y+gap : actor.y-gap);
                best = new SupportClaim(actor,SupportAction.Cover,retreat,1,speed);
            }
            if (!turnover && Current.Id == actor.id && !Blocks(Current) &&
                Current.Action == best.Action && Current.Target.SquaredDistance(best.Target) < (long)gap*gap)
                return Current;
            return Current = best;
        }

        public static void Move(ref BreakActor actor, Point target, int speed)
        {
            var here = new Point(actor.x,actor.y);
            int distance = (int)Math.Ceiling(Math.Sqrt(here.SquaredDistance(target)));
            var next = here.Towards(target,speed,distance);
            actor.vx = next.X-actor.x;
            actor.vy = next.Y-actor.y;
            actor.x = next.X;
            actor.y = next.Y;
            if (distance > 0) { actor.faceX = actor.vx; actor.faceY = actor.vy; }
        }
    }
}
