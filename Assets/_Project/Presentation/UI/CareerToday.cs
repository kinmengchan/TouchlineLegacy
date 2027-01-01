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

        // Display anchors for the three existing periods, never a wall-clock timer.
        static readonly string[] Hours={"08:00","14:00","20:00"};
        static string NextPeriod(AcademyWeek w) =>
            (w.Period==2 ? Days[(w.Day+1)%7]+" morning" : Times[w.Period+1])+"  "+Hours[(w.Period+1)%3];

        static string KickoffLabel(AcademyWeek w)
        {
            int kickoff=w.NextKickoffSlot;
            int days=kickoff/3-w.slot/3;
            string when=days==0 ? "Today "+Hours[kickoff%3] : days==1 ? "Tomorrow "+Hours[kickoff%3] : $"In {days} days";
            string competition=w.InternationalAt(kickoff) ? "National team" : w.CupAt(kickoff)!=null ? "Cup" : "League";
            return w.Matchday ? competition+"   /   Matchday" : competition+"   ·   "+when;
        }

        static void DailyHeader(VisualElement parent,AcademyWeek w)
        {
            var heading=new VisualElement {name="DayHeading"};
            parent.Add(heading);
            heading.Add(new Label(Days[w.Day]+"  ·  "+Times[w.Period]) { name="DayTitle" });
            heading.Add(new Label(Hours[w.Period]) { name="CareerClock" });
            var track=new VisualElement { name="DayProgress" };
            parent.Add(track);
            int monday=w.slot/21*21;
            for(int day=0;day<7;day++)
            {
                int start=monday+day*3;
                bool fixture=day==5 || w.CupAt(start+1)!=null || w.InternationalAt(start+1);
                var cell=new VisualElement();
                cell.AddToClassList("weekday");
                cell.EnableInClassList("fixture",fixture);
                cell.EnableInClassList("now",day==w.Day);
                track.Add(cell);
                cell.Add(new Label(Days[day].Substring(0,3).ToUpperInvariant()));
                var ticks=new VisualElement();
                ticks.AddToClassList("day-ticks");
                cell.Add(ticks);
                for(int period=0;period<3;period++)
                {
                    int at=start+period;
                    var tick=new VisualElement();
                    tick.AddToClassList(at==w.slot ? "current" : at<w.slot ? "elapsed" :
                        fixture && period==1 ? "kickoff" : "upcoming");
                    ticks.Add(tick);
                }
            }
        }

        AcademyWeek lastCalendar;
        int seenSlot,seenEnergy;
        void ShowTimeChange(VisualElement scene,AcademyWeek w)
        {
            int from=seenSlot,energy=w.energy-seenEnergy;
            bool advanced=lastCalendar==w && w.slot>from;
            lastCalendar=w; seenSlot=w.slot; seenEnergy=w.energy;
            if(!advanced) return;
            int days=w.slot/3-from/3;
            string title=w.Matchday ? "MATCHDAY" : days>0 ? "A NEW DAY" : Times[w.Period].ToUpperInvariant();
            string Stamp(int slot) => Days[slot/3%7].Substring(0,3)+" "+Hours[slot%3];
            var arrival=new VisualElement { name="TimeChange",pickingMode=PickingMode.Ignore };
            arrival.StretchToParentSize();
            scene.Add(arrival);
            void Line(string text,string id) => arrival.Add(new Label(text){name=id,pickingMode=PickingMode.Ignore});
            Line(title,"TimeHeading");
            Line(Stamp(from)+"   →   "+Stamp(w.slot),"TimeRange");
            Line($"Energy  {w.energy}   ({energy:+0;-0;0})","TimeEnergy");
            bool still=PlayerPrefs.GetInt("Touchline.Menu.ReduceMotion",0)!=0;
            if(!still)
            {
                float start=Time.unscaledTime;
                arrival.schedule.Execute(()=>arrival.style.opacity=Mathf.Clamp01((1.65f-Time.unscaledTime+start)/.4f))
                    .StartingIn(1250).Every(33);
            }
            arrival.schedule.Execute(arrival.RemoveFromHierarchy).StartingIn(1650);
        }

        // The owner disappears when the scroll content is replaced, including via the phone.
        void PinAdvance(Button action,VisualElement owner)
        {
            advanceBar.Clear();
            advanceBar.Add(action);
            advanceBar.style.display=DisplayStyle.Flex;
            owner.RegisterCallback<DetachFromPanelEvent>(_=>{
                if(action.parent!=advanceBar) return;
                advanceBar.Clear();
                advanceBar.style.display=DisplayStyle.None;
            });
        }

        void ChooseActivity()
        {
            var w=Week;
            int slot=w.slot;
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            Option("WeekBack","‹   Today",()=>Draw());
            var drills=new[]{2,3,4,5,6,7,8,9,10,13};
            bool training=Array.Exists(drills,w.Offered);
            Banner(training ? "Training ground" : "Choose an activity",
                Days[w.Day].ToUpperInvariant()+"   /   "+Times[w.Period].ToUpperInvariant(),
                training ? District.Ground : District.Home);
            Meters();
            Text("Preview any available activity before booking.","city-job");
            void Group(string heading,params int[] ids)
            {
                VisualElement grid=null;
                foreach(int id in ids)
                {
                    if(!w.Offered(id)) continue;
                    if(grid==null)
                    {
                        Text(heading,"city-meta");
                        grid=HubLinks();
                        grid.AddToClassList("session-grid");
                    }
                    var a=AcademyWeek.Sessions[id];
                    bool available=w.Available(id);
                    string cost=a.cost==0 ? "Free" : $"{-a.cost:+0;-0} energy";
                    var button=new Button(()=>{
                        if(w==Week && slot==w.slot && w.Available(id)) Draw(id);
                    }) {name="Plan"+id};
                    grid.Add(button);
                    ProfileText(button,w.ReturnDue ? "Return session" : a.name,"link-title");
                    ProfileText(button,available ? cost : "Rest needed","link-sub");
                    button.SetEnabled(available);
                }
            }
            Group("LIVE DRILLS   /   PLAY OR SIMULATE",Array.FindAll(drills,id=>Array.IndexOf(TechniqueBook.Session,id)>=0));
            Group("PRACTICE",Array.FindAll(drills,id=>Array.IndexOf(TechniqueBook.Session,id)<0));
            Group("RECOVERY & LIFE",1,0,11,12);
        }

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
                    w.International ? $"Represent {w.national.country} in the {w.national.Title}. The staff plan for {w.Recommended} minutes." :
                    w.CupToday is CupDraw draw ? $"{draw.Stage}   ·   {(draw.Away ? "Away" : "Home")}. The staff plan for {w.Recommended} minutes." :
                    $"{(w.Away ? "Away" : "Home")}   ·   Round {w.Round+1} of {w.SeasonGames}. The staff plan for {w.Recommended} minutes.");
            }
            else
            {
                if(w.homeLife.Pending && w.Period==2)
                    Offer("TodayPersonal",District.Home,"Time with "+ContactName(w.homeLife.person),
                        w.homeLife.due==slot ? "Tonight is your last chance to keep your promise." :
                        "You promised an evening together. Make it tonight?","Review plans");
                Offer("CoachDoor",District.Ground,"A word before you go","The coach waves you over. "+w.breakthrough.name+" is still by the lockers.","Talk to them");
                var report=w.media.Latest;
                if(report!=null && report.slot+1==slot)
                {
                    string reaction=CareerCopy(report.Reaction);
                    if(w.InterviewOpen) Offer("MediaRequest",District.Stadium,report.score,reaction,"Meet the press");
                    else cards.Add((District.Stadium,report.score,reaction,"Match reaction",WeekReview));
                }
                Offer("ClubGoodbye",District.Stadium,"One last lap","Say goodbye to "+w.formerClub+".","Watch the farewell");
                Offer("Ceremony",District.Stadium,"The season in lights","The awards have been announced.","See the results");
                if(w.managedReturn) Offer("TodayPath",District.Ground,"Return to play","A short appearance or a supervised reserve session.","Compare options");
                else if(w.Veteran) Offer("TodayPath",District.Ground,"Your next role","Review pace and your role before the season ends.","View career outlook");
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
                if(w.Period==0 && string.IsNullOrEmpty(save.fixture))
                {
                    if(w.Day==6)
                        cards.Add((District.Home,"Sunday review",report!=null && report.slot/21==slot/21 ?
                            report.score+"   ·   "+CareerCopy(report.Headline) : MorningLine(w),"Week highlights",WeekReview));
                    else
                        cards.Add((District.Ground,w.NextKickoffSlot/3==slot/3 ? "Matchday briefing" :
                            w.NextKickoffSlot/3==slot/3+1 ? "One day to go" : "Morning briefing",
                            MorningLine(w),"Read messages",OpenPhone));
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
            // Resolve the announced stop against the live save, never a preview callback.
            if(arrivalSlot==slot && arrivalId!=null && !w.Matchday)
            {
                var inbox=PhoneInbox(w,guide).Find(item=>item.id==arrivalId);
                string title=arrivalId=="Encounter" ? guide.encounter?.speaker : inbox?.subject;
                int found=cards.FindIndex(card=>card.title==title);
                if(found>0)
                {
                    var pause=cards[found];
                    cards.RemoveAt(found);
                    cards.Insert(0,pause);
                }
                else if(found<0 && inbox!=null)
                    cards.Insert(0,(inbox.venue??District.Home,inbox.sender,inbox.subject,"View message",inbox.open));
            }
            arrivalId=null;
            if(cards.Count==0) Visit(guide.focus,"Around Glasswater","See what’s happening in town.");

            Label Caption(VisualElement parent,string value,string style)
            {
                var label=new Label(value) {pickingMode=PickingMode.Ignore};
                label.AddToClassList(style); parent.Add(label); return label;
            }
            bool Current() => w==Week && slot==w.slot && root.parent==body;
            int index=0;
            Caption(root,$"{w.Year}    /    WEEK {w.Week:00}     ·     {w.credits} CR","today-clock");
            DailyHeader(root,w);
            var fixture=NextFixture(w,root);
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
            launch.AddToClassList("today-link");
            if(cards.Count>1) Control("TodayNext","›",()=>Step(1));
            void Show()
            {
                var card=cards[index];
                scene.Clear();
                var art=HomeArt(card.area);
                art.StretchToParentSize(); scene.Add(art);
                if(card.area!=District.Home && card.area!=District.Cafe)
                    Atmosphere(art,guide.weather,w.Period,card.area==District.Pier);
                if(w.Period!=1)
                {
                    var light=new VisualElement { pickingMode=PickingMode.Ignore };
                    light.StretchToParentSize();
                    Color tint=w.Period==0 ? new Color32(255,180,76,27) : new Color32(19,19,86,91);
                    light.style.backgroundColor=tint;
                    scene.Add(light);
                }
                Caption(scene,VenueTitle(w,card.area),"today-place");
                Caption(scene,Outlook(guide.weather),"today-weather");
                if(cards.Count>1) Caption(scene,$"SWIPE    {index+1} / {cards.Count}","today-count");
                headline.text=card.title;
                line.text=card.line;
                launch.text=(w.Matchday ? "Match details" : card.prompt)+"    ›";
            }
            Gestures(scene,(delta,scale,point)=>{
                if(Mathf.Abs(delta.y)>Mathf.Abs(delta.x)) scroll.scrollOffset-=Vector2.up*delta.y;
            },delta=>{
                if(Mathf.Abs(delta.x)>Mathf.Abs(delta.y)) Step(delta.x<0 ? 1 : -1);
            },Open);
            Show();

            ShowTimeChange(scene,w);

            // Keep the full schedule reachable without competing with the next action.
            var details=new VisualElement { name="WeekDetails" };
            Meters(root);
            while(body.childCount>1) details.Add(body[1]);
            details.style.display=DisplayStyle.None;
            var schedule=new Button { name="ShowWeek",text="Schedule" };
            header.Insert(1,schedule);
            root.RegisterCallback<DetachFromPanelEvent>(_=>schedule.RemoveFromHierarchy());
            schedule.clicked+=()=>{
                if(!Current()) return;
                bool expand=details.style.display.value==DisplayStyle.None;
                if(expand) details.Insert(0,fixture);
                else root.Insert(root.IndexOf(scene),fixture);
                details.style.display=expand ? DisplayStyle.Flex : DisplayStyle.None;
                root.style.display=advanceBar.style.display=expand ? DisplayStyle.None : DisplayStyle.Flex;
                schedule.text=expand ? "Back to Today" : "Schedule";
                scroll.scrollOffset=Vector2.zero;
            };
            body.Add(details);

            if(w.Matchday)
            {
                // One route to the stadium, including substitutes and resumed fixtures.
                nav.style.display=DisplayStyle.None;
                launch.text=string.IsNullOrEmpty(save.fixture) ? "Go to stadium    ›" : "Return to stadium    ›";
                launch.AddToClassList("active");
                PinAdvance(launch,root);
                return;
            }
            int suggested=SuggestedSession(w);
            if(!w.Available(suggested)) return;
            var activity=AcademyWeek.Sessions[suggested];
            string label=w.ReturnDue ? "Return session" : activity.name;
            var advance=new Button(()=>{ if(Current() && w.Available(suggested)) Draw(suggested); })
                { name="NextPeriod", text=w.Period==2 ? NextPeriod(w)+"    ›" : "Continue   →   "+NextPeriod(w) };
            advance.AddToClassList("active");
            PinAdvance(advance,root);
            int change=activity.EnergyAfter(w.energy)-w.energy;
            string cost=activity.cost==0 ? "Free" : $"{change:+0;-0;0} energy";
            var summary=new Label(label+"   /   "+cost);
            advanceBar.Insert(0,summary);
            int available=0;
            for(int i=0;i<AcademyWeek.Sessions.Length;i++) if(w.Available(i)) available++;
            bool canPlan=w.Period!=2 && !w.ReturnDue && string.IsNullOrEmpty(save.fixture);
            var planButton=canPlan ? new Button(()=>{ if(Current()) PlanDay(); })
                {name="PlanDay",text=w.RivalLive ? "Transfer decision" : w.CoachWaiting ? "Meet the coach" :
                    w.InterviewOpen ? "Meet the press" : "Plan the day"} : null;
            if(available<2)
            {
                if(canPlan) advanceBar.Add(planButton);
                return;
            }
            var other=new Button(()=>{ if(Current()) ChooseActivity(); })
                { name="OtherPlans",text="Choose another activity" };
            if(!canPlan) { advanceBar.Add(other); return; }
            var options=new VisualElement {name="DayOptions"};
            other.text="Other activities";
            options.Add(other);
            options.Add(planButton);
            advanceBar.Add(options);
        }
    }
}
