using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    public sealed partial class FullMatch
    {
        // All distances are mm. Resolve once at release. Flight and save/load consume no more draws.
        public int finishing=54, balance=75, composure=78;
        public int shotSpread,airLoss,requestedX,requestedHeight;
        public bool underhit;

        // Ball side is relative to the player, independent of the target or camera.
        public Boot ballFoot, strikeFoot;
        public int weakFoot=50;
        Boot Preferred => squad[User].foot=="L" ? Boot.Left : Boot.Right;
        public Boot ContactFoot => ShowingFeint && (dribbleMove==DribbleMove.Stepover || dribbleMove==DribbleMove.Cut)
            ? (exitLane>0 ? Boot.Left : Boot.Right)
            : restart!=Restart.None || ballFoot==Boot.Auto ? Preferred : ballFoot;
        int WeakPenalty => ContactFoot==Preferred ? 0 : (100-Math.Clamp(weakFoot,0,100))/3;

        // Typical horizontal error in mm. Previewing must never consume replay draws.
        public int PlacementSpread(int side,int level,int power,ShotMethod style)
        {
            int metres=Distance(Ball,new Point(side*4*Direction(0),52111*Direction(0)))/1000;
            int beyond=Math.Max(0,metres-12);
            int over=Math.Max(0,power-80);
            int pressure=ContactPressure();
            int moving=Math.Min(140,Math.Abs(squad[User].vx)+Math.Abs(squad[User].vy));
            // A given strike-angle error displaces a close rebound far less than a long drive.
            int contact=pressure*(120-composure)/120+moving*(110-balance)/12;
            int difficulty=beyond*(26+2*beyond)+over*over*(metres+5)/32
                +contact*metres/25
                +Math.Max(0,Math.Abs(x)/1000-6)*28;
            if(restart==Restart.Penalty) difficulty=Math.Max(0,power-95)*45;
            int skill=Math.Clamp(finishing-WeakPenalty,0,100);
            int gap=100-skill;
            // Simultaneous height and width demand a cleaner strike than either alone.
            int width=Math.Clamp(Math.Abs(side)-400,0,450);
            int high=style==ShotMethod.LowDriven ? 0 : Math.Clamp(level-500,0,500);
            int risk=180+width+high/2+width*high/300;
            int placement=risk*gap/(32+gap/2)*Math.Min(metres,20)/12;
            // Less flight time for angular error on point-blank rebounds.
            if(metres<8) placement=placement*metres/8;
            // Keep the danger of aiming for both edges for all but perfect technique.
            // Modest angular error grows with range, with extra cost for a driven strike.
            int corner=width*high/500;
            // Range already dominates long attempts. Avoid charging twice for distance.
            int precision=(width/3+high/5+corner)*(90+over*2)/100;
            precision=precision*gap/(gap+10);
            int spread=difficulty*(155-skill)/100+placement+
                precision*Math.Clamp(Math.Min(metres,30-metres),0,12)/12;
            if(style==ShotMethod.Power) spread=spread*6/5;
            if(style==ShotMethod.Finesse) spread=spread*4/5;
            return Math.Clamp(spread,0,12000);
        }

        void StrikeContact(ref int speed)
        {
            requestedX=targetX;
            requestedHeight=rise;
            int range=Distance(Ball,new Point(targetX,targetY));
            int metres=range/1000;
            int beyond=Math.Max(0,metres-12);
            int over=Math.Max(0,shotPower-80);
            shotSpread=PlacementSpread(shotSide,shotLevel,shotPower,method);
            int Error() => (Roll(2001)+Roll(2001)-2000)*shotSpread/1000;
            if(shotSpread>0)
            {
                int lift=Error()*2/3+over*beyond;
                // Sample inwards/outwards relative to aim. Changing feet changes
                // precision and bend, never which corner benefits from a fixed replay seed.
                targetX+=Error()*(shotSide<0 ? -1 : 1)*Direction(team);
                rise=Math.Max(110,rise+(method==ShotMethod.LowDriven ? lift/5 : lift));
            }

            // A finite vertical launch speed prevents slow or distant shots gaining
            // arbitrary height to arrive under the bar. Let a short ball stay in play.
            airLoss=Math.Min(260,metres*5);
            int ticks=Math.Max(1,range*1000/(speed*(1000-airLoss)));
            int maxLift=method==ShotMethod.LowDriven ? 3200 : method==ShotMethod.Chip ? 10500 : 5200+shotPower*39;
            int ceiling=launchHeight+maxLift*ticks/Hz-(int)(9810L*ticks*ticks/(2*Hz*Hz));
            rise=Math.Min(rise,ceiling);
            int reach=speed*(45+shotPower/2);
            if(range>reach)
            {
                underhit=true;
                targetX=originX+(int)((long)(targetX-originX)*reach/range);
                targetY=originY+(int)((long)(targetY-originY)*reach/range);
            }
        }
    }
}
