using UnityEngine;
using Touchline.Domain;

namespace Touchline.Presentation
{
    // Panel units, positive Y towards goal. Shared by the break and full fixture.
    internal static class WingerGestures
    {
        public const float Tap=7, Push=56, Cancel=122, Radius=44;
        public const double HoldSeconds=.18;
        public static int Charge(double seconds) => Mathf.Clamp(Mathf.RoundToInt((float)seconds*100),1,100);
        public static int PassPower(double seconds) => seconds<HoldSeconds ? 75 : Mathf.Max(25,Charge(seconds));
        public static Point Aim(Vector2 raw) => new Point(
            Mathf.Clamp(Mathf.RoundToInt(850*.94f*raw.x),-1000,1000),
            Mathf.Clamp(Mathf.RoundToInt(1000*.94f*raw.y),-1000,1200));
        public static Vector2 Touch(Vector2 drag,Vector2 stick)
        {
            if(drag.magnitude<Tap) return stick.magnitude>.12f ? stick : Vector2.zero;
            if(drag.magnitude>Push) return drag.normalized;
            return drag.normalized*Mathf.Lerp(.15f,.85f,(drag.magnitude-Tap)/(Push-Tap));
        }
    }
}
