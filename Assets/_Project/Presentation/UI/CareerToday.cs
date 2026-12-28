using System;
using System.Collections.Generic;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        static District StoryVenue(string start) => start switch {
            "arc.home"=>District.Home, "arc.press" or "arc.transfer"=>District.Stadium, _=>District.Ground
        };

        // Use the schedule's enabled routes so the two views share eligibility and confirmations.
        void DrawToday(VisualElement root,GlasswaterGuide guide,CareerMoment moment)
        {
            var w=Week;
            int slot=w.slot;
            var cards=new List<(District area,string title,string line,string prompt,Action open)>();
            var seen=new HashSet<string>();
            Action Route(string id) => body.Q<Button>(id) is {enabledSelf:true,userData:Action open} ? open : null;
            void Offer(string id,District area,string title,string line,string prompt)
            {
                if(seen.Add(id) && Route(id) is Action open) cards.Add((area,title,line,prompt,open));
            }
            void Session(int id,string reason)
            {
                if(!w.Available(id)) return;
                var session=AcademyWeek.Sessions[id];
                Offer("Session"+id,id==0 || id==11 || id==12 ? District.Home : District.Ground,
                    w.ReturnDue ? "Back on the grass" : session.name,reason,
                    session.cost==0 ? "Review plan" : $"Review   ·   {-session.cost:+0;-0} energy");
            }
            void Visit(District area,string title,string line)
                => cards.Add((area,title,line,"Head over",()=>OpenMap(area,true)));

            if(w.Matchday)
            {
                string rival=w.International ? Country(w.national.Rival).name : w.CupToday?.Rival??w.Team(w.Opponent);
                Visit(District.Stadium,"Facing "+rival,!string.IsNullOrEmpty(save.fixture) ? "Your match is in progress." :
                    w.WingChance ? $"Coach wants you on the right. You have {w.Recommended} minutes to earn your place." :
                    w.MustWatch ? "You’re on the bench. Check in at the ground." :
                    $"Kickoff this afternoon. The staff recommend {w.Recommended} minutes.");
            }
            else
            {
                if(w.homeLife.Pending && w.Period==2)
                    Offer("TodayPersonal",District.Home,"Time with "+ContactName(w.homeLife.person),
                        w.homeLife.due==slot ? "Tonight is your last chance to keep your promise." :
                        "You promised an evening together. Make it tonight?","Review plans");
                Offer("CoachDoor",District.Ground,"A word before you go","The coach waves you over. "+w.breakthrough.name+" is still by the lockers.","Talk to them");
                Offer("MediaRequest",District.Stadium,"Still in your kit","The cameras are waiting. What will you say about the match?","Meet the press");
                if(w.ReturnDue) Session(1,"The physio needs to clear you before full training.");
                if(moment!=null && AcademyWeek.IsArc(moment.id))
                {
                    var venue=StoryVenue(AcademyWeek.ArcStart(moment.id));
                    Offer("TurningPoint",venue,moment.title,moment.why,"Read the story");
                }
                if(Route("TodayJourney")!=null)
                    Offer("TodayJourney",District.Ground,w.TunnelOpen ? "The tunnel" : w.CoachFarewell ?
                        "An empty office" : w.Homecoming()!=null ? "Come home" : "The first shirt",
                        w.TunnelOpen ? "Your former strike partner has a question." : w.CoachFarewell ?
                        "One last session for the manager who left?" : w.journey.firstClub+" remembers you.","Read club story");
                if(w.PersonalityReady(catalogue.personality))
                {
                    var path=w.personality.Lead(catalogue.personality);
                    Offer("TodayPersona",District.Ground,path.title,ContactName(path.person)+"   /   "+path.message,"Review invitation");
                }
                Offer("IntakeTrial",District.Ground,w.intakeRound==0 ? "Earn your place" : "Another shot",
                    "Show the coaches how you receive, move and recover.","Review trial");
                if(w.DeadlineDay && !w.Midseason && w.Age>=w.marketRules.minimumAge)
                    Offer("Contracts",District.Market,"Deadline day",w.WindowSlots==1 ? "Last call before kick-off." : "The phone is ringing again. "+w.WindowSlots+" slots before kick-off.","Compare late offers");
                if(w.RivalLive) Offer("TodayBid",District.Market,"A call from your agent",BidDeadline(w),"Compare offers");
                if(w.Period==0 && w.Day!=6 && !w.Resting) Session(w.Duty,"The squad is due on the training pitch this morning.");
                if(w.LatestTalk is TeamTalk plan && plan.choice==1 && !plan.Resolved && !plan.trained)
                    Session(plan.drill,"You promised to work on this before the next match.");
                if(guide.evening?.person is CityPerson person)
                    Offer("CareerCity",GlasswaterGuide.Locate(person.place),guide.evening.Title,
                        "An evening with "+person.name+" at "+person.place+".","See invitation");
                if(guide.local is LocalEvent local) Visit(local.area,local.title,local.host+"   /   "+local.line);
                if(guide.encounter is StreetEncounter chance)
                    cards.Add((chance.area,chance.Returning ? "Back with "+chance.speaker : chance.speaker,
                        chance.line,"Say hello",()=>StreetPreview(chance,true)));
                if(guide.outing is LifeEvent outing)
                    Offer("OffPitch",GlasswaterGuide.Locate(outing.place),outing.title,outing.story,"Take a look");
                foreach(var story in guide.visits)
                    Offer("Story"+story.id,GlasswaterGuide.Locate(story.location),story.title,story.beat,"See invitation");
                if(guide.club is ClubInvitation club)
                    Offer("ClubInvite",District.Ground,club.title,club.speaker+"   /   "+club.line,"Join the conversation");
                if(w.Resting || w.energy<35 || w.fatigue>=70) Session(0,w.Resting ? "Give the knock time to heal." : "Your legs are heavy. Take a break before the next fixture.");
                if(w.Period==1) Session(w.CoachDrill(w.Team(0),w.Year),"The coach wants you to work on this before the next game.");
                if(w.Period==2) Session(12,"Sit down with the family before tomorrow’s session.");
                Session(11,"Watch the footage and study the spaces that opened up.");
                Session(0,"Put your feet up and save your energy for the next fixture.");
                Session(1,"Loosen up with a light recovery session.");
            }
            if(cards.Count==0) Visit(guide.focus,"Around Glasswater","See what’s happening in town.");

            Label Caption(VisualElement parent,string value,string style)
            {
                var label=new Label(value) {pickingMode=PickingMode.Ignore};
                label.AddToClassList(style); parent.Add(label); return label;
            }
            bool Current() => w==Week && slot==w.slot && root.parent==body;
            int index=0;
            Caption(root,$"{Days[w.Day].ToUpperInvariant()}   /   {Times[w.Period].ToUpperInvariant()}   ·   S{w.Season:00}   WEEK {w.Week:00}   ·   {w.credits} CR","today-clock");
            var scene=new VisualElement {name="TodayScene"};
            scene.AddToClassList("today-scene"); root.Add(scene);
            var storyBox=new VisualElement();
            storyBox.AddToClassList("today-story"); root.Add(storyBox);
            var headline=Caption(storyBox,"","today-title");
            headline.AddToClassList("academy-title");
            var line=Caption(storyBox,"","today-line");
            var nav=new VisualElement();
            nav.AddToClassList("today-nav"); root.Add(nav);
            void Open() { if(Current()) cards[index].open(); }
            void Step(int delta)
            {
                if(!Current()) return;
                index=(index+cards.Count+delta)%cards.Count;
                Show();
            }
            Button Control(string id,string label,Action action)
            {
                var b=new Button(action){name=id,text=label,userData=action};
                nav.Add(b); return b;
            }
            Button launch=null;
            if(cards.Count>1) Control("TodayPrev","‹",()=>Step(-1));
            launch=Control("TodayOpen","",Open);
            launch.AddToClassList("active");
            if(cards.Count>1) Control("TodayNext","›",()=>Step(1));
            void Show()
            {
                var card=cards[index];
                scene.Clear();
                var art=HomeArt(card.area);
                art.StretchToParentSize(); scene.Add(art);
                if(card.area!=District.Home && card.area!=District.Cafe)
                    Atmosphere(art,guide.weather,w.Period,card.area==District.Pier);
                Caption(scene,VenueTitle(w,card.area),"today-place");
                Caption(scene,Outlook(guide.weather),"today-weather");
                if(cards.Count>1) Caption(scene,$"SWIPE    {index+1} / {cards.Count}","today-count");
                headline.text=card.title;
                line.text=card.line;
                launch.text=card.prompt+"    ›";
            }
            Gestures(scene,(delta,scale,point)=>{
                if(Mathf.Abs(delta.y)>Mathf.Abs(delta.x)) scroll.scrollOffset-=Vector2.up*delta.y;
            },delta=>{
                if(Mathf.Abs(delta.x)>Mathf.Abs(delta.y)) Step(delta.x<0 ? 1 : -1);
            },Open);
            Show();

            foreach(string id in new[]{"TodayPersonal","MailHome","MailCoach","MailTeammate","MailRival","TeamTalk","TodaySquad","ClubInvite","CareerCity"})
            {
                if(Route(id) is not Action action) continue;
                var link=new Button(action){name="TodayMessage",text=body.Q<Button>(id).text+"    ›",userData=action};
                link.AddToClassList("city-choice"); root.Add(link);
                break;
            }
        }
    }
}
