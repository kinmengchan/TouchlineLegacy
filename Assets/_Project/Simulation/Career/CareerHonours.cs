using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class SeasonRecord
    {
        public int year, tier, games, goals, wins, caps, internationalGoals, ratingTotal, rank;
        public int assistsV1,internationalAssistsV1;
        public bool leagueTitle, cup, risingStar;
        public string club;
        public string[] ballot;
        public int Average => games+caps==0 ? 0 : ratingTotal/(games+caps);
        public int strength,fieldSize;
        public string reason="";
        public int FormPoints => Math.Clamp((Average-50)*4/5,0,40);
        // Express domestic totals on the same 14-game scale as the original tuning.
        int Rate(int total) => games==0 ? 0 : (total*14+games/2)/games;
        public int GoalPoints => Math.Min(18,(Rate(goals)+internationalGoals)*3/2);
        public int TeamPoints => Math.Min(10,Rate(wins))+Math.Min(4,caps)+(leagueTitle ? 5 : 0)+(cup ? year%4==0 ? 12 : 7 : 0);
        public int LevelPoints => tier==1 ? 4+3*strength : tier==2 ? 3 : 0;
        public int Score => FormPoints+GoalPoints+TeamPoints+LevelPoints;
        public string Eligibility => games<10 ? "Play at least 10 club matches." :
            Average<75 ? "Average at least 7.5 across club and country." :
            tier>1 && !(cup && year%4==0 && Average>=85 && caps>=4) ?
                "Reach D1, or win the world cup with four caps and an 8.5 average." : "";

        // Every top-flight club contributes one simulated standout. Its actual season
        // constrains the player's goals, wins and trophies. No draws touch fixture RNG.
        public void Vote(AcademyWeek career,Nation[] nations)
        {
            risingStar=career.Age<21 && games>=10 && Average>=75;
            ballot=Array.Empty<string>();
            if(nations==null || nations.Length!=64) { reason="World field unavailable"; return; }
            var entries=new List<(SeasonRecord record,string name)>();
            string[] first={"Ilan","Toma","Bayo","Renji","Dario","Kian","Emil","Nico","Sami","Teo","Leo","Enzo","Amir","Joao","Kai","Femi"};
            string[] last={"Corvera","Rens","Afoli","Mori","Sola","Velden","Varga","Ferrel","Nadir","Laran","Silva","Seo","Lin","Nuri","Sena","Musa"};
            foreach(var n in nations)
            {
                var pyramid=new LeaguePyramid(n,year,career.SeasonGames,career);
                var table=pyramid.table;
                int fixtures=pyramid.completed[0];
                var region=Array.FindAll(nations,t=>t.region==n.region);
                bool global=year%4==0;
                bool known=career.Registered && career.national.championYear==year &&
                    (global || Array.IndexOf(career.national.region,n.code)>=0);
                uint tournament=WorldDraw.Hash(global ? "World Pinnacle Cup" : n.cup)+(uint)year;
                var field=global ? nations : region;
                string winner=known ? career.national.champion : field[WorldDraw.Roll(ref tournament,field.Length)].code;
                for(int i=0;i<pyramid.Count(0);i++)
                {
                    var team=table[i];
                    uint state=WorldDraw.Hash(n.code+team.name);
                    string name=first[WorldDraw.Roll(ref state,first.Length)]+" "+last[WorldDraw.Roll(ref state,last.Length)];
                    if(pyramid.squads!=null)
                        name=pyramid.squads.Standout(team.name,career.Signed && n.code==career.ClubCountry &&
                            team.name==career.Team(0)).name;
                    state^=(uint)year;
                    bool international=i<3 && year%2==0;
                    bool champion=winner==n.code;
                    int rounds=global ? 6 : region.Length==16 ? 4 : 3;
                    int appearances=!international ? 0 : champion ? rounds : 1+WorldDraw.Roll(ref state,rounds);
                    int available=Math.Max(0,team.goals-(team.name==club ? goals : 0));
                    int rating=68+WorldDraw.Roll(ref state,21)+Math.Min(6,team.wins*7/fixtures);
                    var rival=new SeasonRecord {
                        tier=1,year=year,club=team.name,strength=n.strength,games=fixtures,
                        wins=team.wins,caps=appearances,leagueTitle=i==0,cup=champion && international,
                        goals=available*(15+WorldDraw.Roll(ref state,36))/100,
                        internationalGoals=WorldDraw.Roll(ref state,appearances+1),
                        ratingTotal=rating*(fixtures+appearances)
                    };
                    entries.Add((rival,name+" · "+n.code+" / "+team.name));
                }
            }
            fieldSize=entries.Count;
            reason=Eligibility;
            if(reason=="") entries.Add((this,"You · "+club));
            entries.Sort((a,b)=>{
                int d=b.record.Score-a.record.Score;
                if(d==0) d=b.record.Average-a.record.Average;
                if(d==0) d=b.record.internationalGoals-a.record.internationalGoals;
                return d!=0 ? d : string.CompareOrdinal(a.name,b.name);
            });
            rank=entries.FindIndex(entry=>entry.record==this)+1;
            ballot=new string[5];
            for(int i=0;i<ballot.Length;i++)
            {
                var e=entries[i];
                ballot[i]=$"{i+1}.   {e.name}    /    {e.record.Score} pts";
            }
        }
    }

    public sealed partial class AcademyWeek
    {
        public int dealSeason,weeklyBonus,homeChemistry;
        public string loanParent="",contractNote="";
        public sealed class Deal
        {
            public string title,club;
            public int tier,bonus,minutes,room,reps,drill;
            public bool loan;
            public int fee,clause;
            public Nation destination,origin;
            public string[] destinationRoster;
        }
        public Deal[] Choices()
        {
            if(!Window || OpenTraining) return Array.Empty<Deal>();
            uint state=WorldDraw.Hash(Team(0))+(uint)Season;
            int moveTier=(coachScore>=65 || ScoutBacked) && division>0 ? division-1 : division;
            int loanTier=Math.Min(division+1,(Variable ? sizes.Length : roster.Length/8)-1);
            int index=1+WorldDraw.Roll(ref state,Count(moveTier)-1);
            int extra=Math.Clamp(coachScore/10,0,10);
            var deals=new[] {
                new Deal {title="Renew",club=Team(0),tier=division,bonus=extra+RenewalExtra},
                new Deal {title="Transfer",club=roster[Offset(moveTier)+index],tier=moveTier,bonus=extra+5+ScoutPremium},
                new Deal {title="Loan",club=roster[Offset(loanTier)+1+index%(Count(loanTier)-1)],tier=loanTier,loan=true,
                    bonus=extra}
            };
            foreach(var deal in deals) Forecast(deal,Midseason ? Year+1 : Year);
            ApplyManagerResponse(ref deals);
            if(marketVersion==1)
                for(int i=1;i<deals.Length;i++) deals[i].fee=AskingFee(deals[i].loan);
            if(CounterUsed && agent.kind<deals.Length && deals[agent.kind].club==agent.club)
            {
                var counter=deals[agent.kind];
                counter.bonus=Math.Min(counter.room,Math.Max(counter.bonus,agent.quote));
            }
            return deals;
        }

        public bool AcceptDeal(int expectedSeason,int index)
        {
            var choices=Choices();
            if(Season!=expectedSeason || index<0 || index>=choices.Length) return false;
            var deal=choices[index];
            if(!CanFund(deal)) return false;
            if(!Midseason) return RegisterDeal(index,deal,Season,Year);
            pendingDeal=new Agreement {season=Season+1,kind=index,club=deal.club,tier=deal.tier,bonus=deal.bonus,fee=deal.fee};
            contractNote=$"Agreed for season {Season+1}   /   {deal.title}   ·   {deal.club}   /   Final check after the last fixture.";
            return true;
        }

        void ContractEnd()
        {
            releaseClause=0;
            weeklyBonus=0;
            if(string.IsNullOrEmpty(loanParent)) return;
            int year=startYear+Season-1;
            continuity.Remember(PartnerAt(Team(0),year+1),chemistry);
            continuity.Remember(PairKey(Team(0),year+1),pairPractice);
            continuity.Remember(CoachKey(Team(0),year+1),trust);
            ChangeSquad();
            formerClub=Team(0);
            newManagerYear=0;
            if(!string.IsNullOrEmpty(loanOrigin?.code))
            {
                var parent=Array.ConvertAll(new LeaguePyramid(loanOrigin,year+1,0,this).table,t=>t.name);
                ChangeCountry(loanOrigin,parent);
                loanOrigin=null;
            }
            MoveToFirst(Array.IndexOf(roster,loanParent));
            trust=continuity.Recall(CoachKey(loanParent,year+1));
            chemistry=PartnerAt(loanParent,year)==PartnerAt(loanParent,year+1) ? homeChemistry : 0;
            homeChemistry=0;
            pairPractice=PartnerAt(loanParent,year)==PartnerAt(loanParent,year+1) ? homePractice : 0;
            homePractice=0;
            reviewed=false; reviewCount=reviewRole=reviewForm=recallWork=0;
            coach="";
            contractNote="Loan complete   /   Back at "+loanParent;
            loanParent="";
        }

        public SeasonRecord campaign=new();
        public List<SeasonRecord> honours=new();
        public string coach="", matchGrowth="";
        public int reviewForm,reviewRole,reviewCount,coachScore;
        public int GoldenMeridians => honours?.FindAll(h=>h.rank==1).Count ?? 0;

        void PracticePoints(int i,int units)
        {
            if(ratings[i]>=99) return;
            practice[i]+=units;
            if(practice[i]>=20 && ratings[i]<MasteryThreshold) { ratings[i]++; practice[i]-=20; }
        }

        // A skill demonstrated every Saturday earns the same 14 points in each division.
        // Keep fractional half-points separate per skill. Cup matches retain full credit.
        public int[] leagueRemainder;
        int MatchUnits(int skill,bool international)
        {
            if(international || !Variable) return 2;
            if(leagueRemainder==null || leagueRemainder.Length!=ratings.Length)
                leagueRemainder=new int[ratings.Length];
            int total=leagueRemainder[skill]+28;
            leagueRemainder[skill]=total%SeasonGames;
            return total/SeasonGames;
        }

        void Performance(FullMatch game,bool international)
        {
            campaign??=new SeasonRecord();
            var s=campaign;
            s.year=Year; s.tier=division+1; s.club=Signed ? Team(0) : "Glasswater Assembly";
            s.strength=Signed ? ClubStrength : 2;
            s.ratingTotal+=game.Rating;
            matchGrowth="";
            int earned=0;
            void Credit(int skill,string name)
            {
                if(earned>=2 || ratings[skill]>=99) return;
                int old=ratings[skill];
                int units=MatchUnits(skill,international);
                PracticePoints(skill,units);
                matchGrowth+=(earned++==0 ? "" : "    ·    ")+name+(old!=ratings[skill] ? " +1 rating" :
                    units==0 ? " · progress banked" : units==1 ? " +0.5 practice" : " +1 practice");
            }
            if(game.scored>0) Credit(4,"Finishing");
            if(game.completed>0) Credit(1,"Short pass");
            if(game.tackles>0) Credit(6,"Tackling");
            if(international)
            {
                s.caps++; s.internationalGoals+=game.scored; s.internationalAssistsV1+=game.assistsV1;
                return;
            }
            s.games++; s.goals+=game.scored; s.assistsV1+=game.assistsV1;
            if(game.goals[0]>game.goals[1]) s.wins++;

            // Role evidence for the academy winger, across four club fixtures.
            int duty=Clamp(50+Math.Min(25,game.completed)+Math.Min(15,game.tackles*3)+
                Math.Min(10,game.scored*5)-Math.Min(30,game.losses*2));
            var runs=game.movementV1;
            reviewRole+=runs.offers>=3 ? (4*duty+runs.Score+2)/5 : duty;
            reviewForm+=game.Rating;
            if(++reviewCount<4) return;
            int role=reviewRole/4,form=reviewForm/4,confidence=Clamp(50+trust);
            coachScore=SelectionScore(role,form,Readiness,confidence);
            SetSelection();
            var factors=new[]{("Role",role,35),("Form",form,25),("Readiness",Readiness,20),("Trust",confidence,20)};
            Array.Sort(factors,(a,b)=>(Math.Abs(b.Item2-50)*b.Item3).CompareTo(Math.Abs(a.Item2-50)*a.Item3));
            coach=$"Review {played+1}   /   {coachScore} of 100\n{factors[0].Item1} {factors[0].Item2}   ·   {factors[1].Item1} {factors[1].Item2}\n"+
                (Readiness<65 ? "Book recovery before the next match." : role<60 ? "Protect the ball and find a short pass." :
                 form<65 ? "Work on finishing in the afternoon." : "Keep linking up with your striker.");
            reviewRole=reviewForm=reviewCount=0;
        }

        void CloseCampaign(bool won,Nation[] nations)
        {
            campaign.leagueTitle=won;
            campaign.Vote(this,nations);
            honours??=new List<SeasonRecord>();
            honours.Add(campaign);
            if(won || campaign.rank==1 || campaign.risingStar)
                media.Publish(FeedTopic.Honours,slot,campaign.year,
                    campaign.rank==1 ? "No. 7 wins the Golden Meridian" : won ? campaign.club+" win the league" :
                        "Rising star at "+campaign.club,
                    $"{campaign.club}   /   {campaign.games} games   ·   {campaign.goals} goals"+
                        (won ? "   ·   League champions" : ""),
                    campaign.rank==1 ? "Best in the world. And we saw the beginning." :
                        won ? "I’m keeping the ticket from the title season." : "Remember the name. Plenty more to come.",
                    "adi","I’ve saved the back page. You’ll want a copy of this one.");
            leagueRemainder=null;
            campaign=new SeasonRecord();
        }
    }
}
