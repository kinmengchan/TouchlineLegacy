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
        // A short directional gesture sets weight directly. Holding still charges by time.
        public static int PassWeight(double seconds,Vector2 drag,Vector2 stick)
        {
            float pull=drag.magnitude>=Tap ? drag.magnitude/Push : stick.magnitude;
            if(seconds>=HoldSeconds || pull<.12f) return PassPower(seconds);
            return Mathf.RoundToInt(Mathf.Lerp(25,100,Mathf.InverseLerp(.12f,1,pull)));
        }
        const float Horizontal=850*.94f,Vertical=1000*.94f;
        public static Vector2 AimStick(int side,int level) =>
            Vector2.ClampMagnitude(new Vector2(side/Horizontal,level/Vertical),1);
        public static Point Aim(Vector2 raw) => new Point(
            Mathf.Clamp(Mathf.RoundToInt(Horizontal*raw.x),-1000,1000),
            Mathf.Clamp(Mathf.RoundToInt(Vertical*raw.y),-1000,1200));
        public static Vector2 Touch(Vector2 drag,Vector2 stick,bool steerTouch=true)
        {
            if(drag.magnitude<Tap) return stick.magnitude>.12f ? stick : Vector2.zero;
            // The right thumb supplies weight. Only aim with it when the left stick is neutral.
            Vector2 lane=steerTouch && stick.magnitude>.12f ? stick.normalized : drag.normalized;
            if(drag.magnitude>Push) return lane;
            return lane*Mathf.Lerp(.15f,.85f,(drag.magnitude-Tap)/(Push-Tap));
        }
    }
}
