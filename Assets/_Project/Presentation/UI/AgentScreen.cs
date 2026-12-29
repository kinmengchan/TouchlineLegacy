using Touchline.Domain;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        void AgentDesk()
        {
            var w=Week;
            var rules=catalogue.lifestyle;
            var a=rules.agent;
            int trust=w.AgentTrust(a);
            Detail("MY AGENT");
            Banner(a.name.ToUpperInvariant(),$"TRUST {trust} / 100    ·    MARKET DISTRICT",District.Market);
            Text($"Club deals {w.agent.registrations}    /    Jobs {w.lifestyle.jobs}    /    Targets hit {w.agent.hits}    ·    Missed {w.agent.misses}","city-meta");
            Text(trust>=a.trusted ? $"“I can ask for up to {a.trustedRaise} more credits a week and pitch tougher sponsor targets.”" :
                $"“I can ask for up to {a.raise} more credits a week. At {a.trusted} trust I can push further.”","city-beat");
            Text($"Trust   ·   Paid job +{a.jobTrust}    Club registration +{a.clubTrust}    Sponsor hit +{a.hitTrust} / miss −{a.missTrust}");
            var deals=w.Choices();
            Text("TRANSFER BRIEF","city-name");
            if(w.Signed) MarketBrief();
            if(deals.Length>0)
            {
                var time=AcademyWeek.RecommendDeal(deals,false);
                var pay=AcademyWeek.RecommendDeal(deals,true);
                Text($"For minutes   /   {time.title} with {time.club}   ·   {time.minutes} min projected","city-tag");
                Text($"For income   /   {pay.title} with {pay.club}   ·   {AcademyWeek.Allowance+pay.bonus} CR per week","city-meta");
                Text("The coach reviews minutes after four matches. A loan ends with a return to your parent club.");
                Option("AgentDeals","Review club offers",Contracts,true);
            }
            else Text(w.Reserved ? w.contractNote : w.OpenTraining ? w.RecallHint :
                "“I’ll compare minutes and wages when offers arrive. Check back at midseason and after the last league fixture.”");
            Text("BRAND BRIEF","city-name");
            var s=w.lifestyle.sponsor;
            if(s.Active)
                Text($"{s.name}   /   {ProgressLabel(s)}   ·   {s.terms.games-s.games} appearances left.","city-tag");
            else if(w.CanPartner(rules))
                Text("“Quayside rewards passing. Northlight pays more but needs goals. Either deal shuts out the other brand until the term ends.”");
            else if(w.CampaignLive || w.CampaignPaid)
                Text(w.CampaignLive ? "Attend or release your booking before signing." : "Let’s revisit exclusive offers on Monday.");
            else Text($"For exclusive offers, reach {rules.partnershipRep} REP and complete {rules.partnershipJobs} jobs. You have {w.Reputation} REP and {w.lifestyle.jobs} jobs.");
            Option("AgentPartners",s.Active ? "Check contract" : "Review exclusive offers",Partners);
            Option("AgentJobs",w.CampaignLive ? "Manage booking" : "Weekly jobs",Sponsorships);
        }

        void Negotiate(AcademyWeek w,AcademyWeek.Deal d,int index)
        {
            var a=catalogue.lifestyle.agent;
            int raise=w.AgentRaise(d,a);
            if(w.CounterUsed)
            {
                Text($"{a.name} negotiated with {w.agent.club} this window.","city-meta");
                return;
            }
            if(raise==0) { Text("The club has reached its wage limit."); return; }
            int slot=w.slot,revision=w.lifeRevision,quote=d.bonus+raise;
            Option("AskAgent",$"Ask {a.name} for +{raise} CR per week",()=>{
                Detail("COUNTEROFFER");
                Banner(d.club,$"{d.title}   /   ONE SEASON",District.Market);
                Text($"Current offer   ·   {WeeklyPay(d)} CR / week","city-meta");
                Text($"Ask for {AcademyWeek.Allowance+quote} CR / week","city-name");
                Text($"+{raise} CR per week   ·   {PlayingTime(d.minutes)}","city-tag");
                Text($"This uses your one counteroffer for the window. Your minutes stay the same. Deadlines still apply.");
                if(w.Midseason) Text("Your final division and the club’s budget still need to clear at season end.","city-tag");
                Option("SendCounter","Negotiate this offer",()=>{
                    if(w!=Week || !string.IsNullOrEmpty(save.fixture) ||
                        !w.CounterOffer(slot,revision,index,d.club,quote,a)) return;
                    save.Store(); Contracts();
                },true);
                Option("CancelCounter","Keep comparing",Contracts);
            }).SetEnabled(w.CanManageLife);
        }
    }
}
