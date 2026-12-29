using System;

namespace Touchline.Domain
{
    public enum CoachPlan { None, Wide, Transition, Press }

    [Serializable]
    public struct ClubPlan
    {
        public int press,width,direct;
        public string pattern;
        public CoachPlan coach;

        public ClubPlan(int press,int width,int direct,string pattern,CoachPlan coach=CoachPlan.None)
        {
            this.press=Math.Clamp(press,0,100);
            this.width=Math.Clamp(width,0,100);
            this.direct=Math.Clamp(direct,0,100);
            this.pattern=pattern;
            this.coach=coach;
        }

        public static ClubPlan From(AcademyCatalogue.Club club) =>
            new ClubPlan(club.press,club.width,club.direct,club.pattern);

        public static ClubPlan Generated(string name,CoachPlan coach)
        {
            // Club preferences survive a change of manager. Never advance the match stream.
            uint state=WorldDraw.Hash("club/"+name);
            return new ClubPlan(30+WorldDraw.Roll(ref state,51),35+WorldDraw.Roll(ref state,51),
                25+WorldDraw.Roll(ref state,56),"club",coach);
        }

        public string Label => coach==CoachPlan.Wide ? "Wide combinations" :
            coach==CoachPlan.Transition ? "Quick transitions" : coach==CoachPlan.Press ? "High press" :
            pattern switch {
                "cutback"=>"Patient cutbacks", "counterpress"=>"Counterpress",
                "late_runner"=>"Late runners", "free_role"=>"Roaming forwards",
                "outlet"=>"Long outlets", "switch"=>"Switch play",
                "second_ball"=>"Second balls", "trap"=>"Pressing traps",
                _=>direct>=65 ? "Direct play" : width>=65 ? "Wide play" : "Balanced"
            };
    }

    public sealed partial class FullMatch
    {
        public ClubPlan usV1,themV1;
        // Positive intent chases a deficit. Negative intent protects a lead.
        public int roleRevisionTick,announcedIntentV1,activeIntentV1;
        const int ChaseMinute=65,FinalPushMinute=82,InstructionTicks=3*Hz;
        public ClubPlan PlanFor(int side)
        {
            var plan=side==0 ? usV1 : themV1;
            // Old saves have no stored plan.
            return string.IsNullOrEmpty(plan.pattern) ? new ClubPlan(60,76,50,"balanced") : plan;
        }

        public int Intent(int side) => side==0 ? activeIntentV1 : -activeIntentV1;
        public bool TacticalNotice => roleRevisionTick>0 && tick-roleRevisionTick<InstructionTicks &&
            !Practice && !penalties && !finished && !interval && !celebrate;
        public string Instruction => announcedIntentV1 switch {
            2=>"BEHIND   /   Attack the box until level",
            1=>"BEHIND   /   Cut inside until level",
            -1=>"AHEAD   /   Track back while ahead",
            -2=>"AHEAD   /   Hold shape while ahead",
            _=>"LEVEL   /   Resume your usual role"
        };

        void UpdateTactics()
        {
            if(period!=2 || Minute<ChaseMinute) return;
            int margin=goals[0]-goals[1]+(returnLeg ? aggregateLead : 0);
            int wanted=-Math.Sign(margin)*(Minute>=FinalPushMinute ? 2 : 1);
            if(wanted!=announcedIntentV1)
            {
                // Announce only at a restart or quiet midfield possession.
                if(Advantage || pending || loose || shot || owner<0 || challenged || LinkedPlay ||
                    restart==Restart.None && (owner==User || age<30 || Math.Abs(y)>RunStart)) return;
                announcedIntentV1=wanted;
                roleRevisionTick=tick;
            }
            if(!TacticalNotice) activeIntentV1=announcedIntentV1;
        }

        public int PressRadius(int side)
        {
            var p=PlanFor(side);
            int press=p.press+(p.coach==CoachPlan.Press ? 12 : 0)+10*Intent(side);
            return 3000+70*Math.Clamp(press,0,100);
        }

        public int WingLane(int side)
        {
            var p=PlanFor(side);
            return 12000+170*Math.Clamp(p.width+(p.coach==CoachPlan.Wide ? 10 : 0),0,100);
        }

        // One preference point is 1000 units in the existing millimetre-based outlet score.
        int OutletPreference(int slot,int gap,int progress)
        {
            var p=PlanFor(team);
            int risk=Math.Clamp(p.direct-50+15*Intent(team)+(p.coach==CoachPlan.Transition ? 12 : 0),-50,50);
            int bias=risk*Math.Clamp(gap-12000+progress/2,-14000,14000)/500;
            bool wide=slot%11==6 || slot%11==10;
            if(p.coach==CoachPlan.Wide && wide) bias+=600;
            bool preferred=p.pattern switch {
                "cutback"=>gap<12000, "switch"=>squad[slot].x*x<0 && wide,
                "outlet"=>progress>12000, "late_runner"=>slot%11==7 || slot%11==9,
                "free_role"=>slot%11==8, "second_ball"=>gap>18000,
                "trap" or "counterpress"=>progress>6000, _=>false
            };
            return Math.Clamp(bias+(preferred ? 600 : 0),-2000,2000);
        }
    }
}
