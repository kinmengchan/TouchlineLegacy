using System;

namespace Touchline.Domain
{
    [Serializable]
    public sealed partial class AcademyWeek
    {
        // GDD §§05 and 12. Practice is stored in half points, distances and match
        // simulation stay in FullMatch. No real-world time advances this calendar.
        public sealed class Activity
        {
            public readonly string name;
            public readonly int cost,load,skill,points;
            public Activity(string name,int cost,int load,int skill=-1,int points=0)
            {
                this.name=name; this.cost=cost; this.load=load; this.skill=skill; this.points=points;
            }
        }
        public static readonly Activity[] Sessions={
            new("Full rest",-20,-12), new("Active recovery",-12,-18),
            new("Finishing",18,10,4,2), new("Partner crossing",12,6,3,1),
            new("Receive across body",12,6,0,2), new("Shoulder check",10,5,17,2),
            new("Weak foot gates",12,5,8,2), new("Recovery runs",16,9,16,2),
            new("Short sprints",22,16,9,2), new("Shield and pivot",16,10,12,2),
            new("Keeper distribution",10,4,22,2), new("Film review",4,0,15,1),
            new("Family dinner",0,0), new("Combination play",12,0)
        };
        public int version=1, slot, energy=80, fatigue, sharpness=70, credits=150;
        public int chemistry, family, goals, wins, draws, played, repeated, inactive;
        public bool trained,recovered;
        public int[] ratings, practice=new int[24];
        public string last="",result="";
        public int Week => Math.Max(1,slot/21+1-pastGames);
        public int Day => slot/3%7;
        public int Period => slot%3;
        public bool Matchday => International || Day==5 && Period==1;
        public int Readiness => (60*energy+25*(100-fatigue)+15*sharpness+50)/100;
        public int Recommended => Readiness>=75 ? 90 : Readiness>=55 ? 60 : 30;
        public int Seed => 872101+(startYear-2026)*14+slot/21;
        public int Duty => Day switch { 1=>3, 2=>4, 3=>5, _=>1 };
        public bool Offered(int id)
        {
            if(Choosing || Matchday || id<0 || id>=Sessions.Length) return false;
            if(Period==0 && Day!=6) return id==Duty || id==1;
            return id<=1 || (Period==2 ? id==11 || id==12 : id!=12);
        }
        public bool Available(int id) => Offered(id) && energy>=Sessions[id].cost &&
            (fatigue<70 || Sessions[id].cost<16);
        static int Clamp(int n) => Math.Clamp(n,0,100);
        public AcademyWeek Preview(int id)
        {
            var copy=(AcademyWeek)MemberwiseClone();
            if(Registered) copy.national=national.PreviewCopy();
            copy.ratings=(int[])ratings.Clone();
            copy.practice=(int[])practice.Clone();
            return copy.Book(slot,id) ? copy : null;
        }
        public bool Book(int expected,int id)
        {
            if(slot!=expected || !Available(id)) return false;
            var a=Sessions[id];
            energy=Clamp(energy-a.cost);
            fatigue=Clamp(fatigue+a.load);
            if(id==12) family+=3;
            if(id==3 || id==13) chemistry+=2;
            if(id==1) recovered=true;
            if(a.skill>=0 && ratings[a.skill]<99)
            {
                int i=a.skill;
                PracticePoints(i,a.points*((repeated&(1<<id))==0 ? 2 : 1));
            }
            repeated|=1<<id;
            if(id>=2 && id!=12)
            {
                if(Period==0 && Day!=6) sharpness=Clamp(sharpness+4);
                trained=true;
            }
            Advance(a.name);
            return true;
        }
        void Advance(string title)
        {
            last=title;
            slot++;
            ReviewSelection();
            if(Period!=0) return;
            energy=Clamp(energy+25); fatigue=Clamp(fatigue-15);
            if(trained) inactive=0;
            else if(!recovered && ++inactive>2) sharpness=Clamp(sharpness-3);
            repeated=0; recovered=trained=false;
            if(Day==0) { credits+=60+weeklyBonus; last+=$"  /  +{60+weeklyBonus} weekly allowance"; }
        }
        public FullMatch Kickoff(bool simulate)
        {
            if(!Matchday) throw new InvalidOperationException("No fixture scheduled");
            var g=FullMatch.Start(FixtureSeed,awayFixture:Signed && !International && Away);
            if(International)
            {
                g.knockout=true;
                for(int i=0;i<22;i++) g.squad[i].team=i<11 ? national.country : national.Rival;
            }
            else if(Signed)
                for(int i=0;i<22;i++) g.squad[i].team=Team(i<11 ? 0 : Opponent);
            g.keyMoments=true;
            g.delegated=simulate;
            g.finishing=ratings[4]; g.balance=ratings[12]; g.composure=ratings[18];
            return g;
        }
        int FixtureSeed => International ? -Seed : Seed;
        public bool Complete(FullMatch g,Nation[] nations=null)
        {
            if(!Matchday || g.seed!=FixtureSeed || !g.finished || g.Practice || g.knockout!=International ||
                International && (g.squad[0].team!=national.country || g.squad[11].team!=national.Rival ||
                    g.goals[0]==g.goals[1] && (!g.penalties || g.penGoals[0]==g.penGoals[1]))) return false;
            if(Signed && !International && (g.squad[0].team!=Team(0) || g.squad[11].team!=Team(Opponent))) return false;
            Performance(g,International);
            int minutes=g.offMinute>0 ? Math.Min(90,g.offMinute) : 90;
            energy=Clamp(energy-(minutes+1)/2);
            fatigue=Clamp(fatigue+(minutes+2)/3);
            if(minutes>=30) sharpness=Clamp(sharpness+6);
            if(International)
            {
                int trophies=national.trophies;
                national.Resolve(g,startYear);
                if(national.trophies>trophies) campaign.cup=true;
                trained=true;
                Advance(national.lastScore);
                return true;
            }
            LeagueRound(g,nations);
            trained=true; played++; goals+=g.scored;
            if(g.goals[0]>g.goals[1]) wins++;
            else if(g.goals[0]==g.goals[1]) draws++;
            result=g.awayFixture ? $"{g.TeamCode(1)}  {g.goals[1]} – {g.goals[0]}  {g.TeamCode(0)}    /    {minutes} min" :
                $"{g.TeamCode(0)}  {g.goals[0]} – {g.goals[1]}  {g.TeamCode(1)}    /    {minutes} min";
            Advance(result);
            return true;
        }
    }
}
