using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    public enum DefenderStyle { None, Press, Screen, Read }

    public sealed partial class FullMatch
    {
        public DefenderStyle defenderDrillV1;

        public static FullMatch DefenderDrill(int seed,DefenderStyle style)
        {
            var g=Start(seed,Situation.Escape);
            g.defenderDrillV1=style;
            g.Place(14,g.x+1400,g.y+4100);
            return g;
        }

        // Identity sets appetite for risk. Ratings govern execution. Never consume match RNG.
        public DefenderStyle StyleAt(int slot)
        {
            if(slot<12 || slot>=22) return DefenderStyle.None;
            if(Practice) return slot==14 ? defenderDrillV1 : DefenderStyle.None;
            int id=squad[slot].id;
            string player=id>0 && id<=(footballers?.Length??0) ? footballers[id-1] : null;
            uint key=string.IsNullOrEmpty(player) ? WorldDraw.Hash(squad[slot].team??"")+(uint)id :
                WorldDraw.Hash(player);
            return (DefenderStyle)(1+key%3);
        }

        const int DuelRange=8500,ScreenDepth=1900,InsideShade=1200;
        // Called before the planning loop mutates velocities. Only visible movement is available.
        bool ReadCarrier(int slot,out Point aim)
        {
            aim=Ball;
            if(!ControllingTouch || lastMove!=MatchAction.Carry || slot<12 ||
                tick-controlStart<ReadDelay || GapTo(slot)>DuelRange || Sliding) return false;
            var style=StyleAt(slot);
            if(style==DefenderStyle.None) return false;
            int id=squad[slot].id,read=RatingOrDefault(readingV1,id);
            var runner=squad[User];
            int d=Direction(0);
            int inside=Math.Clamp(x/6,-InsideShade,InsideShade);
            var foot=TouchPoint;
            if(!GoalSide(slot))
            {
                // Recover diagonally toward goal before trying to come around the shoulder.
                int lead=4+read/10;
                aim=new Point(x+runner.vx*lead-inside/2,y+runner.vy*lead+d*900);
            }
            else if(style==DefenderStyle.Press || Distance(Ball,foot)>1400-read*3)
                aim=foot;
            else if(style==DefenderStyle.Screen)
                aim=new Point(x-inside,y+d*ScreenDepth);
            else
            {
                int lead=2+read/12;
                aim=new Point(foot.X+runner.vx*lead,foot.Y+runner.vy*lead+d*450);
            }
            return true;
        }

        bool RisksSlide(int slot,int gap)
        {
            var style=StyleAt(slot);
            if(style==DefenderStyle.None) return true;
            if(tick-controlStart<ReadDelay) return false;
            int tackle=RatingOrDefault(tacklingV1,squad[slot].id);
            int exposure=Distance(Ball,TouchPoint);
            if(style==DefenderStyle.Screen && exposure<1250 ||
                style==DefenderStyle.Read && exposure<1050) return false;
            int reach=style==DefenderStyle.Press ? 7100 : style==DefenderStyle.Screen ? 3300 : 5300;
            return gap<=reach+(tackle-65)*16-(cards[slot]==1 ? 1200 : 0);
        }
    }
}
