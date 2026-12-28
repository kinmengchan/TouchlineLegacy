using Touchline.Domain;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        static string RoomTitle(SquadTopic topic) => topic switch {
            SquadTopic.Partnership=>"One more run",
            SquadTopic.ShirtRace=>"One place on the right",
            SquadTopic.Dispute=>"Who gets the last drill?",
            SquadTopic.Armband=>"The captain’s armband",
            SquadTopic.TeamTalk=>"Your team talk",
            _=>"Inside the squad"
        };

        static string RoomReminder(AcademyWeek w) => w.room.plan switch {
            SquadPlan.Train=>w.room.trained ? "Session done   /   Check in after the match" :
                "Promised   /   "+AcademyWeek.Sessions[w.room.drill].name,
            SquadPlan.Compete=>$"Challenge   /   Complete {w.room.terms.passTarget} passes",
            _=>"Coach   /   The captain’s armband"
        };

        void CoachDoor()
        {
            var w=Week;
            if(!w.CoachWaiting) { Draw(); return; }
            var b=w.breakthrough;
            var rules=w.RoomTerms(catalogue);
            int slot=w.slot,revision=w.lifeRevision;
            Detail("AFTER THE WHISTLE");
            Banner("ONE SHIRT","RIGHT WING    /    "+b.club,District.Ground);
            Text(b.score,"city-meta");
            Text($"NO. 7    /    {b.rating/10f:0.0}    ·    {b.goals} goals    ·    {b.passes} passes","city-tag");
            Text("COACH","city-meta");
            Text("“You’ve got their attention. Can you bring the rest of the team into it next time?”");
            Text(b.name.ToUpperInvariant()+"    /    NO. 14","city-meta");
            Text(w.SquadRival(14) ? "“Enjoy the headlines. I’m taking that place back.”" :
                "“Heard them singing your number. Strange feeling when you’re both chasing the same place.”");
            void Answer(bool accept)
            {
                if(w!=Week || !w.AnswerBreakthrough(slot,revision,accept,rules)) return;
                save.Store();
                Detail("AFTER THE WHISTLE");
                Text(b.reply,"city-name");
                Text(accept ? "Bench appearances leave your promise open." : "Your bond with No. 14 grew.","city-tag");
            }
            Option("CoachTarget",$"Promise {rules.passTarget} passes next club game",()=>Answer(true),true);
            Option("ShareCredit","Share the credit with No. 14",()=>Answer(false));
        }

        void SquadDesk()
        {
            var w=Week;
            var r=w.RoomTerms(catalogue);
            var topic=w.RoomTopic(r);
            int slot=w.slot,revision=w.lifeRevision;
            Detail("DRESSING ROOM");
            Banner(w.Team(0),w.room.captain ? "CAPTAIN   /   07" : w.Reserve ? "RESERVES" : $"RIGHT WING   /   {w.Recommended} MIN",District.Ground);
            Text($"MORALE {w.room.morale}    /    COACH TRUST {w.trust}    /    CHEMISTRY {w.chemistry}","city-meta");
            var track=new VisualElement();
            track.AddToClassList("squad-mood");
            var fill=new VisualElement();
            fill.style.width=Length.Percent(w.room.morale);
            track.Add(fill); body.Add(track);
            Text(w.room.morale<AcademyWeek.NeutralMood ? "The room falls quiet. The squad needs someone to follow through." :
                w.room.morale>AcademyWeek.NeutralMood ? "The lads are singing before the coach even walks in." :
                "Boots on. Everyone’s waiting for the team sheet.");
            Text("Coach focus   /   "+AcademyWeek.Sessions[w.CoachDrill(w.Team(0),w.Year)].name,"city-tag");
            Text($"Right wing   /   No. 14 {w.WingName}   ·   "+
                (w.WingDaysOut>0 ? $"{w.WingDaysOut} days out" : $"{w.WingMinutes} min in {catalogue.rotation.windowDays} days"),"city-beat");
            if(w.CoachWaiting) Option("RoomCoach","Speak to the coach",CoachDoor);
            else if(!string.IsNullOrEmpty(w.breakthrough.reply)) Text(w.breakthrough.reply,"city-beat");
            if(!string.IsNullOrEmpty(w.wingReport)) Text(w.wingReport,"city-tag");
            if(!string.IsNullOrEmpty(w.room.report)) Text(w.room.report,"city-beat");

            void Answer(bool together)
            {
                if(w!=Week || !string.IsNullOrEmpty(save.fixture) || !w.AnswerRoom(slot,revision,topic,r,together)) return;
                save.Store(); Draw(); SquadDesk();
            }
            if(w.room.plan!=SquadPlan.None)
            {
                Text(RoomReminder(w),"city-name");
                Text(w.room.plan==SquadPlan.Compete ? "Next club appearance. Being left on the bench pauses the challenge." :
                    "Due at the next league fixture, even if you’re on the bench.");
                if(w.room.plan==SquadPlan.Train && !w.room.trained && w.Available(w.room.drill))
                    Option("RoomPractice","Review promised drill",()=>Draw(w.room.drill),true);
            }
            else if(topic==SquadTopic.Armband)
            {
                Text("THE ARMBAND","city-name");
                Text("“You keep your word and the others listen. Will you lead us out?”","city-beat");
                Text($"Miss {r.captainMisses} dressing-room commitments as captain and the coach takes it back.");
                Option("LeadSquad","Take the armband",()=>Answer(true),true);
                Option("DeferCaptain","Give me another match",()=>Answer(false));
            }
            else if(topic!=SquadTopic.None)
            {
                int shirt=AcademyWeek.RoomShirt(topic);
                Text($"NO. {shirt}   /   {RoomTitle(topic)}","city-name");
                Text(topic switch {
                    SquadTopic.Partnership=>w.SquadBond(shirt)>=r.friendAt ?
                        "“Same run as last time? You know exactly when I’ll turn.”" :
                        "“When I drop deep, go beyond me. Stay behind and work on it?”",
                    SquadTopic.ShirtRace=>w.Reserve ? "“I’ve got the shirt. Come work with me if you want it back.”" :
                        "“Only one of us starts on the right. Do we train together or let the coach decide?”",
                    SquadTopic.TeamTalk=>"“Skipper, half the room wants more crosses. Do we rehearse them or will you show us on Saturday?”",
                    _=>"“The forwards took our crossing slot again. Will you share the pitch or prove you can do it alone?”"
                },"city-beat");
                var lead=w.personality.Lead(catalogue.personality);
                if(lead!=null)
                {
                    Text(lead.name.ToUpperInvariant(),"city-meta");
                    Text(lead.code switch {
                        "T"=>"“You’ve backed us before. Keep showing up and we’ll trust you even more.”",
                        "R"=>"“You wanted a rivalry. Prove it on Saturday. Lose and it’ll sting more.”",
                        "S"=>"“You’ve had your say. Now show us you can find a teammate.”",
                        _=>"“Coach notices when you quietly get the job done.”"
                    },"city-beat");
                }
                Text($"Train together for bond +{r.bondGain} and a truce. Compete for coach trust +{r.coachGain} and a rivalry. Miss either promise for morale −{AcademyWeek.BrokenWord} and bond −{r.bondLoss}.");
                Option("RoomTogether","Together   /   "+AcademyWeek.Sessions[w.RoomDrill(topic)].name,()=>Answer(true),true);
                Option("RoomCompete",$"Compete   /   Complete {r.passTarget} passes",()=>Answer(false));
            }
            Text("SQUAD TIES","city-name");
            foreach(int shirt in new[]{9,14,6})
            {
                int bond=w.SquadBond(shirt);
                string role=shirt==9 ? "Striker" : shirt==14 ? "Winger" : "Midfielder";
                Text($"#{shirt}   {role}   /   Bond {bond}   ·   "+(bond>=r.friendAt ? "Friend" : "Teammate")+
                    (w.SquadRival(shirt) ? "   ·   Rival" : ""),"city-meta");
            }
            Text(w.room.captain ? $"Captain   /   Missed commitments {w.room.misses} of {r.captainMisses}" :
                $"Captaincy   /   {w.room.appearances} of {r.captainGames} appearances   ·   {w.room.kept} of {r.captainPromises} shared sessions. Be selected with morale at least {AcademyWeek.NeutralMood}.");
        }
    }
}
