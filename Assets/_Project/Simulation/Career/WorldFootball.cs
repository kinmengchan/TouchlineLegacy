using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class Nation
    {
        public int strength;
        public string code,name,region,cup,district;
        public string[] leagues;
        public int[] sizes;
        public int Count(int tier) => sizes==null || sizes.Length==0 ? 8 : sizes[tier];
        public int Games(int tier) => 2*(Count(tier)-1);
        public int Offset(int tier) => OffsetOf(sizes,tier);
        internal static int OffsetOf(int[] counts,int tier)
        {
            if(counts==null || counts.Length==0) return tier*8;
            int offset=0;
            for(int i=0;i<tier;i++) offset+=counts[i];
            return offset;
        }
    }

    // Remote divisions can be reconstructed without storing every club in every save.
    public sealed class LeaguePyramid
    {
        public sealed class Team
        {
            public string name;
            public int points,goals,against,wins;
        }
        public readonly Team[] table;
        public readonly WorldSquads squads;
        static readonly string[] Districts={"Port","Vale","Crest","Grove","Gate","Heights","Park","Bay",
            "Hill","Bridge","Cove","Dale","East","Forge","Lake","Moor","North","Oak","Pines","Quay",
            "Ridge","South","Town","Union","West","Yard","Abbey","Bluff","Cliff","Dock"};
        static readonly string[] Clubs={"Rovers","United","City","Athletic","Sporting","Wanderers","Stars","Olympic"};
        readonly int[] offsets;
        // Generated districts have permanent neighbours, independent of table order or promotion.
        public static bool Derby(string a,string b)
        {
            if(string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b) || a==b) return false;
            bool Pair(string left,string right) => a==left && b==right || a==right && b==left;
            if(Pair("Glasswater Assembly","Kilnbridge Works") || Pair("Glasswater","Kilnbridge") ||
                Pair("Glasswater","Kilnbridge Works") || Pair("Glasswater Assembly","Kilnbridge") ||
                Pair("Orchard Row","Vesper Foundry")) return true;
            int District(string team,out string city)
            {
                city="";
                int end=team.LastIndexOf(' ');
                if(end<=0) return -1;
                int start=team.LastIndexOf(' ',end-1);
                if(start<1) return -1;
                city=team.Substring(0,start);
                return Array.IndexOf(Districts,team.Substring(start+1,end-start-1));
            }
            int first=District(a,out string host),second=District(b,out string visitor);
            return first>=0 && second>=0 && host==visitor && (first^1)==second;
        }
        public readonly int[] completed;
        public int Offset(int tier) => offsets[tier];
        public int Count(int tier) => offsets[tier+1]-offsets[tier];

        public LeaguePyramid(Nation nation,int year,int rounds,AcademyWeek career=null,bool finishSeason=false)
        {
            bool domestic=career!=null && career.Signed && career.ClubCountry==nation.code;
            int tiers=nation.leagues.Length;
            offsets=new int[tiers+1];
            completed=new int[tiers];
            for(int i=0;i<=tiers;i++) offsets[i]=domestic ? career.Offset(i) : nation.Offset(i);
            table=new Team[offsets[tiers]];
            var saved=career?.continuity.Find(nation.code);
            if(saved!=null && (saved.nextYear>year || saved.clubs.Length!=table.Length)) saved=null;
            for(int tier=0;tier<tiers;tier++)
            for(int i=0;i<Count(tier);i++)
            {
                int id=Offset(tier)+i;
                table[id]=new Team {name=domestic ? career.roster[id] : saved!=null ? saved.clubs[id] :
                    nation.district+" "+Districts[i]+" "+Clubs[(tier+i)%Clubs.Length]};
            }
            if(career?.worldVersion==1)
                squads=domestic ? career.SquadsFor(year) :
                    new WorldSquads(nation.code,Array.ConvertAll(table,t=>t.name),year,career.firstSummer,career.worldPlayers,saved);
            int source=career?.SeasonGames ?? nation.Games(0);
            for(int season=domestic ? year : saved?.nextYear ?? 2026;season<=year;season++)
            {
                foreach(var t in table) t.points=t.goals=t.against=t.wins=0;
                for(int tier=0;tier<tiers;tier++)
                {
                    int offset=Offset(tier),count=Count(tier),games=2*(count-1);
                    completed[tier]=season<year || rounds>=source ? games : rounds*games/source;
                    bool active=domestic && tier==career.division;
                    if(active && !finishSeason)
                    {
                        foreach(int id in career.Standings())
                            table[offset++]=new Team {name=career.Team(id),points=career.points[id],
                                goals=career.scored[id],against=career.conceded[id],wins=career.clubWins?[id]??0};
                        continue;
                    }
                    uint state=unchecked(WorldDraw.Hash(nation.code)+(uint)(season*31+tier));
                    int from=0;
                    if(active)
                    {
                        from=AcademyWeek.CalendarDay(year==career.Year ? career.Round : 0,count);
                        for(int i=0;i<count;i++)
                        {
                            var team=table[offset+i];
                            team.points=career.points[i]; team.goals=career.scored[i];
                            team.against=career.conceded[i]; team.wins=career.clubWins[i];
                        }
                    }
                    int dates=AcademyWeek.CalendarDay(completed[tier],count);
                    for(int r=0;r<dates;r++)
                    for(int i=0;i<(count+1)/2;i++)
                    {
                        int home=AcademyWeek.Club(r,i,false,count),away=AcademyWeek.Club(r,i,true,count);
                        if(home>=count || away>=count) continue;
                        var a=table[offset+home];
                        var b=table[offset+away];
                        // Remote history uses its established year-by-year results. Only the active
                        // pyramid has persisted tables that carry a squad adjustment into next year.
                        int edge=domestic ? squads?.Edge(a.name,b.name)??0 : 0;
                        int bonus=career?.Support.goalThresholdBonus??0;
                        int x=Goals(ref state,edge+bonus),y=Goals(ref state,-edge);
                        if(r<from) continue;
                        a.goals+=x; a.against+=y; b.goals+=y; b.against+=x;
                        if(x>y) a.wins++; else if(y>x) b.wins++;
                        a.points+=x>y ? 3 : x==y ? 1 : 0;
                        b.points+=y>x ? 3 : x==y ? 1 : 0;
                    }
                    // A saved intake already has its fixture order. Sorting an empty
                    // table by name would silently change the next season's draw.
                    if(saved!=null && dates==0) continue;
                    Array.Sort(table,offset,count,Comparer<Team>.Create((a,b)=>{
                        int d=b.points-a.points;
                        if(d==0) d=b.goals-b.against-a.goals+a.against;
                        if(d==0) d=b.goals-a.goals;
                        return d!=0 ? d : string.CompareOrdinal(a.name,b.name);
                    }));
                }
                if(season<year)
                    for(int tier=1;tier<tiers;tier++)
                    {
                        int i=Offset(tier);
                        (table[i-1],table[i])=(table[i],table[i-1]);
                    }
            }
        }
        internal static int Goals(ref uint state,int edge=0)
        {
            int n=0;
            for(int k=0;k<6;k++) if(WorldDraw.Roll(ref state,256)<60+edge) n++;
            return n;
        }
    }

    static class WorldDraw
    {
        public static uint Hash(string code)
        {
            uint seed=17;
            foreach(char c in code) seed=unchecked(seed*31+c);
            return seed;
        }
        public static int Roll(ref uint state,int count)
        {
            state=unchecked(state*1664525u+1013904223u);
            return (int)((state>>8)%count);
        }
    }

    [Serializable]
    public sealed class NationalCareer
    {
        public string country,regionalTitle,champion="",lastScore="";
        public string[] region,world,draw;
        public int nextSlot,caps,goals,trophies,year,strength,championYear;
        public bool selected;
        public string verdict="";
        public static int Required(int tier,bool global) => 52+6*(tier-1)+(global ? 5 : 0);
        public int Cutoff => Required(strength,Global);
        public List<string> history=new();
        public bool Global => year%4==0;
        public string Title => Global ? "World Pinnacle Cup" : regionalTitle;
        public string Stage => draw.Length==2 ? "Final" : draw.Length==4 ? "Semi-final" :
            draw.Length==8 ? "Quarter-final" : "Round of "+draw.Length;
        public string Rival => draw[Array.IndexOf(draw,country)^1];

        internal NationalCareer PreviewCopy()
        {
            var copy=(NationalCareer)MemberwiseClone();
            copy.history=new List<string>(history);
            return copy;
        }

        public void Schedule(int startYear,int now)
        {
            year=startYear+now/294;
            if(year%2!=0) year++;
            selected=false;
            draw=(string[])(Global ? world : region).Clone();
            uint seed=WorldDraw.Hash(Title)+(uint)year;
            for(int i=draw.Length-1;i>0;i--)
            {
                int j=WorldDraw.Roll(ref seed,i+1);
                (draw[i],draw[j])=(draw[j],draw[i]);
            }
            // Wednesday afternoon every other week, ending in week 13.
            int rounds=0;
            for(int n=draw.Length;n>1;n/=2) rounds++;
            nextSlot=(year-startYear)*294+(13-2*(rounds-1)-1)*21+7;
            if(nextSlot<=now) Schedule(startYear,(year-startYear+1)*294);
        }

        public void Resolve(FullMatch game,int startYear,bool appeared=true)
        {
            bool won=game.goals[0]>game.goals[1] ||
                game.goals[0]==game.goals[1] && game.penGoals[0]>game.penGoals[1];
            string pens=game.penalties ? $"   pens {game.penGoals[0]}–{game.penGoals[1]}" : "";
            lastScore=$"{country}  {game.goals[0]}–{game.goals[1]}  {Rival}{pens}";
            history.Add($"{year} · {Title} · {Stage} · {lastScore}");
            if(appeared) { caps++; goals+=game.scored; }
            bool first=true;
            do
            {
                uint seed=WorldDraw.Hash(Title)+(uint)(year*100+draw.Length);
                var winners=new string[draw.Length/2];
                for(int i=0;i<draw.Length;i+=2)
                {
                    int pick=WorldDraw.Roll(ref seed,2);
                    if(first && (draw[i]==country || draw[i+1]==country))
                        pick=(draw[i]==country)==won ? 0 : 1;
                    winners[i/2]=draw[i+pick];
                }
                draw=winners;
                first=false;
            } while(!won && draw.Length>1);
            if(draw.Length>1) { nextSlot+=42; return; }
            champion=draw[0]; championYear=year;
            if(champion==country) trophies++;
            history.Add($"{year} · {Title} · Champions   {champion}");
            Schedule(startYear,(year-startYear+1)*294);
        }
    }

    public sealed partial class AcademyWeek
    {
        // Zero seed denotes a pre-offers Glasswater career.
        public int offerSeed,division;
        public string offerCountry;
        public string[] roster,offers;
        public bool Signed => roster!=null && roster.Length>=8;
        public bool Choosing => offerSeed!=0 && !Signed;
        public string Team(int id) => roster[Offset(division)+id];

        public bool Shortlist(Nation nation)
        {
            if(!Choosing || Registered || slot!=0) return false;
            var clubs=new LeaguePyramid(nation,startYear,0,this).table;
            uint state=WorldDraw.Hash(nation.code)^unchecked((uint)offerSeed);
            offers=new string[3];
            // Partial Fisher-Yates on the bottom division. No match RNG is consumed.
            for(int i=0;i<offers.Length;i++)
            {
                int last=clubs.Length-1-i;
                int pick=last-WorldDraw.Roll(ref state,nation.Count(nation.leagues.Length-1)-i);
                offers[i]=clubs[pick].name;
                clubs[pick]=clubs[last];
            }
            offerCountry=nation.code;
            return true;
        }

        public bool Sign(Nation[] nations,string code,string club)
        {
            if(!Choosing || slot!=0 || offerCountry!=code || offers==null || !Array.Exists(offers,x=>x==club)) return false;
            var nation=Array.Find(nations,n=>n.code==code);
            if(nation==null) return false;
            var teams=Array.ConvertAll(new LeaguePyramid(nation,startYear,0,this).table,t=>t.name);
            int index=Array.IndexOf(teams,club);
            if(index<nation.Offset(nation.leagues.Length-1) || !Register(nations,code)) return false;
            roster=teams;
            sizes=(int[])nation.sizes?.Clone();
            MoveToFirst(index);
            ResetTable();
            journey.firstClub=club;
            journey.Add(Year,"Your first shirt. "+club+" took a chance on you.");
            last="Signed   /   "+club;
            return true;
        }

        void MoveToFirst(int index)
        {
            division=0;
            while(index>=Offset(division+1)) division++;
            int first=Offset(division);
            (roster[first],roster[index])=(roster[index],roster[first]);
        }

        void RollDivisions(int year,bool finishSeason=false)
        {
            string signed=Team(0);
            int old=division;
            var country=new Nation {code=ClubCountry,district="",sizes=sizes,leagues=new string[Variable ? sizes.Length : roster.Length/8]};
            var final=new LeaguePyramid(country,year,SeasonGames,this,finishSeason);
            roster=Array.ConvertAll(final.table,t=>t.name);
            for(int i=Count(0),tier=1;i<roster.Length;i+=Count(tier++))
                (roster[i-1],roster[i])=(roster[i],roster[i-1]);
            RecordLeague(final,year);
            MoveToFirst(Array.IndexOf(roster,signed));
            if(finishSeason) return;
            if(CoachKey(signed,year)!=CoachKey(signed,year+1))
            {
                newManagerYear=year+1;
                if(room.officePlan)
                {
                    room.officePlan=false;
                    room.plan=SquadPlan.None;
                    room.trained=false;
                    room.report="The new manager has released you from the previous tactical agreement.";
                }
                journey.Add(year+1,LeagueHistory.CoachSince(signed,year+1)!=year+1 ?
                    signed+" sacked the manager after finishing bottom." :
                    "The manager left "+signed+". A new name is on the office door.");
                continuity.Remember(CoachKey(signed,year),trust);
                trust=0;
            }
            if(PartnerAt(signed,year)!=PartnerAt(signed,year+1))
            {
                continuity.Remember(PartnerAt(signed,year),chemistry);
                continuity.Remember(PairKey(signed,year),pairPractice);
                chemistry=pairPractice=0;
            }
            if(old!=division) lastSeason+=division<old ? "   ·   Promoted" : "   ·   Relegated";
        }

        public NationalCareer national;
        // Outfield attributes only. Family attention and bank balance never affect selection.
        public int Overall
        {
            get
            {
                int total=0;
                for(int i=0;i<20;i++) total+=ratings[i];
                return (total+10)/20;
            }
        }
        public int Reputation => Math.Clamp(Math.Min(40,(played-unusedGames)*2)+wins+goals*3+trust+media.reputation+lifestyle.sponsor.rep,0,100);
        public int Selection => (Overall*70+Reputation*30+50)/100;
        // International slots use the original 14-week encoding in saved tournaments.
        int InternationalSlot => Variable ? pastGames*21+national.nextSlot%294+
            (national.year-startYear-seasonsDone)*SeasonGames*21 : national.nextSlot;
        void ReviewSelection()
        {
            if(!Registered || national.selected || slot<InternationalSlot-7) return;
            var n=national;
            n.selected=Selection>=n.Cutoff;
            n.verdict=$"{n.year} · {(n.selected ? "Called up" : "Not selected")} · {Selection}/{n.Cutoff}";
            n.history.Add(n.verdict);
            if(!n.selected) n.Schedule(startYear,(n.year-startYear+1)*294);
        }
        public bool Registered => !string.IsNullOrEmpty(national?.country);
        public bool InternationalAt(int when) => Registered && national.selected && when==InternationalSlot;
        public bool International => InternationalAt(slot);

        // Only confirmed fixtures. An unconfirmed call-up must not displace a club match.
        public int NextKickoffSlot
        {
            get
            {
                int league=slot+WindowSlots;
                for(int at=slot;at<league;at++)
                    if(InternationalAt(at) || CupAt(at)!=null) return at;
                return league;
            }
        }
        public bool Register(Nation[] nations,string code)
        {
            if(Registered || Matchday) return false;
            var home=Array.Find(nations,n=>n.code==code);
            if(home==null) return false;
            national=new NationalCareer {country=code,regionalTitle=home.cup,strength=home.strength,
                region=Array.ConvertAll(Array.FindAll(nations,n=>n.region==home.region),n=>n.code),
                world=Array.ConvertAll(nations,n=>n.code)};
            national.Schedule(startYear,slot);
            ReviewSelection();
            return true;
        }
    }
}
