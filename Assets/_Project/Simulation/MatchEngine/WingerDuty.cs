using System;

namespace Touchline.Domain
{
    public enum BreakPhase { Attack, Loss, Regain }
    public enum WingerDuty { HoldWidth, InsideSupport, Recover, Press, OfferFeet }

    public readonly struct RolePicture
    {
        public readonly WingerDuty Duty;
        public readonly Point Target;
        public readonly bool InPosition;

        public RolePicture(WingerDuty duty, Point target, bool inPosition)
        {
            Duty = duty; Target = target; InPosition = inPosition;
        }
    }

    [Serializable]
    public struct RoleProfile
    {
        public int width, press, separation, supportDepth, tolerance;

        // The caller supplies observed support, never a hypothetical fifth actor.
        public RolePicture Read(BreakState s, BreakPhase phase, bool visibleOverlap, bool covered)
        {
            int side = s.Mirrored ? -1 : 1;
            int wide = Math.Min(34000,12000 + 170*width);
            int x = wide, y = s.Ball.Y - supportDepth;
            int bx = side*s.Ball.X, wx = side*s.Winger.x;
            var duty = WingerDuty.HoldWidth;
            if (phase == BreakPhase.Loss)
            {
                int radius = 3000 + 70*press;
                if (covered && s.Ball.SquaredDistance(new Point(s.Winger.x,s.Winger.y)) <= (long)radius*radius)
                {
                    x = bx; y = s.Ball.Y; duty = WingerDuty.Press;
                }
                else
                {
                    x = bx/2; y = s.Ball.Y - separation; duty = WingerDuty.Recover;
                }
            }
            else if (visibleOverlap || phase == BreakPhase.Regain)
            {
                x = Math.Min(wide - separation,bx + separation);
                duty = visibleOverlap ? WingerDuty.InsideSupport : WingerDuty.OfferFeet;
            }
            var target = new Point(side*Math.Clamp(x,-34000,34000),Math.Clamp(y,0,52000));
            bool positioned = duty == WingerDuty.HoldWidth
                ? wx >= wide-tolerance && wx-bx >= separation && Math.Abs(y-s.Winger.y) <= tolerance
                : new Point(s.Winger.x,s.Winger.y).SquaredDistance(target) <= (long)tolerance*tolerance;
            return new RolePicture(duty,target,positioned);
        }
    }
}
