using System;
using Touchline.Domain;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        static int WeeklyPay(AcademyWeek.Deal deal) => AcademyWeek.Allowance+deal.bonus;

        static string PlayingTime(int minutes) => minutes==0 ? "Reserves" : minutes+" min";

        void MarketHeader(string title,string phase)
        {
            body.Clear(); scroll.scrollOffset=UnityEngine.Vector2.zero;
            Option("WeekBack","‹   Today",()=>Draw());
            Banner(title,phase,District.Market);
            MarketBrief();
        }

        void DealCard(string id,AcademyWeek.Deal deal,string kind,string league,Action review,bool urgent=false)
        {
            var card=Option(id,"",review);
            card.AddToClassList("deal-card");
            card.EnableInClassList("urgent",urgent);
            card.Add(Crest(deal.club));
            var copy=new VisualElement {pickingMode=PickingMode.Ignore};
            copy.AddToClassList("deal-copy"); card.Add(copy);
            ProfileText(copy,kind+"   ·   "+league,"deal-kind");
            ProfileText(copy,deal.club,"deal-name");
            ProfileText(copy,$"{WeeklyPay(deal)} CR / week    ·    {PlayingTime(deal.minutes)}","deal-terms");
            ProfileText(card,"›","deal-arrow");
        }

        void Terms(AcademyWeek.Deal deal)
        {
            int delta=deal.bonus-Week.weeklyBonus;
            var summary=new VisualElement();
            summary.AddToClassList("prep-stats"); body.Add(summary);
            void Figure(string value,string label)
            {
                var cell=new VisualElement(); summary.Add(cell);
                ProfileText(cell,value,"prep-number");
                ProfileText(cell,label,"prep-caption");
            }
            Figure(WeeklyPay(deal).ToString(),"CR / week");
            Figure(delta.ToString("+0;-0;0"),"vs current");
            Figure(PlayingTime(deal.minutes),"Forecast");
        }

        void MarketBrief()
        {
            var w=Week;
            Text($"Value {w.Valuation} CR    ·    Target {w.SalaryTarget} CR / week","city-tag");
            Text($"Current pay   ·   {AcademyWeek.Allowance+w.weeklyBonus} CR / week");
            if(w.releaseClause>0) Text($"Release clause   /   {w.releaseClause} CR ceiling on permanent bids.");
            if(!string.IsNullOrEmpty(w.loanParent))
                Text("On loan from "+w.loanParent+" until the last league match.","city-meta");
        }

        void InternationalMarket()
        {
            var w=Week;
            int slot=w.slot,revision=w.lifeRevision;
            string countdown=w.WindowSlots==1 ? "FINAL SLOT" : w.WindowSlots+" SLOTS LEFT";
            MarketHeader(w.DeadlineDay ? "Deadline day" : "Overseas offers",countdown+"   /   "+w.Year);
            if(w.DeadlineDay) Text("A late buyer has called. New terms expire at kick-off.","city-beat");
            else Text($"These terms expire before the last {w.marketRules.deadlineSlots} slots. Waiting could mean a different buyer.");
            int count=0;
            void Quote(OverseasTerms terms,string label)
            {
                var d=w.OverseasOffer(catalogue.nations,terms);
                if(d==null) return;
                count++;
                string competition=d.destination.name+"   /   "+d.destination.leagues[d.tier];
                DealCard("Overseas"+terms,d,label,competition,()=>{
                    Detail("CONTRACT REVIEW");
                    Banner(d.club,label.ToUpperInvariant()+"   /   ONE SEASON",District.Ground);
                    Text(competition,"city-meta");
                    Terms(d);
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
                },w.DeadlineDay);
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
