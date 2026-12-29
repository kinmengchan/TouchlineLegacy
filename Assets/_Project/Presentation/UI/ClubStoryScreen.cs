using System;
using Touchline.Domain;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        static bool HasDeparture(AcademyWeek w) => w.Signed && !string.IsNullOrEmpty(w.formerClub)
            && w.formerClub!=w.Team(0);

        void ClubGoodbye()
        {
            var w=Week;
            if(!HasDeparture(w)) { Draw(); return; }
            LegacyHeader("Today",()=>Draw());
            MilestoneStage(Milestone.Transfer,w.formerClub,w.Age,save.departureV1,w.formerClub);
            Text("The stand starts your song. You turn back to sing the last line with them.","city-beat");
            Text(string.IsNullOrEmpty(w.loanParent) ? "You leave your locker key on the hook." :
                "The kit man keeps your name on the locker until you return.","city-tag");
            Option("GoodbyeDone","Back to "+w.Team(0),()=>Draw(),true);
        }

        void ClubStory()
        {
            var w=Week;
            var j=w.journey;
            var rules=catalogue.squadLife;
            int slot=w.slot,revision=w.lifeRevision;
            bool free=w.CanManageLife && string.IsNullOrEmpty(save.fixture);
            Detail("THE FIRST SHIRT");
            Banner(string.IsNullOrEmpty(j.firstClub) ? w.Team(0) : j.firstClub,
                "CLUB STORIES   /   "+w.Year,District.Stadium);
            if(HasDeparture(w)) Option("ReplayDeparture","Your farewell   /   "+w.formerClub,ClubGoodbye);
            void Commit(Func<bool> change)
            {
                if(w!=Week || !string.IsNullOrEmpty(save.fixture) || !change()) return;
                save.Store(); Draw(); ClubStory();
            }
            if(w.TunnelOpen)
            {
                Text("AFTER THE WHISTLE   /   NO. 9","city-meta");
                Text("“I almost ran to celebrate with you. Then I saw that badge. What are we now?”","city-beat");
                Text("Swap shirts to end the rivalry or make the next meeting personal.");
                Option("SwapShirts",$"Swap shirts   /   Bond +{rules.bondGain}",()=>
                    Commit(()=>w.AnswerReunion(slot,revision,true,rules)),true).SetEnabled(free);
                Option("ChallengeNine",$"Challenge No. 9   /   Bond −{rules.bondLoss}",()=>
                    Commit(()=>w.AnswerReunion(slot,revision,false,rules))).SetEnabled(free);
            }
            if(w.CoachFarewell)
            {
                Text("THE EMPTY OFFICE   /   "+w.Team(0),"city-meta");
                Text("The old manager left a session plan on the board. The new boss hands you a different one. Which do you run this afternoon?");
                void Drill(bool fresh)
                {
                    int id=w.HandoverDrill(fresh);
                    var session=AcademyWeek.Sessions[id];
                    Text((fresh ? "New plan" : "Farewell")+"   /   "+session.name+$"   ·   Energy −{session.cost}","city-tag");
                    Option(fresh ? "NewPlan" : "Farewell",fresh ? $"Lead training   /   Trust +{rules.coachGain}" :
                        $"One last time   /   Morale +{AcademyWeek.WinMood}",()=>
                        Commit(()=>w.TrainAfterDeparture(slot,revision,fresh,rules)),fresh)
                        .SetEnabled(free && w.Period==1 && !w.Resting && !w.ReturnDue && w.Available(id));
                }
                Drill(true); Drill(false);
                Text("Choose once this season on a free training afternoon.");
            }
            if(w.CommunityReturn)
            {
                Text("FROM THE ACADEMY","city-meta");
                Text(w.SupporterMemory(j.firstClub)==-2 ?
                    "“You gave us your word, then left. A new kit won’t fix everything. Show us you’ll keep coming back.”" :
                    "“The kids still ask who wore that shirt. Help us get them a kit and we’ll put your name to the board.”","city-beat");
                Text("Share the Quayside campaign fee. Each contribution repairs one step of supporter trust.","city-tag");
                Option("JourneySponsor","Review sponsorships",Sponsorships,true).SetEnabled(free);
            }
            if(j.invited)
            {
                Text("A LETTER FROM HOME","city-meta");
                var offer=w.Homecoming();
                if(w.ClubCountry!=w.national.country && w.OverseasOffer(catalogue.nations,OverseasTerms.Return)!=null)
                    Option("AbroadReturn","Review your return home",InternationalMarket,true).SetEnabled(free);
                else if(offer==null) Text("The academy wants you back. Check the opening window in a later season when you’re eligible to move and your first club is in your division or below.");
                else
                {
                    Text("“There’s a hook in the dressing room with your name on it. Come home.”","city-beat");
                    Text($"D{offer.tier+1}   /   60 CR per week   ·   {offer.minutes} min forecast","city-tag");
                    Text("One season on base pay. Signing closes the window.");
                    if(w.ManagerAnswered && w.saga.loyal)
                        Text($"Leaving breaks your promise and costs {w.saga.terms.brokenTrust} trust.","city-tag");
                    Option("ReturnHome","Review homecoming",()=>{
                        Detail("COME HOME");
                        Text(offer.club,"city-name");
                        Text("Leave "+w.Team(0)+" now for one season on base pay?");
                        Option("ConfirmHome","Sign for 60 CR per week",()=>
                            Commit(()=>w.SignHomecoming(slot,revision,offer.club)),true);
                        Option("KeepLooking","Compare offers",Contracts);
                    },true).SetEnabled(free);
                }
            }
            Text("CLUB HISTORY","city-meta");
            if(string.IsNullOrEmpty(j.firstClub)) Text("This save has no record of your first club.");
            if(!string.IsNullOrEmpty(j.history))
                foreach(var line in j.history.Split('\n')) Text(line,"city-beat");
        }
    }
}
