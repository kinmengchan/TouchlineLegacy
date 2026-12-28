using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed class CityScreen
    {
        const string SaveKey = "Touchline.AfterHours.Preview.v1";
        readonly AcademySave career;
        int PlayerAge => career?.week.Age ?? 25;
        readonly CityPack pack;
        readonly CitySession session;
        readonly VisualElement page = new() { name = "City" };
        readonly Action exit;
        readonly ScrollView scroll = new(ScrollViewMode.Vertical);
        readonly VisualElement content = new();
        CityEvening evening;

        internal static CitySession ReadSession() => PlayerPrefs.HasKey(SaveKey)
            ? JsonUtility.FromJson<CitySession>(PlayerPrefs.GetString(SaveKey)) : new CitySession();

        public CityScreen(VisualElement root, Action exit,AcademySave career=null)
        {
            this.exit = exit;
            pack = JsonUtility.FromJson<CityPack>(Resources.Load<TextAsset>("Glasswater/AfterHours").text);
            this.career=career;
            session = career?.week.city ?? ReadSession();
            page.style.width = Length.Percent(100);
            page.style.flexGrow = 1;
            page.style.height = Length.Percent(100);
            page.AddToClassList("city");
            root.Add(page);
            scroll.style.flexGrow = 1;
            scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            page.Add(scroll);
            content.AddToClassList("city-content");
            scroll.Add(content);
            var back = Button(page,"ExitCity",career==null ? "<   Main menu" : "<   Back to the week",() => { page.RemoveFromHierarchy(); exit(); });
            back.AddToClassList("city-exit");
            Browse();
        }

        static Label Text(VisualElement parent, string title, string style)
        {
            var label = new Label(title) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(style);
            parent.Add(label);
            return label;
        }

        static Button Button(VisualElement parent, string id, string title, Action click)
        {
            var b = new Button(click) { text = title, name = id };
            parent.Add(b);
            return b;
        }

        internal static Image Portrait(CityPerson p)
        {
            int columns = p.atlas == "Central" || p.atlas == "West" ? 3 : 2;
            float w = 1f / columns, h = columns == 3 ? 1 : .5f;
            return new Image
            {
                image = Resources.Load<Texture2D>("Glasswater/"+p.atlas),
                uv = new Rect(p.tile%columns*w+.003f,1-(p.tile/columns+1)*h+.003f,w-.006f,h-.006f),
                scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore
            };
        }

        void Clear()
        {
            content.Clear();
            scroll.scrollOffset = Vector2.zero;
        }

        void Save()
        {
            if(career!=null) { career.Store(); return; }
            PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(session));
            PlayerPrefs.Save();
        }

        void Close() { page.RemoveFromHierarchy(); exit(); }

        void Browse()
        {
            Clear();
            evening=new CityEvening(pack,session,career?.week);
            var hero=evening.person!=null ? VenueArt.Scene(GlasswaterGuide.Locate(evening.person.place),career?.week.apartment==true,2) :
                new Image { image=Resources.Load<Texture2D>("Glasswater/City"),scaleMode=ScaleMode.ScaleAndCrop };
            hero.AddToClassList("city-hero"); content.Add(hero);
            Text(content,career==null ? $"GLASSWATER    /    PREVIEW NIGHT {evening.Night:00}" :
                $"GLASSWATER    /    WEEK {career.week.Week}    ·    EVENING","city-meta");
            Text(content,"AFTER HOURS","city-title");
            var person=evening.person;
            if(person!=null)
            {
                Text(content,person.place.ToUpperInvariant(),"city-tag");
                Text(content,evening.Title,"city-name");
                Text(content,evening.beat==CityBeat.Opening ? person.opening :
                    person.name+" has a little time tonight. Are you free?","city-beat");
                Button(content,"FollowEvent","See what happens   ›",Story).AddToClassList("active");
                Button(content,"DeclineEvent","Not tonight",()=>{
                    if(!evening.Decline()) return;
                    Save();
                    if(career!=null) Close(); else Browse();
                });
            }
            else Text(content,"A quiet evening in Glasswater. Take the night for yourself.","city-beat");
            if(career==null)
                Button(content,"NextNight","Next evening   ›",()=>{
                    session.previewDay++; session.revision++; Save(); Browse();
                });
            if(!string.IsNullOrEmpty(session.lastScene)) Text(content,session.lastScene,"city-job");
        }

        void Story()
        {
            Clear();
            var eventAtOpen=evening;
            var p=eventAtOpen.person;
            var s=eventAtOpen.Story;
            int slot=career?.week.slot ?? -1;
            Button(content,"Directory","‹    Tonight",Browse).AddToClassList("city-back");
            var photo=Portrait(p); photo.AddToClassList("city-photo"); content.Add(photo);
            Text(content,p.place.ToUpperInvariant()+"    /    "+p.job,"city-meta");
            Text(content,p.name,"city-title");
            Text(content,eventAtOpen.Title,"city-tag");
            void Option(string title,Connection choice)
            {
                if(!eventAtOpen.Allows(choice)) return;
                Button(content,choice.ToString(),title,()=>{
                    bool accepted=career!=null ?
                        career.week.Attend(pack,slot,p.id,eventAtOpen.revision,choice) :
                        eventAtOpen.Answer(p.id,eventAtOpen.revision,choice);
                    if(!accepted) return;
                    Save();
                    if(career!=null) Close(); else Browse();
                }).AddToClassList("city-choice");
            }
            void Beat(string text)=>Text(content,text,"city-beat");
            string first=p.name.Split(' ')[0];
            switch(eventAtOpen.beat)
            {
                case CityBeat.Opening:
                    Beat(p.opening);
                    Option(p.first,Connection.Cooperate);
                    Option(p.second,Connection.Meet);
                    break;
                case CityBeat.Outing:
                    Beat((s.decisions[0]==Connection.Cooperate ? p.one : p.two)+"\n\n"+p.outing);
                    Option("Stay a little longer and hear the rest",Connection.Friends);
                    Option("Make a friendly bet about the next match",Connection.Challenge);
                    break;
                case CityBeat.Plan:
                    Beat(p.plan);
                    Option(p.promise,Connection.Cooperate);
                    Option(p.alternative,Connection.Meet);
                    break;
                case CityBeat.Callback:
                    Beat(s.decisions[2]==Connection.Cooperate ? p.kept : p.changed);
                    if(s.Dating) goto case CityBeat.Couple;
                    Option("Call a truce over dinner",Connection.Resolve);
                    Option("Challenge "+first+" to a rematch",Connection.Challenge);
                    Option("Keep this as our weekly tradition",Connection.Friends);
                    break;
                case CityBeat.Invite:
                    Beat(p.invitation+"\n\n“I was hoping we could make it a date. Would you like that?”");
                    Option("I was hoping you’d ask",Connection.Date);
                    Option("I’d like to keep this a friendship",Connection.Friends);
                    break;
                case CityBeat.Dilemma:
                    Beat(p.dilemma);
                    Option("Put the phone away and listen",Connection.Cooperate);
                    Option("Talk it through on a long walk",Connection.Meet);
                    break;
                case CityBeat.Couple:
                    if(s.Chapters>1) Beat(s.personal[1]==Connection.Cooperate ?
                        "“You stayed and listened when I needed it.”" : "“I keep thinking about our walk.”");
                    Beat("“I’d like to call this a relationship. How do you feel?”");
                    Option("I want that too",Connection.Couple);
                    Option("I care about you as a friend",Connection.Part);
                    break;
                case CityBeat.Home:
                    Beat(p.memory);
                    Option("Make a day of it together",Connection.Cooperate);
                    Option("Invite the family over",Connection.Meet);
                    break;
                case CityBeat.Proposal:
                    Beat(p.future+"\n\n“Have you ever thought about getting married? I’d love that, if you would too.”");
                    Option("Let’s plan our wedding together",Connection.Marry);
                    Option("I’m happy together as we are",Connection.Wait);
                    break;
                case CityBeat.Reunion:
                    Beat(s.reunions>0 && s.reunions%2==1 ? p.tradition :
                        s.Married ? p.ending : s.Together ? p.memory :
                        s.Rivalry(pack.rules)>0 ? first+" wants another challenge. This time the loser buys dinner." :
                        p.reunion);
                    Option("Spend the evening together",Connection.Cooperate);
                    Option("Bring the others along",Connection.Meet);
                    break;
            }
        }
    }
}
