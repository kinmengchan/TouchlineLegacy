using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable] public sealed class AcademyCatalogue
    {
        [Serializable] public sealed class Club { public string id,name,pattern; public int press,width,direct,youth; }
        [Serializable] public sealed class Effect { public int trust,chemistry,attention,bond; public string mastery; }
        [Serializable] public sealed class Story
        {
            public string id,title,location,time,beat,arc;
            public string[] requiresAny,excludes,callbackFrom;
            public Effect effect;
        }
        public Story[] events;
        public Club[] clubs;
        public Nation[] nations;
        public CareerMoment[] turningPoints,careerArcs;
        [NonSerialized] CareerMoment[] combined;
        public CareerMoment[] Moments
        {
            get
            {
                if(careerArcs==null || careerArcs.Length==0) return turningPoints;
                if(combined!=null) return combined;
                var pool=new List<CareerMoment>(turningPoints);
                pool.AddRange(careerArcs);
                return combined=pool.ToArray();
            }
        }
        public LifeEvent[] lifeEvents,fameEvents,fameReturns;
        [NonSerialized] LifeEvent[] outings;
        public LifeEvent[] Outings
        {
            get
            {
                if(fameEvents==null || fameEvents.Length==0) return lifeEvents;
                if(outings!=null) return outings;
                var pool=new List<LifeEvent>(lifeEvents);
                pool.AddRange(fameEvents);
                if(fameReturns!=null) pool.AddRange(fameReturns);
                return outings=pool.ToArray();
            }
        }
        public MediaRules media;
        public TerraceRules terrace;
        public PersonalityRules personality;
        public WorldRules worldPlayers;
        public MarketRules market;
        public RotationRules rotation;
        public LifestyleRules lifestyle;
        public SquadRules squadLife;
        public FamilyRules familyLife;
    }

    public sealed partial class AcademyWeek
    {
        public int startYear=2026, generation=1, childYear;
        public int Year => startYear+(Variable ? seasonsDone : slot/(14*21));
        public int Age => 16+Year-startYear;
        public int NextYear => Math.Max(Year+1,(childYear==0 ? Year : childYear)+16);
        public bool adopted;
        public CitySession city=new();
        public List<string> archive=new(), memories=new();
        public int trust,attention;

        public bool Meet(int expected,CityPerson person,int revision,Connection choice)
        {
            if(!string.IsNullOrEmpty(person.trigger) || slot!=expected || Period!=2 || !city.Commit(person,Age,revision,choice)) return false;
            Advance(person.name+"   /   "+person.place);
            return true;
        }
        public bool PlanFamily(int expected,bool adoption)
        {
            if(slot!=expected || Period!=2 || Age<18 || childYear!=0) return false;
            childYear=Year; adopted=adoption;
            media.Publish(FeedTopic.Family,slot,Year,"A new arrival","Your first child is home.",null,
                "adi","Congratulations! I can cover the kit run this week. Go get some sleep.");
            Advance(adoption ? "Welcomed an adopted child" : "Welcomed a child");
            return true;
        }
        public bool WelcomeSibling(int expected,int revision,bool adoption)
        {
            if(expected!=slot || revision!=lifeRevision || !CanManageLife || Period!=2 || Age<18 ||
                childYear==0 || Year<=childYear || homeLife.otherYear!=0) return false;
            homeLife.otherYear=Year;
            media.Publish(FeedTopic.Family,slot,Year,"Two little shirts","Your family welcomed a second child.",null,
                "owen","I found a second tiny shirt. This one’s for the new arrival.");
            homeLife.otherAdopted=adoption;
            lifeRevision++;
            Advance(adoption ? "Welcomed a second child through adoption" : "Welcomed a second child");
            return true;
        }

        public AcademyWeek Successor(int expected,int[] baseRatings)
        {
            if(slot!=expected || Age<18 || Matchday || Day!=6) return null;
            if(testimonialLiveV1 || PassingShirt && continuity.checkpoint!=NextYear) return null;
            if(!PassingShirt && Signed)
            {
                // The direct simulation API also supports branching from the same save.
                var copy=(AcademyWeek)MemberwiseClone();
                copy.continuity=new SeasonContinuity();
                copy.continuity.accounts=new(continuity.accounts);
                foreach(var h in continuity.leagues)
                    copy.continuity.leagues.Add(h.Copy());
                if(!copy.BeginHandover(expected)) return null;
                while(copy.AdvanceHandover(copy.continuity.checkpoint)) {}
                return copy.Successor(expected,baseRatings);
            }
            var next=new AcademyWeek { generation=generation+1,startYear=NextYear,offerSeed=NextYear^generation<<16,
                marketRules=marketRules,marketVersion=marketVersion,
                worldVersion=worldVersion,worldPlayers=worldPlayers,firstSummer=firstSummer,originalSquad=originalSquad,
                reducedSetbacks=reducedSetbacks,
                archive=new List<string>(archive),memories=new List<string>(memories),
                ratings=(int[])baseRatings.Clone() };
            next.continuity.accounts=new(continuity.accounts);
            next.continuity.leagues=continuity.leagues.ConvertAll(h=>h.Copy());
            next.continuity.digest=new List<string>(continuity.digest);
            PassArchive(next);
            next.homeLife.siblingYear=homeLife.otherYear;
            next.homeLife.siblingAdopted=homeLife.otherAdopted;
            string familyRecord="";
            if(childYear>0)
            {
                familyRecord=$"\nFamily   /   Born {childYear}   ·   {homeLife.visits} evenings together"+
                    (homeLife.otherYear>0 ? $"   ·   Sibling born {homeLife.otherYear}" : "");
                if(homeLife.terms.mentorVisits>0 && homeLife.visits>=homeLife.terms.mentorVisits)
                {
                    next.homeLife.mentor=true;
                    next.homeLife.terms=homeLife.terms;
                }
            }
            if(!string.IsNullOrEmpty(legendClubV1)) familyRecord+="\nClub legend   /   "+legendClubV1;
            if(!string.IsNullOrEmpty(testimonialResultV1)) familyRecord+="\nTestimonial   /   "+testimonialResultV1;
            next.hideTalkHints=hideTalkHints;
            next.hideStoryHints=hideStoryHints;
            var echo=callbacks.FindLast(t=>t.Resolved);
            if(echo!=null) next.parentStory="From the family archive   /   "+echo.title+"\n"+echo.score+"\n"+
                (echo.trained ? echo.Letter : echo.request);
            var remembered=talks.FindLast(t=>t.Resolved);
            if(remembered!=null)
                next.familyNote=$"{remembered.score}   /   {remembered.title}\n"+(remembered.choice==1 ? remembered.plan : remembered.alternative);
            foreach(var entry in journal) if(!next.memories.Contains(entry)) next.memories.Add(entry);
            next.archive.Add($"{startYear}–{Year}   /   Gen {generation}   /   {played-unusedGames} games   /   {goals} goals   /   {journal.Count} stories"+familyRecord);
            if(honours!=null)
                foreach(var h in honours)
                    if(h.rank==1 || h.risingStar || h.leagueTitle || h.cup)
                        next.archive.Add($"{h.year}   ·   {h.club}"+(h.rank==1 ? "   ·   Golden Meridian" : "")+
                            (h.risingStar ? "   ·   Rising Star" : "")+(h.leagueTitle ? "   ·   League winner" : "")+
                            (h.cup ? "   ·   International cup" : ""));
            uint state=(uint)next.Seed;
            for(int i=0;i<next.ratings.Length;i++)
            {
                state=unchecked(state*1664525u+1013904223u);
                next.ratings[i]=Math.Clamp(next.ratings[i]+(int)(state>>24)%11-5,1,79);
            }
            next.archive.AddRange(clubTrophies);
            if(Registered) next.archive.Add($"{national.country}   ·   {national.caps} caps   ·   {national.goals} goals   ·   {national.trophies} cups");
            return next;
        }
        public bool FastForward(int expected)
        {
            if(Choosing || slot!=expected || Matchday) return false;
            while(!Matchday)
            {
                int id=Resting ? 0 : Period==0 && Day!=6 && Available(Duty) ? Duty : 1;
                if(!Book(slot,id)) return false;
            }
            return true;
        }
        public List<string> journal=new();
        public List<string> techniques=new();
        static readonly string[] Days={"Mon","Tue","Wed","Thu","Fri","Sat","Sun"};
        public bool Eligible(AcademyCatalogue.Story story)
        {
            if(Resting || ReturnDue || Matchday || Assessing || Choosing || PassingShirt || !StoryReady(story)) return false;
            if(CatchingUp && (Day==6 || Period!=0)) return true;
            if(story.time=="Any") return Period!=0 || Day==6;
            // Saturday PM invitations move to the free evening after the fixture.
            return story.time==Days[Day]+(Period==0 ? " AM" : " PM") && (Period!=2 || Day==5);
        }
        public bool Visit(int expected,AcademyCatalogue.Story story)
        {
            if(slot!=expected || !Eligible(story)) return false;
            MissInvitations(story.id);
            MeetMentor(story.id);
            journal.Add(story.id);
            var callback=StoryCallback.From(story,played);
            if(callback!=null) callbacks.Add(callback);
            trust+=story.effect.trust; attention+=story.effect.attention;
            chemistry+=story.effect.chemistry; family+=story.effect.bond;
            if(!string.IsNullOrEmpty(story.effect.mastery)) techniques.Add(story.effect.mastery);
            Advance(story.title,true);
            return true;
        }

        public int[] clubWins=new int[8],points=new int[8], scored=new int[8], conceded=new int[8];
        public int[] sizes;
        public int pastGames,seasonsDone;
        bool Variable => sizes!=null && sizes.Length>0;
        public int Count(int tier) => Variable ? sizes[tier] : 8;
        public int Offset(int tier) => Nation.OffsetOf(sizes,tier);
        public int Teams => Count(division);
        public int SeasonGames => 2*(Teams-1);
        public int Round => Variable ? played-pastGames : played%14;
        public int Season => (Variable ? seasonsDone : played/14)+1;
        public int OpponentAt(int game) => game%(Teams-1)+1;
        public bool AwayAt(int game) => Variable ? Club(CalendarDay(game,Teams),0,false,Teams)!=0 : game>=7;
        public int Opponent => OpponentAt(Round);
        public bool Away => AwayAt(Round);
        public string lastSeason="";

        // With an odd field the fixed club rests on the final date of each leg.
        public static int CalendarDay(int games,int teams) => games+(teams%2)*(games/(teams-1));
        // Three-argument callers supply the leg reversal themselves.
        public static int Club(int day,int pair,bool right) =>
            pair==0 ? (right ? day%7+1 : 0) : (day+(right ? 7-pair : pair))%7+1;
        public static int Club(int day,int pair,bool away,int teams)
        {
            int ring=teams-1+teams%2, index=day%ring;
            bool right=away ^ (day>=ring) ^ ((pair==0 ? index : pair)%2!=0);
            if(pair==0) return right ? index+1 : 0;
            return 1+(index+(right ? ring-pair : pair))%ring;
        }
        void ResetTable()
        {
            clubWins=new int[Teams]; points=new int[Teams]; scored=new int[Teams]; conceded=new int[Teams];
        }
        public int[] Standings()
        {
            var order=new int[Teams];
            for(int i=0;i<order.Length;i++) order[i]=i;
            Array.Sort(order,(a,b)=>{
                int diff=points[b]-points[a];
                if(diff==0) diff=scored[b]-conceded[b]-scored[a]+conceded[a];
                if(diff==0) diff=scored[b]-scored[a];
                return diff==0 ? a-b : diff;
            });
            return order;
        }
        void Record(int a,int b,int x,int y)
        {
            if(x>y) clubWins[a]++; else if(y>x) clubWins[b]++;
            scored[a]+=x; conceded[b]+=x; scored[b]+=y; conceded[a]+=y;
            points[a]+=x>y ? 3 : x==y ? 1 : 0;
            points[b]+=y>x ? 3 : x==y ? 1 : 0;
        }
        void LeagueRound(FullMatch g,Nation[] nations)
        {
            if(clubWins==null || clubWins.Length!=Teams) clubWins=new int[Teams];
            Record(0,Opponent,g.goals[0],g.goals[1]);
            // Remote fixtures have their own stream. Never consume a playable match draw.
            uint state=(uint)Seed;
            var squads=ActiveSquads;
            int Goals(int edge)
            {
                int goals=0;
                for(int i=0;i<6;i++)
                {
                    state=unchecked(1664525u*state+1013904223u);
                    if((state>>24)<60+edge) goals++;
                }
                return goals;
            }
            for(int day=CalendarDay(Round,Teams);day<CalendarDay(Round+1,Teams);day++)
            for(int pair=1;pair<(Teams+1)/2;pair++)
            {
                int a=Club(day,pair,false,Teams),b=Club(day,pair,true,Teams);
                if(a>=Teams || b>=Teams) continue;
                int edge=squads?.Edge(Team(a),Team(b))??0;
                Record(a,b,Goals(edge+Support.goalThresholdBonus),Goals(-edge));
            }
            if(Round+1!=SeasonGames) return;
            var table=Standings();
            bool tied=points[table[0]]==points[table[1]] && scored[table[0]]==scored[table[1]] &&
                conceded[table[0]]==conceded[table[1]];
            lastSeason=$"Season {Season}   /   #{Array.IndexOf(table,0)+1}   /   {points[0]} pts"+(tied ? "   ·   Title tied" : "");
            CloseCampaign(!tied && table[0]==0,nations);
            if(Signed)
            {
                AgeAtSeasonEnd();
                RollDivisions(startYear+Season-1);
                ContractEnd();
                SettleAgreement(Season+1,startYear+Season);
            }
            if(Variable) { pastGames=played+1; seasonsDone++; }
            ResetTable();
        }
    }
}
