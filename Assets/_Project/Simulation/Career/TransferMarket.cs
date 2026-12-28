using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class MarketRules
    {
        public int perOverall,perReputation,perForm,budgetUnit,wageStep,clausePercent,deadlineSlots,
            deadlineRaise,loyalRaise,topFlight,loanPercent,minimumAge;
        public bool Valid => perOverall>0 && perReputation>0 && perForm>0 && budgetUnit>0 && wageStep>0 &&
            clausePercent>loanPercent && clausePercent<100 && loanPercent>0 && deadlineSlots>0 &&
            deadlineSlots<21 && deadlineRaise>0 && loyalRaise>0 && topFlight>0 && minimumAge>0;
    }

    [Serializable]
    public struct ClubAccount
    {
        public string club;
        public int net;
    }

    public enum OverseasTerms { Release, Salary, Loan, Return }

    public sealed partial class AcademyWeek
    {
        public int marketVersion,releaseClause,clubStrength;
        public string clubCountry;
        public Nation loanOrigin;
        public MarketRules marketRules;
        public string ClubCountry => string.IsNullOrEmpty(clubCountry) ? national?.country : clubCountry;
        public int ClubStrength => string.IsNullOrEmpty(clubCountry) ? national.strength : clubStrength;

        public void EnableMarket(MarketRules rules)
        {
            if(marketVersion!=0) return;
            if(rules==null || !rules.Valid) throw new ArgumentException("Invalid market rules");
            marketVersion=1;
            marketRules=rules;
        }

        bool UpgradeMarket()
        {
            continuity.accounts??=new();
            if(marketVersion==0) return string.IsNullOrEmpty(clubCountry) && releaseClause==0;
            if(marketVersion!=1 || marketRules==null || !marketRules.Valid || releaseClause<0) return false;
            if(!string.IsNullOrEmpty(clubCountry) && (!Signed || !Registered ||
                national.world==null || Array.IndexOf(national.world,clubCountry)<0)) return false;
            if(!string.IsNullOrEmpty(loanOrigin?.code) && (string.IsNullOrEmpty(loanParent) || !Registered ||
                loanOrigin.code==ClubCountry || Array.IndexOf(national.world,loanOrigin.code)<0 ||
                loanOrigin.sizes==null || loanOrigin.leagues==null || loanOrigin.sizes.Length!=loanOrigin.leagues.Length)) return false;
            var seen=new HashSet<string>();
            foreach(var a in continuity.accounts) if(string.IsNullOrEmpty(a.club) || !seen.Add(a.club)) return false;
            return true;
        }

        public int Valuation => marketVersion==0 ? 0 : Overall*marketRules.perOverall+
            Reputation*marketRules.perReputation+Clamp(coachScore)*marketRules.perForm;
        public int SalaryTarget => Allowance+(Overall+Reputation+Clamp(coachScore))/marketRules.wageStep;
        public bool DeadlineDay => Window && marketVersion==1 && WindowSlots>0 && WindowSlots<=marketRules.deadlineSlots;
        public int AskingFee(bool loan) => loan ? Valuation*marketRules.loanPercent/100 :
            releaseClause>0 ? Math.Min(releaseClause,Valuation) : Valuation;
        public int ManagerSince(string club,int year,string country=null) =>
            continuity.Find(country??ClubCountry)?.ManagerSince(club,year)??LeagueHistory.CoachSince(club,year);

        int WageLimit(string country,string club) =>
            (continuity.Find(country)?.Budget(club)??LeagueHistory.OpeningBudget)/BudgetDivisor;
        public int TransferFunds(string country,string club)
        {
            int index=continuity.Find(country)?.Budget(club)??LeagueHistory.OpeningBudget;
            return Math.Max(0,index*marketRules.budgetUnit+continuity.accounts.Find(a=>a.club==club).net);
        }
        public bool CanFund(Deal deal) => deal.fee==0 || marketVersion==1 && deal.fee>0 &&
            TransferFunds(deal.destination?.code??ClubCountry,deal.club)>=deal.fee;

        void SettleFee(Deal deal)
        {
            if(deal.fee<=0) return;
            void Post(string club,int amount)
            {
                int index=continuity.accounts.FindIndex(a=>a.club==club);
                var row=new ClubAccount {club=club,net=amount};
                if(index<0) continuity.accounts.Add(row);
                else { row.net+=continuity.accounts[index].net; continuity.accounts[index]=row; }
            }
            Post(Team(0),deal.fee);
            Post(deal.club,-deal.fee);
        }

        void ChangeCountry(Nation nation,string[] clubs)
        {
            clubCountry=nation.code;
            clubStrength=nation.strength;
            sizes=(int[])nation.sizes.Clone();
            roster=clubs;
            cachedSquads=null;
        }

        // Only move between pyramids before the opening fixture. The completed table
        // remains attached to the old country and national duty follows the passport.
        public Deal OverseasOffer(Nation[] nations,OverseasTerms terms)
        {
            if(worldVersion!=1 || marketVersion!=1 || !CanManageLife || !Window || Midseason || OpenTraining ||
                Age<marketRules.minimumAge || !Variable || nations==null || nations.Length<2 ||
                terms<OverseasTerms.Release || terms>OverseasTerms.Return) return null;
            bool returning=terms==OverseasTerms.Return;
            if(returning && (!journey.invited || Year<=journey.departure || ClubCountry==national.country)) return null;
            uint seed=WorldDraw.Hash(Team(0)+"/"+Year+"/market");
            int initial=WorldDraw.Roll(ref seed,nations.Length);
            if(terms==OverseasTerms.Loan) initial=(initial+nations.Length/2)%nations.Length;
            if(DeadlineDay && !returning) initial=(initial+1)%nations.Length;
            for(int step=0;step<nations.Length;step++)
            {
                var nation=nations[(initial+step)%nations.Length];
                if(nation.code==ClubCountry || returning && nation.code!=national.country || nation.sizes==null) continue;
                var pyramid=new LeaguePyramid(nation,Year,0,this);
                int tier=terms!=OverseasTerms.Loan && Selection>=marketRules.topFlight ? 0 : nation.sizes.Length-1;
                var clubs=Array.ConvertAll(pyramid.table,t=>t.name);
                int first=nation.Offset(tier),count=nation.Count(tier);
                if(returning)
                {
                    first=Array.IndexOf(clubs,journey.firstClub);
                    if(first<0) return null;
                    tier=0;
                    while(first>=nation.Offset(tier+1)) tier++;
                    if(tier<division) return null;
                    count=1;
                }
                int start=WorldDraw.Roll(ref seed,count);
                Deal best=null;
                int bestFit=int.MinValue;
                for(int i=0;i<count;i++)
                {
                    string club=clubs[first+(start+i)%count];
                    int room=WageLimit(nation.code,club);
                    int demand=Overall-pyramid.squads.Player(club,7).overall;
                    int fit=demand+ratings[Sessions[CoachDrill(club,Year,nation.code)].skill]+room;
                    if(fit<=bestFit) continue;
                    bool loan=terms==OverseasTerms.Loan;
                    int bonus=SalaryTarget-Allowance+(DeadlineDay ? marketRules.deadlineRaise : 0);
                    // Leave room for the wage alternative even when the buyer is at its ceiling.
                    if(terms==OverseasTerms.Release) bonus=Math.Min(bonus,Math.Max(0,room-marketRules.loyalRaise));
                    if(terms==OverseasTerms.Salary) bonus+=marketRules.loyalRaise;
                    if(loan) bonus=Math.Min(bonus,weeklyBonus);
                    var offer=new Deal {club=club,tier=tier,loan=loan,destination=nation,destinationRoster=clubs,
                        origin=Array.Find(nations,n=>n.code==ClubCountry),
                        title=returning ? "Homecoming" : loan ? "Overseas loan" : "International transfer",
                        fee=returning ? 0 : AskingFee(loan),bonus=returning ? 0 : Math.Min(room,bonus),
                        clause=terms==OverseasTerms.Release ? Valuation*marketRules.clausePercent/100 : 0};
                    if(!CanFund(offer) || offer.origin==null) continue;
                    Forecast(offer,Year);
                    bestFit=fit;
                    best=offer;
                }
                if(best!=null) return best;
            }
            return null;
        }

        public bool SignOverseas(int expected,int revision,Nation[] nations,OverseasTerms terms,Deal shown)
        {
            if(slot!=expected || revision!=lifeRevision || shown==null) return false;
            var offer=OverseasOffer(nations,terms);
            if(offer==null || offer.club!=shown.club || offer.destination.code!=shown.destination?.code ||
                offer.bonus!=shown.bonus || offer.clause!=shown.clause || offer.fee!=shown.fee ||
                offer.minutes!=shown.minutes || offer.tier!=shown.tier ||
                !RegisterDeal(offer.loan ? 2 : 1,offer,Season,Year)) return false;
            lifeRevision++;
            return true;
        }
    }
}
