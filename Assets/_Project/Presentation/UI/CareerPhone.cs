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
            if(w.Matchday)
                items.Add(("Fixture","MATCHDAY    /    "+(w.International ? w.national.Title : ClubName(w.Opponent)),()=>OpenMap(District.Stadium,true)));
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
            void Close()
            {
                phone.RemoveFromHierarchy();
                foreach(var child in page.Children()) child.SetEnabled(true);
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
            back.clicked+=()=>Show("Home");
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
                content.Clear(); list.scrollOffset=Vector2.zero;
                back.style.visibility=app=="Home" ? Visibility.Hidden : Visibility.Visible;
                Note($"SEASON {w.Season:00}    /    WEEK {w.Week:00}    ·    {Times[w.Period].ToUpperInvariant()}","phone-meta");
                Note(app=="Home" ? Days[w.Day] : app,"phone-title");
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
                else if(app=="News")
                {
                    Note(Country(w.national.country).leagues[w.division].ToUpperInvariant(),"phone-meta");
                    if(w.Round>0)
                    {
                        int top=w.Standings()[0];
                        Note($"{ClubName(top)} top the table with {w.points[top]} points after {w.Round} games.");
                    }
                    if(!string.IsNullOrEmpty(w.result)) Note(w.result);
                    Card("League",w.Team(0)+(w.Away ? " travel to " : " host ")+ClubName(w.Opponent),()=>Go(League,"Table"));
                    if(!string.IsNullOrEmpty(w.lastSeason)) Note(w.lastSeason);
                    if(!string.IsNullOrEmpty(w.national.verdict)) Note(w.national.verdict);
                    Card("World",w.national.Title+"   /   World football",()=>Go(World,"WorldFootball"));
                }
                else if(app=="Club")
                {
                    Note(w.Team(0),"phone-meta");
                    Note(w.Reserve ? w.RecallHint : $"Coach trust   {w.trust}     ·     Chemistry   {w.chemistry}");
                    if(!string.IsNullOrEmpty(w.clubNote)) Note(w.clubNote);
                    if(!string.IsNullOrEmpty(w.contractNote)) Note(w.contractNote);
                    if(w.Window && !w.OpenTraining) Card("Offers","Compare offers",()=>Go(Contracts));
                    Card("Schedule","Today’s schedule",()=>Go(()=>Draw()));
                    Card("Training","Training ground",()=>Go(()=>OpenMap(District.Ground,true),"CityMap"));
                }
                else if(app=="People")
                {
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
                    Card("Budget","Home and travel budget",()=>Go(Budget));
                    for(int i=w.ledger.Count-1;i>=0;i--) Note(w.ledger[i]);
                }
                else if(app=="Player")
                {
                    Note($"LEVEL {w.Level}     /     OVR {w.Overall}     /     REP {w.Reputation}","phone-meta");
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
