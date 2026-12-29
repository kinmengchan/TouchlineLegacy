using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    public enum DefenderStyle { None, Press, Screen, Read }

    public sealed partial class FullMatch
    {
        public DefenderStyle defenderDrillV1;
        public bool trapDrillV1,receptionDrillV1;

        public static FullMatch TrapDrill(int seed)
        {
            var g=Start(seed,Situation.Escape);
            g.trapDrillV1=true;
            g.Place(User,26800,28000);
            g.Place(14,27600,30500);
            g.Place(15,22000,30900);
            g.Place(7,17500,24400);
            g.Claim(User);
            return g;
        }

        public static FullMatch ReceptionDrill(int seed)
        {
            var g=Start(seed,Situation.Finish);
            g.receptionDrillV1=true;
            g.pending=false;
            g.Place(7,22200,29000);
            g.Place(User,3500,39300);
            g.Place(8,-7000,39500);
            g.Place(14,11500,45800);
            g.Place(15,-12600,43700);
            g.Claim(7);
            g.Launch(MatchAction.Pass,User);
            g.Log("Incoming pass");
            return g;
        }

        public FullMatch RetryDrill(int retrySeed) =>
            receptionDrillV1 ? ReceptionDrill(seed) : trapDrillV1 ? TrapDrill(seed) :
            defenderDrillV1!=DefenderStyle.None ? DefenderDrill(seed,defenderDrillV1) :
            chopDrillV1 ? ChopDrill(seed) : Start(retrySeed,scenario);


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
            if(Practice && !trapDrillV1) return slot==14 ? defenderDrillV1 : DefenderStyle.None;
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

        // IDs survive substitutions. Zero means no assignment in older snapshots.
        public int presserV1,coverV1,breakActorV1,handoffsV1,doublesV1,breaksV1;
        public bool doublingV1;
        const int SwitchMargin=900,SupportRange=12500,TrapRange=6500;

        bool CanMark(int i) => i>=12 && i<22 && cards[i]<2 && recovery[i]<=tick &&
            !(SlideVisible && slideV1.slot==i);

        bool Coordinate(ref int press,ref int cover,out Point help)
        {
            help=default;
            if(!ControllingTouch || press==11 || GapTo(press)>SupportRange)
            {
                presserV1=coverV1=0; doublingV1=false;
                return false;
            }
            if(Practice && !trapDrillV1 || lastMove==MatchAction.Feint || tick-controlStart<ReadDelay) return false;
            int lead=-1,best=int.MaxValue;
            for(int i=12;i<22;i++)
            {
                if(!CanMark(i)) continue;
                int cost=GapTo(i)+(GoalSide(i) ? 0 : 2600)-(squad[i].id==presserV1 ? SwitchMargin : 0);
                if(cost<best) { best=cost; lead=i; }
            }
            if(lead<0 || GapTo(lead)>DuelRange)
            {
                presserV1=coverV1=0; doublingV1=false;
                return false;
            }
            if(presserV1!=0 && presserV1!=squad[lead].id) handoffsV1++;
            presserV1=squad[lead].id;
            press=lead;
            int d=Direction(0);
            int inside=Math.Clamp(x/4,-3600,3600);
            help=new Point(x-inside,y+d*3500);
            best=int.MaxValue; cover=-1;
            for(int i=12;i<22;i++)
            {
                if(i==lead || !CanMark(i) || GapTo(i)>SupportRange) continue;
                int cost=Distance(At(squad[i]),help)-(squad[i].id==coverV1 ? SwitchMargin : 0);
                if(cost<best) { best=cost; cover=i; }
            }
            coverV1=cover<0 ? 0 : squad[cover].id;
            // Never abandon a central runner to send a second man to the touchline.
            bool trap=cover>=0 && Math.Abs(x)>22000 && GapTo(cover)<TrapRange &&
                GapTo(lead)<3500 && GoalSide(lead) && (shield || Distance(Ball,TouchPoint)>1050);
            for(int i=1;trap && i<11;i++)
                if(i!=User && Available(i) && Math.Abs(squad[i].x)<16000 &&
                    (squad[i].y-y)*d>0 && Distance(At(squad[cover]),At(squad[i]))<8000) trap=false;
            if(trap)
            {
                if(!doublingV1) doublesV1++;
                help=new Point(x-Math.Sign(x)*1250,y+d*800);
            }
            doublingV1=trap;
            return cover>=0;
        }

        bool QuickOutlet()
        {
            if(breakActorV1==0 || team!=1 || owner<12 || squad[owner].id!=breakActorV1 ||
                age<PassDrill.Reaction || age>Hz || inAir) return false;
            int d=Direction(team),mask=OffsideMask(team),best=-1,value=0;
            for(int i=12;i<22;i++)
            {
                if(!Available(i) || (mask&(1<<i))!=0) continue;
                var target=At(squad[i],PassDrill.Reaction);
                int gain=(target.Y-y)*d,gap=Distance(Ball,target);
                if(gain<OfferLead || gap>OfferRange || LaneBlocked(target,gap)) continue;
                int room=Distance(target,At(squad[Nearest(0,target)]));
                if(room<OfferRoom || gain+Math.Min(6000,room)<=value) continue;
                value=gain+Math.Min(6000,room); best=i;
            }
            if(best<0) return false;
            breakActorV1=0; breaksV1++;
            Launch(MatchAction.Pass,best);
            return true;
        }

        bool RisksSlide(int slot,int gap)
        {
            var style=StyleAt(slot);
            if(style==DefenderStyle.None) return true;
            if(tick-controlStart<ReadDelay) return false;
            // In match play a covered fullback can stay upright. Preserve isolated drills.
            if((!Practice || trapDrillV1) && (presserV1!=0 && squad[slot].id!=presserV1 ||
                style==DefenderStyle.Screen && coverV1!=0 || doublingV1)) return false;
            int tackle=RatingOrDefault(tacklingV1,squad[slot].id);
            int exposure=Distance(Ball,TouchPoint);
            if(style==DefenderStyle.Screen && exposure<1250 ||
                style==DefenderStyle.Read && exposure<1050) return false;
            int reach=style==DefenderStyle.Press ? 7100 : style==DefenderStyle.Screen ? 3300 : 5300;
            return gap<=reach+(tackle-65)*16-(cards[slot]==1 ? 1200 : 0);
        }
    }
}
