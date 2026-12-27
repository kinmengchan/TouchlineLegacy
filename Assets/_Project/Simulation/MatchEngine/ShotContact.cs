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

        void StrikeContact(ref int speed)
        {
            requestedX=targetX;
            requestedHeight=rise;
            int range=Distance(Ball,new Point(targetX,targetY));
            int metres=range/1000;
            int beyond=Math.Max(0,metres-12);
            int over=Math.Max(0,shotPower-80);
            int pressure=0;
            if(restart==Restart.None)
                for(int i=11;i<22;i++)
                    if(cards[i]<2) pressure=Math.Max(pressure,2300-GapTo(i));
            int moving=Math.Min(140,Math.Abs(squad[User].vx)+Math.Abs(squad[User].vy));
            // A given strike-angle error displaces a close rebound far less than a long drive.
            int contact=pressure*(120-composure)/120+moving*(110-balance)/12;
            int difficulty=beyond*(26+2*beyond)+over*over*(metres+5)/32
                +contact*metres/25
                +Math.Max(0,Math.Abs(originX)/1000-6)*28;
            // Fine placement still needs execution at close range, especially at both extremes.
            int edge=Math.Max(0,Math.Abs(shotSide)-550)+Math.Max(0,shotLevel-700);
            difficulty=Math.Max(difficulty,edge*Math.Min(metres,20)/30);
            if(method==ShotMethod.Power) difficulty=difficulty*6/5;
            if(method==ShotMethod.Finesse) difficulty=difficulty*4/5;
            // A stationary ball and a clear approach leave only the final overcharge band.
            if(restart==Restart.Penalty) difficulty=Math.Max(0,shotPower-95)*45;
            shotSpread=Math.Clamp(difficulty*(155-finishing)/100,0,12000);
            int Error() => (Roll(2001)+Roll(2001)-2000)*shotSpread/1000;
            if(shotSpread>0)
            {
                int lift=Error()*2/3+over*beyond;
                targetX+=Error()*(squad[owner].foot=="L" ? -1 : 1)*Direction(team);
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
