using System;

namespace Touchline.Domain
{
    public sealed partial class AcademyWeek
    {
        // The review weights are specified by GDD 07. The bands are prototype tuning.
        const int SquadCut=40, RotationCut=50, StarterCut=60, RecallDrills=2;
        const int BudgetDivisor=8, PartnerSessions=3;
        public int HealthMinutes => Resting || ReturnDue ? 0 : managedReturn ? 30 :
            Readiness>=75 ? 90 : Readiness>=55 ? 60 : 30;
        public static int SelectionScore(int role,int form,int readiness,int confidence) =>
            (35*role+25*form+20*readiness+20*confidence+50)/100;

        public int selectionVersion=1;
        bool UpgradeSelection()
        {
            if(selectionVersion==0) selectionVersion=1;
            if(selectionVersion!=1 || unusedGames<0 || unusedGames>played ||
                reviewed && selectionMinutes!=0 && selectionMinutes!=30 && selectionMinutes!=60 && selectionMinutes!=90)
                return false;
            if(!Reserved) return true;
            return Signed && pendingDeal.season==Season+1 && pendingDeal.kind>=0 && pendingDeal.kind<=3 &&
                pendingDeal.tier>=0 && pendingDeal.tier<(Variable ? sizes.Length : roster.Length/8) &&
                pendingDeal.fee>=0 && pendingDeal.bonus>=0 && !string.IsNullOrEmpty(pendingDeal.club);
        }

        public int selectionMinutes,recallWork,unusedGames,rolePractice,pairPractice,homePractice;
        public bool reviewed;
        public bool Reserve => Signed && reviewed && selectionMinutes==0 && !International;
        public int ClubMinutes => !Signed || International || !reviewed ? 90 : WingChance ? 30 : selectionMinutes;
        public int Recommended => Math.Min(RotationMinutes,Math.Min(HealthMinutes,ClubMinutes));
        public int CoachDrill(string club,int year,string country=null)
        {
            int start=ManagerSince(club,year,country);
            int change=start-LeagueHistory.CoachSince(club,year);
            return 3+(int)((WorldDraw.Hash(club)/LeagueHistory.SquadSize+(uint)(start/4+change))%3);
        }
        public string RecallHint => $"Reserve squad   /   {recallWork} of {RecallDrills} sessions. Book "+
            Sessions[CoachDrill(Team(0),Year)].name+" or Combination play for a 30-minute recall.";

        public int nextGuestGame;
        public int GuestDrill(CityRules rules,string person)
        {
            if(!Signed || PassingShirt || Period!=1 || Matchday || Resting || ReturnDue ||
                played<nextGuestGame || rules==null || city==null) return -1;
            var story=city.Find(person);
            if(story.Stage==0 && !story.teamRival && story.teamBond==0) return -1;
            bool friend=story.Bond(rules)>=rules.friendAt;
            int drill=person switch {
                "owen" when friend && Reserve => CoachDrill(Team(0),Year),
                "adi" when friend => 13,
                "malik" when story.Rivalry(rules)>=rules.rivalAt => 4,
                _ => -1
            };
            return drill>=0 && Available(drill) ? drill : -1;
        }

        public bool GuestSession(int expected,CityRules rules,string person)
        {
            int drill=GuestDrill(rules,person);
            if(drill<0 || slot!=expected || !Book(expected,drill)) return false;
            nextGuestGame=played+4;
            if(person=="owen")
            {
                recallWork=0;
                selectionMinutes=30;
                coach=last="Owen backed your recall   /   Up to 30 minutes.";
            }
            else
            {
                int skill=person=="adi" ? 1 : 0;
                PracticePoints(skill,2);
                last=person=="adi" ? "Adi   /   Square ball rehearsed   ·   Short passing practice" :
                    "Malik   /   Contested reception   ·   First touch practice";
            }
            return true;
        }

        void TrainForSelection(int id)
        {
            if(!Signed) return;
            if(id==3 || id==13) pairPractice=Math.Min(PartnerSessions,pairPractice+1);
            if(id!=13 && id!=CoachDrill(Team(0),Year)) return;
            rolePractice=Math.Min(PartnerSessions,rolePractice+1);
            if(!Reserve || ++recallWork<RecallDrills) return;
            selectionMinutes=30;
            recallWork=0;
            coach="Recall earned   /   Up to 30 minutes at the next fixture.";
        }

        void SetSelection()
        {
            reviewed=true;
            recallWork=0;
            selectionMinutes=coachScore>=StarterCut ? 90 : coachScore>=RotationCut ? 60 :
                coachScore>=SquadCut ? 30 : 0;
        }

        // Unused substitutes advance the competition but earn no appearance, rating,
        // skill evidence, fatigue, XP or personal statistics for the replacement.
        public bool WatchFromBench(int expected,Nation[] nations,bool volunteer=false)
        {
            if(slot!=expected || !Matchday || PassingShirt || !(MustWatch || volunteer && CanRestFixture)) return false;
            if(International) return WatchInternational();
            if(CupToday!=null) return SimulateCupBench();
            uint state=unchecked((uint)Seed^WorldDraw.Hash(Team(0)));
            var g=FullMatch.Start(Seed,awayFixture:Away);
            g.goals[0]=LeaguePyramid.Goals(ref state,Away ? 0 : Support.goalThresholdBonus);
            g.goals[1]=LeaguePyramid.Goals(ref state,Away ? Support.goalThresholdBonus : 0);
            string score=Team(0)+"  "+g.goals[0]+" – "+g.goals[1]+"  "+Team(Opponent);
            if(HasPledge) pledgeStart++;
            campaign.year=Year; campaign.club=Team(0); campaign.tier=division+1;
            lastTrip=Away; lastResult=Math.Sign(g.goals[0]-g.goals[1]); lastScored=0;
            media.Record(this,g,true);
            RecordClub(g,true);
            ReviewStories(g,true);
            DressingRoom(g,true);
            LeagueRound(g,nations);
            unusedGames++; played++;
            lastXp=0; lastLevelUp=false;
            if(Round==0) xpRemainder=0;
            result=score+"   /   Unused substitute";
            Advance(result);
            return true;
        }

        [Serializable]
        public sealed class Agreement
        {
            public int season,tier,bonus,kind,fee;
            public string club;
        }
        public Agreement pendingDeal;
        public bool Reserved => pendingDeal!=null && pendingDeal.season>0;
        public bool OpenTraining => Window && !Midseason && Reserve;
        public bool Midseason => Signed && Round==SeasonGames/2;
        public bool Window => Signed && played>0 && !PassingShirt && !Matchday && !Reserved &&
            (Midseason ? string.IsNullOrEmpty(loanParent) : Round==0 && dealSeason<Season);
        public int WageRoom(string club) => WageLimit(ClubCountry,club);

        string CoachKey(string club,int year) =>
            "coach/"+ClubCountry+"/"+club+"/"+ManagerSince(club,year);

        public string PairKey(string club,int year) => "training/"+PartnerAt(club,year);
        int RepsAt(string club,int year) => club==Team(0) && PartnerAt(club,year)==PartnerAt(club,Year)
            ? pairPractice : continuity.Recall(PairKey(club,year));

        void Forecast(Deal deal,int year)
        {
            string country=deal.destination?.code??ClubCountry;
            deal.room=WageLimit(country,deal.club);
            deal.bonus=Math.Min(deal.bonus,deal.room);
            deal.drill=CoachDrill(deal.club,year,country);
            deal.reps=deal.destination==null ? RepsAt(deal.club,year) :
                continuity.Recall("training/"+country+"/"+LeagueHistory.Member(deal.club,year,9));
            int skill=Sessions[deal.drill].skill;
            int fit=ratings[skill]+rolePractice+deal.reps;
            int opportunity=deal.loan || deal.tier>division ? 90 : deal.tier<division ? 30 : 60;
            int minutes=fit>=StarterCut ? Math.Min(90,opportunity+30) : fit<SquadCut ? Math.Max(30,opportunity-30) : opportunity;
            deal.minutes=deal.club==Team(0) ? ClubMinutes : minutes;
        }

        bool RegisterDeal(int kind,Deal deal,int season,int year)
        {
            var destination=deal.destination;
            int index=Array.IndexOf(deal.destinationRoster??roster,deal.club);
            if(index<(destination?.Offset(deal.tier)??Offset(deal.tier)) ||
                index>=(destination?.Offset(deal.tier+1)??Offset(deal.tier+1)) ||
                (kind==0)!=(deal.club==Team(0)) || !CanFund(deal) ||
                deal.bonus>WageLimit(destination?.code??ClubCountry,deal.club)) return false;
            movedTo="";
            dealSeason=season;
            weeklyBonus=deal.bonus;
            agent.registrations++;
            RecordTransfer(kind,deal,season,year);
            SettleFee(deal);
            releaseClause=deal.clause;
            if(deal.loan) { loanParent=Team(0); homeChemistry=chemistry; homePractice=pairPractice; }
            if(kind!=0)
            {
                continuity.Remember(PartnerAt(Team(0),year),chemistry);
                continuity.Remember(PairKey(Team(0),year),pairPractice);
                continuity.Remember(CoachKey(Team(0),year),trust);
                ChangeSquad();
                formerClub=Team(0);
                newManagerYear=0;
                movedTo=deal.club;
                if(destination!=null)
                {
                    if(deal.loan) loanOrigin=deal.origin;
                    ChangeCountry(destination,deal.destinationRoster);
                }
                MoveToFirst(index);
                ResetTable();
                chemistry=continuity.Recall(PartnerAt(Team(0),year));
                pairPractice=continuity.Recall(PairKey(Team(0),year));
                trust=continuity.Recall(CoachKey(Team(0),year));
                reviewed=true;
                selectionMinutes=deal.minutes;
                reviewCount=reviewRole=reviewForm=recallWork=0;
                coach="New coach   /   "+Sessions[deal.drill].name+"   ·   Review after four fixtures.";
            }
            contractNote=$"Season {season}   /   {deal.title}   ·   {deal.club}";
            last=contractNote;
            return true;
        }

        void SettleAgreement(int season,int year)
        {
            if(!Reserved) return;
            var a=pendingDeal;
            pendingDeal=null;
            var offer=new Deal {club=a.club,tier=a.tier,loan=a.kind==2,
                title=a.kind==3 ? "Rival bid" : a.kind==2 ? "Loan" : a.kind==1 ? "Transfer" : "Renew"};
            Forecast(offer,year);
            offer.bonus=a.bonus; offer.fee=a.fee;
            if(a.season!=season || !RegisterDeal(a.kind,offer,season,year))
                contractNote="Move fell through   /   Division or wage budget changed. Still at "+Team(0)+". Compare new offers.";
        }
    }
}
