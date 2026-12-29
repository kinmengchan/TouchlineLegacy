using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class CupDraw
    {
        public string title,club,history;
        public bool continental,second;
        public int cursor;
        public int[] dates,first;
        public string[] field;

        public int Remaining => field?.Length??0;
        public int Next => Remaining>1 ? dates[cursor] : -1;
        public bool Decider => !continental || second || Remaining==2;
        public int Byes
        {
            get { int size=1; while(size<Remaining) size*=2; return size-Remaining; }
        }
        int Position => Array.IndexOf(field,club);
        public bool Playing => Remaining>1 && Position>=Byes;
        public bool Away => ((Position-Byes)%2!=0)^second;
        public string Rival => field[Byes+((Position-Byes)^1)];
        public int Lead => second && Playing ? first[Position]-first[Position^1] : 0;
        public string Stage => Remaining==1 ? "Winners" : (Remaining==2 ? "Final" : Remaining==4 ?
            "Semi-final" : Remaining==8 ? "Quarter-final" : Byes>0 ? "Preliminary round" : "Round of "+Remaining)+
            (continental && Remaining>2 ? second ? " · Leg 2" : " · Leg 1" : "");

        public static CupDraw Create(string name,string team,string[] entrants,int year,bool twoLegs)
        {
            var draw=new CupDraw {title=name,club=team,field=(string[])entrants.Clone(),continental=twoLegs};
            uint seed=WorldDraw.Hash(name+year);
            for(int i=draw.Remaining-1;i>0;i--)
            {
                int pick=WorldDraw.Roll(ref seed,i+1);
                (draw.field[i],draw.field[pick])=(draw.field[pick],draw.field[i]);
            }
            int games=0;
            for(int n=1;n<draw.Remaining;n*=2) games+=twoLegs && n>1 ? 2 : 1;
            draw.dates=new int[games];
            return draw;
        }

        internal CupDraw Copy() => (CupDraw)MemberwiseClone();
        internal bool Valid(int slot)
        {
            if(Remaining<1 || Remaining>128 || string.IsNullOrEmpty(title) || dates==null || cursor<0 ||
                cursor>dates.Length || second && (!continental || Remaining<=2 || first?.Length!=Remaining) ||
                continental && (Remaining&(Remaining-1))!=0) return false;
            int left=0;
            for(int n=1;n<Remaining;n*=2) left+=continental && n>1 ? 2 : 1;
            if(dates.Length-cursor!=left-(second ? 1 : 0)) return false;
            for(int i=cursor;i<dates.Length;i++)
                if(dates[i]<slot || i>0 && dates[i]<=dates[i-1]) return false;
            var seen=new HashSet<string>();
            foreach(var name in field) if(string.IsNullOrEmpty(name) || !seen.Add(name)) return false;
            return true;
        }

        // A bye advances without recording an appearance. Remote ties use a separate stream.
        internal void Resolve(FullMatch game,int homeBonus=0)
        {
            int byes=Byes,position=Position;
            var winners=new string[(Remaining+byes)/2];
            Array.Copy(field,winners,byes);
            var scores=new int[Remaining];
            uint seed=WorldDraw.Hash(title+"/"+Next);
            for(int i=byes;i<Remaining;i+=2)
            {
                bool ours=position==i || position==i+1;
                scores[i]=ours ? game.goals[position-i] : LeaguePyramid.Goals(ref seed,second ? 0 : homeBonus);
                scores[i+1]=ours ? game.goals[1-(position-i)] : LeaguePyramid.Goals(ref seed,second ? homeBonus : 0);
                int margin=scores[i]-scores[i+1]+(second ? first[i]-first[i+1] : 0);
                string line=field[i]+" "+scores[i]+"–"+scores[i+1]+" "+field[i+1];
                if(second) line+=$"   ·   agg {first[i]+scores[i]}–{first[i+1]+scores[i+1]}";
                if(Decider && margin==0)
                {
                    margin=ours ? game.penGoals[position-i]-game.penGoals[1-(position-i)] :
                        WorldDraw.Roll(ref seed,2)==0 ? -1 : 1;
                    line+=ours ? $"   ·   pens {game.penGoals[position-i]}–{game.penGoals[1-(position-i)]}" : "   ·   on pens";
                }
                winners[byes+(i-byes)/2]=field[margin>0 ? i : i+1];
                if(ours || Remaining==2) history=Stage+"   /   "+line+"\n"+history;
            }
            cursor++;
            if(!Decider) { first=scores; second=true; }
            else { field=winners; first=null; second=false; }
        }
    }

    public sealed partial class AcademyWeek
    {
        public int cupVersion,cupYear,cupAppearances,cupGoals;
        public CupDraw domesticCup,continentalCup;
        public List<string> clubTrophies=new();
        public bool cupCelebration;
        public string cupResult;
        public CupDraw CupAt(int when)
        {
            if(cupVersion!=1 || cupYear!=Year || !Signed) return null;
            if(domesticCup?.Next==when && domesticCup.Playing) return domesticCup;
            if(continentalCup?.Next==when && continentalCup.Playing) return continentalCup;
            return null;
        }
        public CupDraw CupToday => CupAt(slot);
        public bool CupBench => CupToday!=null && MustWatch;

        bool UpgradeCups()
        {
            clubTrophies??=new();
            if(cupVersion==0) return true;
            return cupVersion==1 && Signed && cupYear<=Year && cupAppearances>=0 && cupGoals>=0 &&
                (!cupCelebration || clubTrophies.Count>0) && (cupYear<Year ||
                domesticCup!=null && domesticCup.Valid(slot) &&
                (continentalCup==null || continentalCup.Remaining==0 || continentalCup.Valid(slot)));
        }

        public void PrepareCups(Nation[] nations)
        {
            if(!Signed || PassingShirt || Round!=0 || !Variable || nations==null ||
                cupYear==Year && domesticCup?.club==Team(0)) return;
            var home=Array.Find(nations,n=>n.code==ClubCountry);
            if(home==null) return;
            cupVersion=1;
            cupYear=Year;
            domesticCup=CupDraw.Create(home.district+" Cup",Team(0),roster,Year,false);
            continentalCup=null;
            var clubs=new List<string>();
            if(Year>2026)
                foreach(var country in nations)
                {
                    if(country.region!=home.region) continue;
                    var saved=continuity.Find(country.code);
                    string winner=saved?.nextYear==Year ? saved.qualifier : null;
                    if(string.IsNullOrEmpty(winner))
                    {
                        if(saved?.nextYear==Year || country.code==ClubCountry && ClubCountry==national.country)
                        {
                            clubs.Clear();
                            break;
                        }
                        var previous=country.code==ClubCountry ? null : this;
                        winner=new LeaguePyramid(country,Year-1,int.MaxValue,previous).table[0].name;
                    }
                    clubs.Add(winner);
                }
            if(clubs.Count>=2 && (clubs.Count&(clubs.Count-1))==0)
                continentalCup=CupDraw.Create(home.region+" Crown",Team(0),clubs.ToArray(),Year,true);

            int local=domesticCup.dates.Length,abroad=continentalCup?.dates.Length??0;
            int total=local+abroad;
            for(int i=0,d=0,c=0;i<total;i++)
            {
                // Leave the opening window free. National rounds use odd Wednesdays through week 13.
                int week=(i+1)*(SeasonGames-1)/total;
                int day=Year%2==0 && week<13 && week%2==0 ? 0 : 2;
                int date=(pastGames+week)*21+day*3+1;
                if(c==abroad || d<local && (d+1)*abroad<=(c+1)*local) domesticCup.dates[d++]=date;
                else continentalCup.dates[c++]=date;
            }
        }

        void RemoteCups()
        {
            if(cupVersion!=1 || cupYear!=Year) return;
            if(domesticCup?.Next==slot && !domesticCup.Playing) domesticCup.Resolve(null,Support.goalThresholdBonus);
            if(continentalCup?.Next==slot && !continentalCup.Playing) continentalCup.Resolve(null,Support.goalThresholdBonus);
        }

        void SetCupTeams(FullMatch game,CupDraw draw)
        {
            game.clubCup=true;
            game.knockout=draw.Decider;
            game.returnLeg=draw.second;
            game.aggregateLead=draw.Lead;
            for(int i=0;i<22;i++) game.squad[i].team=i<11 ? Team(0) : draw.Rival;
        }

        bool SimulateCupBench()
        {
            var draw=CupToday;
            var game=FullMatch.Start(FixtureSeed,awayFixture:draw.Away);
            SetCupTeams(game,draw);
            SimulateBenchScore(game,draw.Lead,Support.goalThresholdBonus);
            return FinishCup(game,true);
        }

        static void SimulateBenchScore(FullMatch game,int lead,int homeBonus=0)
        {
            uint rng=unchecked((uint)game.seed);
            game.goals[0]=LeaguePyramid.Goals(ref rng,game.awayFixture ? 0 : homeBonus);
            game.goals[1]=LeaguePyramid.Goals(ref rng,game.awayFixture ? homeBonus : 0);
            if(game.knockout && game.goals[0]+lead==game.goals[1])
            {
                game.penalties=true;
                do
                {
                    for(int side=0;side<2;side++)
                    {
                        game.penKicks[side]++;
                        if(WorldDraw.Roll(ref rng,4)!=0) game.penGoals[side]++;
                    }
                } while(game.penKicks[0]<5 || game.penGoals[0]==game.penGoals[1]);
            }
            game.finished=true;
        }

        bool FinishCup(FullMatch game,bool bench)
        {
            var draw=CupToday;
            if(draw==null || game.seed!=FixtureSeed || !game.finished || game.Practice ||
                game.returnLeg!=draw.second || game.knockout!=draw.Decider || game.aggregateLead!=draw.Lead || game.awayFixture!=draw.Away ||
                game.squad[0].team!=Team(0) || game.squad[11].team!=draw.Rival) return false;
            int margin=game.goals[0]-game.goals[1]+draw.Lead;
            if(game.penalties!=(draw.Decider && margin==0) || game.penalties && game.penGoals[0]==game.penGoals[1]) return false;
            media.Record(this,game,bench);
            if(!bench) { AfterClubAppearance(game); ResolveWingChance(game); }
            RecordClub(game,bench);
            if(!bench)
            {
                trained=true;
                cupAppearances++;
                cupGoals+=game.scored;
                if(game.careerLoadout) skillBook.Credit(slot,game.successfulMoves&game.equippedMoves);
                AwardExperience(game);
                ApplyMatchLoad(game);
            }
            else { lastXp=0; lastLevelUp=false; }
            bool final=draw.Remaining==2;
            draw.Resolve(game,Support.goalThresholdBonus);
            cupResult=draw.title+"   /   "+media.Latest.score;
            if(final && draw.field[0]==Team(0))
            {
                clubTrophies.Add(Year+"   /   "+draw.title+"   /   "+Team(0));
                cupCelebration=true;
                media.Publish(FeedTopic.Honours,slot,Year,Team(0)+" lift the "+draw.title,media.Latest.score,
                    "Keep the lights on. We’re bringing the cup home!","adi","I saved you a spot at the front of the bus.");
            }
            else if(Array.IndexOf(draw.field,Team(0))<0) cupResult+="   ·   Eliminated";
            else if(!draw.second) cupResult+="   ·   Through";
            cupNight=slot/3+1;
            Advance(cupResult);
            return true;
        }
    }
}
