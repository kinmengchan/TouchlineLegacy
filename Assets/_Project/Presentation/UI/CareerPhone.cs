using System;
using System.Collections.Generic;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        readonly Button phoneHandle=new() {name="OpenPhone"};
        bool PhoneAvailable => Week.Signed && !Week.Choosing && !Week.PassingShirt && !Week.Assessing &&
            Week.skillBook.activeSlot<0 && string.IsNullOrEmpty(save.fixture);

        void InstallPhone()
        {
            var strip=new VisualElement {name="PhoneStrip"};
            dock.Add(strip);
            strip.Add(phoneHandle);
            phoneHandle.clicked+=OpenPhone;
            // Capture on the strip before the nested button takes ownership of the touch.
            Gestures(strip,null,delta=>{
                if(-delta.y>Mathf.Abs(delta.x)) OpenPhone();
            },OpenPhone);
        }

        void RefreshPhone()
        {
            bool show=PhoneAvailable;
            dock.EnableInClassList("connected",show);
            phoneHandle.parent.style.display=show ? DisplayStyle.Flex : DisplayStyle.None;
            if(!show) return;
            var w=Week;
            var guide=new GlasswaterGuide(w,catalogue,cityPack);
            int count=PhoneInbox(w,guide).Count;
            phoneHandle.text="↑   Swipe up for phone"+(count>0 ? "     ·     "+count+" LIVE" : "");
        }

        List<(string id,string title,Action open)> PhoneInbox(AcademyWeek w,GlasswaterGuide guide)
        {
            int slot=w.slot;
            var items=new List<(string,string,Action)>();
            var invite=w.PersonalInvite(cityPack,catalogue.familyLife,out string contact);
            if(w.homeLife.Pending || invite!=PersonalBeat.None)
                items.Add(("Personal",PersonalLabel(w,w.homeLife.Pending ? w.homeLife.person : contact),PersonalScreen));
            foreach(var letter in w.letters)
                if(w.LetterReady(letter,cityPack))
                    items.Add(("Letter"+letter.role,LetterLabel(letter),()=>ReadLetter(letter)));
            if(w.RoomTopic(catalogue.squadLife)!=SquadTopic.None)
                items.Add(("Room","DRESSING ROOM    /    "+RoomTitle(w.RoomTopic(catalogue.squadLife)),SquadDesk));
            if(w.RivalLive) items.Add(("Bid",BidDeadline(w),Contracts));
            else if(w.Window && !w.OpenTraining && !w.ManagerAnswered) items.Add(("Manager","MANAGER    /    Your future",ManagerMeeting));
            if(w.CoachWaiting) items.Add(("CoachDoor","COACH    /    A word before you go",CoachDoor));
            if(w.InterviewOpen)
                items.Add(("Interview","PRESS    /    Post-match interview",PressRoom));
            if(w.Matchday)
                items.Add(("Fixture","MATCHDAY    /    "+(w.International ? w.national.Title : w.CupToday?.title??ClubName(w.Opponent)),()=>OpenMap(District.Stadium,true)));
            if(guide.evening?.person is CityPerson person)
                items.Add(("Evening",person.name+"    /    "+guide.evening.Title,()=>OpenMap(GlasswaterGuide.Locate(person.place),true)));
            if(w.Invitation is TeamTalk talk)
            {
                var speaker=Array.Find(cityPack.people,p=>p.id==talk.person);
                items.Add(("Team",speaker.name+"    /    "+talk.title,()=>TeamConversation(talk)));
            }
            foreach(var story in guide.visits)
                items.Add(("Story"+story.id,story.location+"    /    "+story.title,()=>Invitation(story,slot)));
            if(guide.club is ClubInvitation club)
                items.Add(("Club",club.speaker+"    /    "+club.title,()=>ClubVisit(w,slot,club)));
            if(guide.outing is LifeEvent outing)
                items.Add(("Outing",outing.place+"    /    "+outing.title,()=>LifeVisit(outing)));
            if(guide.local is LocalEvent local && (guide.evening?.person==null ||
                GlasswaterGuide.Locate(guide.evening.person.place)!=local.area))
                items.Add(("Local",local.host+"    /    "+local.title,()=>OpenMap(local.area,true)));
            return items;
        }

        void OpenPhone()
        {
            if(!PhoneAvailable || page.Q("CareerPhone")!=null) return;
            var w=Week;
            int slot=w.slot;
            var guide=new GlasswaterGuide(w,catalogue,cityPack);
            var inbox=PhoneInbox(w,guide);
            var phone=new VisualElement {name="CareerPhone"};
            phone.AddToClassList("handset");
            phone.StretchToParentSize();
            foreach(var child in page.Children()) child.SetEnabled(false);
            page.Add(phone);
            bool responded=false;
            void Close()
            {
                phone.RemoveFromHierarchy();
                foreach(var child in page.Children()) child.SetEnabled(true);
                if(responded) { CloseExplorer(); Draw(); }
            }
            void Go(Action open,string tab="Today")
            {
                Close();
                CloseExplorer();
                if(w!=Week || w.slot!=slot || !PhoneAvailable) { Draw(); return; }
                SelectTab(tab);
                open();
            }
            var wallpaper=new Image {image=Resources.Load<Texture2D>("Glasswater/City"),scaleMode=ScaleMode.ScaleAndCrop,
                tintColor=w.Period==2 ? new Color32(119,108,192,255) : new Color32(180,209,238,255)};
            wallpaper.StretchToParentSize(); phone.Add(wallpaper);
            var shade=new VisualElement();
            shade.StretchToParentSize();
            shade.AddToClassList("phone-tint"); phone.Add(shade);
            var frame=new VisualElement();
            frame.AddToClassList("phone-frame"); phone.Add(frame);
            var bar=new VisualElement();
            bar.AddToClassList("phone-bar"); frame.Add(bar);
            var back=new Button(){name="PhoneBack",text="‹    HOME"};
            bar.Add(back);
            var close=new Button(Close){name="PhoneClose",text="CLOSE    ×"};
            bar.Add(close);
            var list=new ScrollView {verticalScrollerVisibility=ScrollerVisibility.Hidden};
            frame.Add(list);
            var content=list.contentContainer;
            string current="Home",source="Home";
            FeedItem selected=default;
            TerraceChoice draft=TerraceChoice.Answer;
            Vector2 returnPosition=Vector2.zero;
            void Discuss(FeedItem item)
            {
                selected=item;
                source=current;
                returnPosition=list.scrollOffset;
                Show("Discussion");
            }
            back.clicked+=()=>{
                if(current=="Reply") { Show("Discussion"); return; }
                if(current!="Discussion") { Show("Home"); return; }
                Show(source);
                list.schedule.Execute(()=>{if(current==source) list.scrollOffset=returnPosition;});
            };
            void Note(string text,string style="phone-copy")
            {
                var label=new Label(text);
                label.AddToClassList(style);
                content.Add(label);
            }
            void Card(string id,string title,Action open)
            {
                var card=new Button(open){name="Phone"+id,text=title};
                card.AddToClassList("phone-card");
                content.Add(card);
            }
            void Show(string app)
            {
                current=app;
                back.text=app=="Reply" ? "‹    THREAD" : app=="Discussion" ? "‹    "+source.ToUpperInvariant() : "‹    HOME";
                content.Clear(); list.scrollOffset=Vector2.zero;
                back.style.visibility=app=="Home" ? Visibility.Hidden : Visibility.Visible;
                Note($"SEASON {w.Season:00}    /    WEEK {w.Week:00}    ·    {Times[w.Period].ToUpperInvariant()}","phone-meta");
                Note(app=="Home" ? Days[w.Day] : app=="Circle" ? "Social" : app,"phone-title");
                if(app=="Home")
                {
                    if(inbox.Count>0)
                        Card("Alert",inbox.Count+" LIVE    /    "+inbox[0].title,()=>Show("Messages"));
                    else Card("Alert","UP NEXT    /    "+ClubName(w.Opponent),()=>Show("Calendar"));
                    var grid=new VisualElement();
                    grid.AddToClassList("phone-grid"); content.Add(grid);
                    void App(string name,Color32 color,params int[] rows)
                    {
                        var tile=new Button(()=>Show(name)){name="Phone"+name};
                        tile.AddToClassList("phone-app"); grid.Add(tile);
                        tile.Add(PhoneIcon(color,rows));
                        var label=new Label(name){pickingMode=PickingMode.Ignore};
                        tile.Add(label);
                    }
                    App("Messages",new Color32(60,247,201,255),0,127,65,93,65,127,32);
                    App("Calendar",new Color32(255,143,100,255),34,127,65,127,73,65,127);
                    App("News",new Color32(110,210,255,255),0,126,66,123,67,123,126);
                    App("Club",new Color32(226,255,58,255),127,65,73,93,73,34,28);
                    App("People",new Color32(255,167,211,255),28,34,34,28,0,62,65);
                    App("Wallet",new Color32(255,210,87,255),0,126,64,127,69,127,0);
                    App("Player",new Color32(171,186,255,255),0,1,5,21,85,85,127);
                    App("Social",new Color32(255,148,169,255),54,73,65,65,34,20,8);
                    App("City",new Color32(121,238,235,255),28,34,73,65,34,20,8);
                    Note($"{w.Team(0)}    ·    {w.credits} CR","phone-meta");
                    return;
                }
                if(app=="Messages")
                {
                    Note(inbox.Count==0 ? "No invitations right now." : "Available this "+Times[w.Period].ToLowerInvariant(),"phone-meta");
                    foreach(var entry in inbox)
                        Card(entry.id,entry.title,()=>Go(entry.open,entry.id=="Local" || entry.id=="Evening" || entry.id=="Fixture" ? "CityMap" : "Today"));
                    if(w.LastResponse is TeamTalk reply) Note(reply.reply);
                    if(!string.IsNullOrEmpty(w.city.lastScene)) Note(w.city.lastScene);
                    Card("Journal","Story journal   ›",()=>Go(Journal,"Journal"));
                }
                else if(app=="Calendar")
                {
                    Note(Outlook(guide.weather)+" now   /   Local plans depend on availability.");
                    for(int day=w.Day;day<7;day++)
                    {
                        var e=LocalEvent.OnDay(day);
                        Note(Days[day].ToUpperInvariant(),"phone-meta");
                        if(w.CupAt(w.slot/21*21+day*3+1) is CupDraw tie)
                            Note(tie.title+" · "+tie.Stage+(tie.Away ? "   Away to " : "   Home v ")+tie.Rival);
                        if(day==2 && w.Registered && w.national.selected && w.national.year==w.Year &&
                            w.national.nextSlot/21%14+1==w.Week) Note("Afternoon   ·   "+w.national.Title+" v "+Country(w.national.Rival).name);
                        if(day==5 && (day>w.Day || w.Period<=1))
                            Note("Afternoon   ·   "+(w.Away ? "Away to " : "Home v ")+ClubName(w.Opponent));
                        if(day>w.Day || e.period>w.Period) Note(Times[e.period]+"   ·   "+e.host+" / "+e.title);
                        else if(guide.local==e) Card("Now","Now    /    "+e.title,()=>Go(()=>OpenMap(e.area,true),"CityMap"));
                        else if(Math.Abs(w.locals.Last(e.area))==w.slot/21*21+day*3+e.period+1)
                            Note((w.locals.Last(e.area)>0 ? "Joined" : "Expired")+"   ·   "+e.title);
                        else Note("No local event remaining today.");
                    }
                    Card("Fixtures","All league fixtures   ›",()=>Go(League,"Table"));
                }
                else if(app=="Reply")
                {
                    int revision=w.lifeRevision;
                    ReplyPanel(content,selected,draft,choice=>{draft=choice; Show("Reply");},()=>{
                        if(current!="Reply" || phone.parent!=page || w!=Week || !PhoneAvailable ||
                            !w.Respond(slot,revision,selected,draft,catalogue.terrace,cityPack.rules)) return;
                        if(selected.story?.topic==FeedTopic.Preview) selected=w.PhoneFeed(false)[0];
                        responded=true;
                        save.Store();
                        guide=new GlasswaterGuide(w,catalogue,cityPack);
                        inbox=PhoneInbox(w,guide);
                        Show("Discussion");
                    });
                }
                else if(app=="Discussion")
                {
                    if(w.CanReply(selected,catalogue.terrace))
                        Card("Reply","Your response    /    Review options   ›",()=>{ draft=TerraceChoice.Answer; Show("Reply"); });
                    else if(selected.Reply.Closed)
                        Note((selected.Reply.Public ? "POSTED    /    " : "")+selected.Reply.effects,"phone-meta");
                    else Note(w.Matchday ? "Replies paused for matchday" : "Replies closed","phone-meta");
                    SocialPost(content,selected,false,null,0);
                    if(w.InterviewOpen && selected.match==w.media.Latest)
                        Card("Press","Take the interview",()=>Go(PressRoom));
                }
                else if(app=="Social" || app=="Circle")
                {
                    bool circle=app=="Circle";
                    SocialTabs(content,circle,Show);
                    Note(circle ? "PRIVATE    /    Only you can see these messages" :
                        $"REP {w.Reputation}    ·    MEDIA {w.media.reputation:+0;-0;0}","phone-meta");
                    if(!circle && w.InterviewOpen) Card("Press","Live microphone   /   Take the interview",()=>Go(PressRoom));
                    var posts=w.PhoneFeed(circle);
                    int index=0;
                    foreach(var post in posts) SocialPost(content,post,circle,()=>Discuss(post),index++);
                    if(!circle)
                    {
                        if(!string.IsNullOrEmpty(w.saga.news) && !w.media.stories.Exists(b=>b.topic==FeedTopic.Transfer)) Note(w.saga.news);
                        if(!string.IsNullOrEmpty(w.lifestyle.sponsor.news)) Note(w.lifestyle.sponsor.news);
                        if(!string.IsNullOrEmpty(w.lifestyle.news)) Note(w.lifestyle.news);
                    }
                }
                else if(app=="News")
                {
                    var posts=w.PhoneFeed(false);
                    FrontPage(content,posts[0]);
                    if(w.InterviewOpen) Card("Reporter","Speak to the press   ›",()=>Go(PressRoom));
                    Card("Discuss","Read the reactions   ›",()=>Discuss(posts[0]));
                    if(w.Reserved)
                        Note("AGREEMENT    /    "+w.pendingDeal.club+" for next season, subject to registration.");
                    else
                    {
                        var bids=w.Choices();
                        for(int i=1;i<bids.Length;i++)
                        {
                            var deal=bids[i];
                            if(deal.club==w.Team(0)) continue;
                            if(i==3) { Card("Rumour3",deal.club+"   /   "+BidDeadline(w),()=>Go(Contracts)); continue; }
                            Card("Rumour"+i,"RUMOUR    /    "+deal.club+(deal.loan ?
                                " linked with loan for No. 7" : " eye move for No. 7"),()=>Go(Contracts));
                        }
                    }
                    Note(Country(w.ClubCountry).leagues[w.division].ToUpperInvariant(),"phone-meta");
                    if(w.Round>0)
                    {
                        int top=w.Standings()[0];
                        Note($"{ClubName(top)} lead after round {w.Round} with {w.points[top]} "+
                            (w.points[top]==1 ? "point." : "points."));
                    }
                    if(w.media.Latest==null && !string.IsNullOrEmpty(w.result)) Note(w.result);
                    Card("League",w.Team(0)+(w.Away ? " travel to " : " host ")+ClubName(w.Opponent),()=>Go(League,"Table"));
                    if(!string.IsNullOrEmpty(w.lastSeason)) Note(w.lastSeason);
                    if(!string.IsNullOrEmpty(w.national.verdict)) Note(w.national.verdict);
                    Card("World",w.national.Title+"   /   World football",()=>Go(World,"WorldFootball"));
                    if(posts.Count>1) Note("MORE FROM THE POST","phone-meta");
                    for(int i=1;i<posts.Count;i++)
                    {
                        var entry=posts[i];
                        Card("Article"+i,entry.Year+"   /   "+entry.Section+"\n"+entry.Title,()=>Discuss(entry));
                    }
                }
                else if(app=="Club")
                {
                    Note(w.Team(0),"phone-meta");
                    Note(w.Reserve ? w.RecallHint : $"Coach trust   {w.trust}     ·     Chemistry   {w.chemistry}");
                    if(!string.IsNullOrEmpty(w.clubNote)) Note(w.clubNote);
                    if(!string.IsNullOrEmpty(w.contractNote)) Note(w.contractNote);
                    if(w.Window && !w.OpenTraining) Card("Offers","Compare offers",()=>Go(Contracts));
                    Card("Squad","Dressing room   /   Morale "+w.room.morale,()=>Go(SquadDesk));
                    Card("Schedule","Today’s schedule",()=>Go(()=>Draw()));
                    Card("Training","Training ground",()=>Go(()=>OpenMap(District.Ground,true),"CityMap"));
                }
                else if(app=="People")
                {
                    Card("Agent",catalogue.lifestyle.agent.name+"   /   My agent",()=>Go(AgentDesk,"PlayerTab"));
                    Card("Family","Family   /   Bond "+w.family,()=>Go(Family,"PlayerTab"));
                    if(w.city.stories.Length==0) Note("People you meet will appear here.");
                    foreach(var story in w.city.stories)
                    {
                        var person=Array.Find(cityPack.people,p=>p.id==story.person);
                        if(person!=null) Note(person.name+"    /    "+story.Relationship(cityPack.rules));
                    }
                }
                else if(app=="Wallet")
                {
                    Note(w.credits+" CR","phone-title");
                    Note($"Weekly income   +{AcademyWeek.Allowance+w.weeklyBonus} CR\nRent   −{(w.apartment ? AcademyWeek.WeeklyRent : 0)} CR");
                    if(w.lifestyle.sponsor.Active) Card("Contract",ProgressLabel(w.lifestyle.sponsor),()=>Go(Partners,"PlayerTab"));
                    Card("Style","Lifestyle and endorsements",()=>Go(LifestyleHub,"PlayerTab"));
                    Card("Budget","Home and travel budget",()=>Go(Budget));
                    for(int i=w.ledger.Count-1;i>=0;i--) Note(w.ledger[i]);
                }
                else if(app=="Player")
                {
                    Note($"LEVEL {w.Level}     /     OVR {w.Overall}     /     REP {w.Reputation}","phone-meta");
                    Card("Personality","Personality   /   "+(w.personality.Lead(catalogue.personality)?.name??"Finding your style"),()=>Go(PersonalityScreen,"PlayerTab"));
                    Card("Stats","Player profile",()=>Go(Player,"PlayerTab"));
                    Card("Growth",$"Development   /   {w.statPoints} points",()=>Go(()=>Growth(),"PlayerTab"));
                    Card("Kit","Match techniques",()=>Go(Locker,"PlayerTab"));
                    Card("Honours","Trophy room",()=>Go(Honours,"PlayerTab"));
                }
                else if(app=="City")
                {
                    Card("Explore","Explore Glasswater",()=>Go(()=>Explore(),"CityMap"));
                    Card("Guide","District guide",()=>Go(()=>OpenMap(),"CityMap"));
                }
            }
            Show("Home");
        }

        void PressRoom()
        {
            var w=Week;
            if(!w.InterviewOpen) { Draw(); return; }
            var report=w.media.Latest;
            var rules=catalogue.media;
            int slot=w.slot;
            Detail("POST-MATCH INTERVIEW");
            Banner("THE GLASSWATER POST",report.competition,District.Stadium);
            Text(report.score,"city-meta");
            Text("“"+report.Question+"”","city-beat");
            Text($"Reputation {w.Reputation}   ·   Media {w.media.reputation:+0;-0;0}   ·   Limit ±{rules.reputationLimit}","city-tag");
            Text("Next appearance for club or country. Unused substitute games don’t count. Answering takes no time. The microphone closes after this slot.");
            void Answer(PressAnswer answer)
            {
                if(Week!=w || !w.Interview(slot,answer,rules)) return;
                save.Store();
                Draw();
            }
            Option("PressScore",$"I’ll score    /    +{rules.goalReward} or −{rules.goalPenalty} REP",()=>Answer(PressAnswer.Score));
            Option("PressCreate",$"I’ll complete {rules.passTarget} passes    /    +{rules.passReward} or −{rules.passPenalty} REP",()=>Answer(PressAnswer.Create));
            Option("PressDecline","No comment    /    No change",()=>Answer(PressAnswer.Decline));
        }

        // Seven-bit rows keep the icons crisp without a platform emoji font.
        static VisualElement PhoneIcon(Color32 color,int[] rows)
        {
            var icon=new VisualElement {pickingMode=PickingMode.Ignore};
            icon.AddToClassList("phone-icon");
            icon.style.backgroundColor=(Color)color;
            for(int y=0;y<rows.Length;y++)
                for(int x=0;x<7;x++)
                {
                    if((rows[y]&(64>>x))==0) continue;
                    int start=x;
                    while(x<6 && (rows[y]&(32>>x))!=0) x++;
                    var run=new VisualElement {pickingMode=PickingMode.Ignore};
                    run.AddToClassList("phone-ink");
                    run.style.left=10+start*4; run.style.top=10+y*4; run.style.width=(x-start+1)*4;
                    icon.Add(run);
                }
            return icon;
        }
    }
}
