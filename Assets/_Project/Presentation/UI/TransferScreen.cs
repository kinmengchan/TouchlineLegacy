using Touchline.Domain;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        string BidDeadline(AcademyWeek w)
        {
            int end=w.saga.deadline;
            return $"Rival bid   /   Before {Days[end/3%7]} {Times[end%3]}";
        }

        void TransferBrief(AcademyWeek w)
        {
            Text("Window shuts at Saturday afternoon kick-off.","city-meta");
            if(w.RequestedMove && !w.ManagerAnswered)
                Text("Transfer requested   /   Speak to the manager to hear the rival bid or pledge to stay.","city-tag");
            if(!w.ManagerAnswered)
                Option("MeetManager","Manager’s office   /   Talk about your future",ManagerMeeting,true);
            else if(w.saga.loyal)
                Text("You gave your word to stay. Renew to earn coach trust. A loan keeps the door open.","city-tag");
            else if(w.RivalLive)
                Text(BidDeadline(w)+"   ·   "+(w.saga.deadline-w.slot)+" slots left","city-tag");
            else Text(w.saga.bidder+" withdrew their bid. The original offers are still open.","city-meta");
        }

        void ManagerMeeting()
        {
            var w=Week;
            if(!w.Window || w.OpenTraining || w.ManagerAnswered) { Draw(); return; }
            var rules=w.ManagerTerms(catalogue);
            var lead=w.personality.Lead(catalogue.personality);
            var favourite=w.ManagerPreference(catalogue.personality);
            int slot=w.slot,revision=w.lifeRevision;
            var renewal=w.Choices()[0];
            var rival=w.RivalPreview(rules);
            Detail("MANAGER’S OFFICE");
            Conversation(w.Team(0),"PRIVATE TALK   /   RIGHT WING",District.Ground,Attire.Training,
                w.ClubMinutes==0 ? Reaction.Troubled : Reaction.Listening,guest:ManagerSpeaker());
            Dialogue(w.ClubMinutes==0 ? "“I can’t promise a start. Are you willing to fight for your place here?”" :
                "“I’m planning next season’s attack. Can I count on you, or is your agent taking calls?”");
            Text("Manager preference   /   "+favourite.name,"city-meta");
            if(lead==favourite)
                Text($"You’re my kind of player. Keep your word and earn {catalogue.personality.managerTrust} extra trust.","city-tag");
            else if(lead!=null) Text("Your style   /   "+lead.name);
            int raise=System.Math.Min(renewal.room-renewal.bonus,rules.renewalPremium);
            if(raise>catalogue.lifestyle.transfers.renewalPremium)
                Text($"Your style adds {raise-catalogue.lifestyle.transfers.renewalPremium} CR to the weekly raise.");
            void Answer(bool loyal)
            {
                if(w!=Week || !string.IsNullOrEmpty(save.fixture) || !w.AnswerManager(slot,revision,loyal,rules)) return;
                save.Store(); Draw(); Contracts();
            }
            ChoiceCard(Option("PromiseStay","I want to build something here",()=>Answer(true)),
                $"Renewal   ·   {WeeklyPay(renewal)+raise} CR / week",
                $"Renew for +{rules.keptTrust} trust. A permanent move costs {rules.brokenTrust} trust. Loans are neutral.");
            if(rival!=null)
            {
                Text(catalogue.lifestyle.agent.name.ToUpperInvariant()+"   /   "+rival.club,"city-meta");
                int extra=rival.bonus-w.RivalPreview(catalogue.lifestyle.transfers).bonus;
                ChoiceCard(Option("SeekBid",w.RequestedMove ? "Follow up my transfer request" : "I want to hear their offer",()=>Answer(false)),
                    $"Rival bid   ·   {WeeklyPay(rival)} CR / week"+(extra>0 ? $"   ·   Includes +{extra} for your style" : ""),
                    $"Open for {w.BidPeriods(rules)} periods. You can still renew.");
            }
            Text("You can answer once this window. Neither answer signs a contract.");
            Option("LaterManager","Decide later",Contracts);
        }
    }
}
