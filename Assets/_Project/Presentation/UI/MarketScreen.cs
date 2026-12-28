using Touchline.Domain;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        void MarketBrief()
        {
            var w=Week;
            Text($"Value {w.Valuation} CR    ·    Target {w.SalaryTarget} CR / week","city-tag");
            if(w.releaseClause>0) Text($"Release clause   /   {w.releaseClause} CR ceiling on permanent bids.");
            if(!string.IsNullOrEmpty(w.loanParent))
                Text("On loan from "+w.loanParent+" until the last league match.","city-meta");
        }

        void InternationalMarket()
        {
            var w=Week;
            int slot=w.slot,revision=w.lifeRevision;
            Detail(w.DeadlineDay ? "DEADLINE DAY" : "OVERSEAS OFFERS");
            string countdown=w.WindowSlots==1 ? "FINAL SLOT" : w.WindowSlots+" SLOTS LEFT";
            Banner("THE SHORTLIST",countdown+"   /   "+w.Year,District.Market);
            MarketBrief();
            if(w.DeadlineDay) Text("A late buyer has called. New terms expire at kick-off.","city-beat");
            else Text($"These terms expire before the last {w.marketRules.deadlineSlots} slots. Waiting could mean a different buyer.");
            int count=0;
            void Quote(OverseasTerms terms,string label)
            {
                var d=w.OverseasOffer(catalogue.nations,terms);
                if(d==null) return;
                count++;
                string competition=d.destination.name+"   /   "+d.destination.leagues[d.tier];
                Text(label.ToUpperInvariant(),"city-meta");
                Text(d.club,"city-name");
                Text(competition);
                Text($"{AcademyWeek.Allowance+d.bonus} CR / week   ·   {d.minutes} min forecast","city-tag");
                Text(d.loan ? "Return to "+w.Team(0)+" after the last league fixture." :
                    d.clause>0 ? $"Release clause   /   {d.clause} CR" : "No release clause.");
                Option("Overseas"+terms,"Review "+label.ToLowerInvariant(),()=>{
                    Detail("CONTRACT REVIEW");
                    Banner(d.club,"RIGHT WING   /   ONE SEASON",District.Ground);
                    Text(competition,"city-meta");
                    Text($"{AcademyWeek.Allowance+d.bonus} CR per week   /   {d.minutes} min forecast","city-tag");
                    Text($"Club pays {d.fee} CR to {w.Team(0)}. This fee does not go into your wallet.");
                    Text($"Coach focus   /   {AcademyWeek.Sessions[d.drill].name}");
                    Text(d.loan ? $"Return to {w.Team(0)} after {d.destination.Games(d.tier)} league matches." :
                        d.clause>0 ? $"Permanent bids at midseason are capped at {d.clause} CR. You decide whether to leave." :
                        "Midseason bids use your full valuation.");
                    if(!d.loan && w.ManagerAnswered && w.saga.loyal)
                        Text($"Leaving costs {w.saga.terms.brokenTrust} trust with your manager.","city-tag");
                    Text("You still represent "+Country(w.national.country).name+". Signing closes this window.");
                    Option("SignOverseas","Sign agreement",()=>{
                        if(w!=Week || !string.IsNullOrEmpty(save.fixture) ||
                            !w.SignOverseas(slot,revision,catalogue.nations,terms,d)) return;
                        save.Store(); Draw();
                    },true);
                    Option("CompareInternational","Compare terms",InternationalMarket);
                },terms==OverseasTerms.Release);
            }
            Quote(OverseasTerms.Return,"Homecoming");
            Quote(OverseasTerms.Release,"Flexible contract");
            Quote(OverseasTerms.Salary,"Higher salary");
            Quote(OverseasTerms.Loan,"Season loan");
            if(count==0) Text("No overseas club can register you on these terms. Check your local offers.");
            Option("DomesticDeals","Compare local offers",Contracts);
        }
    }
}
