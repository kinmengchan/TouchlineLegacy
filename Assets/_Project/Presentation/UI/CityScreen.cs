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
        bool club;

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

        static Image Portrait(CityPerson p)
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

        void Browse()
        {
            Clear();
            var hero = new Image { image = Resources.Load<Texture2D>("Glasswater/City"), scaleMode = ScaleMode.ScaleAndCrop };
            hero.AddToClassList("city-hero");
            content.Add(hero);
            Text(content,career==null ? "GLASSWATER    /    STORY PREVIEW    •    AGE 25" : $"ONE EVENING    /    AGE {PlayerAge}","city-meta");
            Text(content,"AFTER HOURS","city-title");
            var tabs = new VisualElement();
            tabs.AddToClassList("city-tabs");
            content.Add(tabs);
            Button(tabs,"People","Around town",() => { club=false; Browse(); }).EnableInClassList("active",!club);
            Button(tabs,"Football","Football circle",() => { club=true; Browse(); }).EnableInClassList("active",club);
            foreach (var p in pack.people)
            {
                bool football = p.atlas == "Squad" || p.atlas == "Staff";
                if (football != club) continue;
                var s = session.Find(p.id);
                var row = Button(content,"Meet-"+p.id,"",() => Story(p));
                row.AddToClassList("city-row");
                row.Add(Portrait(p));
                var details = new VisualElement { pickingMode = PickingMode.Ignore };
                row.Add(details);
                Text(details,p.name+"   /   "+p.age,"city-name");
                Text(details,p.job+"   ·   "+p.place,"city-job");
                Text(details,s.Relationship(pack.rules).ToUpperInvariant(),"city-tag");
            }
        }

        void Story(CityPerson p)
        {
            Clear();
            var s = session.Find(p.id);
            int revision = session.revision;
            int slot=career?.week.slot ?? -1;
            var rules = pack.rules;
            Button(content,"Directory","<   Glasswater",Browse).AddToClassList("city-back");
            var photo = Portrait(p);
            photo.AddToClassList("city-photo");
            content.Add(photo);
            Text(content,p.place.ToUpperInvariant()+"    /    "+p.job+" · "+p.age,"city-meta");
            Text(content,p.name,"city-title");
            Text(content,s.Relationship(rules)+"    ·    Bond "+s.Bond(rules)+"    ·    Rivalry "+s.Rivalry(rules),"city-tag");
            if (club) Text(content,"Trust "+s.Trust(rules)+"    /    Chemistry "+s.Chemistry(rules),"city-job");

            void Option(string title, Connection choice)
            {
                if (!s.CanChoose(p,PlayerAge,session.Single,choice)) return;
                Button(content,choice.ToString(),title,() =>
                {
                    if(career!=null)
                    {
                        if(!career.week.Meet(slot,p,revision,choice)) return;
                        career.Store();
                        page.RemoveFromHierarchy(); exit();
                        return;
                    }
                    if (!session.Commit(p,PlayerAge,revision,choice)) return;
                    PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(session));
                    PlayerPrefs.Save();
                    Story(p);
                }).AddToClassList("city-choice");
            }
            void Beat(string text) => Text(content,text,"city-beat");
            string first = p.name.Split(' ')[0];
            if (s.Complete)
            {
                if (s.Married) Beat("You both say yes. A year after the wedding, "+first+" is still the first person you look for after the whistle.\n\n"+p.ending);
                else if (s.Together) Beat("You agree to keep dating at your own pace. "+first+" pins your next free weekend to the calendar.");
                else if (s.decisions[3] == Connection.Part) Beat("You agree to stay friends. The next time you meet, neither of you has to pretend.");
                else if (s.Rivalry(rules)>0) Beat(first+" has circled the next rematch on the calendar. The loser buys dinner.");
                else Beat(first+" saves a seat for you next Saturday. The two of you have a new tradition.");
                Text(content,"END OF THIS STORY","city-meta");
                Button(content,"ContinueCity","Meet someone else",Browse);
                if(career!=null) return;
                Button(content,"ReplayCity","Replay this story",() =>
                {
                    Button(content,"ConfirmReplay","Reset only this preview relationship?",() =>
                    {
                        session.stories = Array.FindAll(session.stories,a => a.person != p.id);
                        session.revision++;
                        PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(session));
                        PlayerPrefs.Save();
                        Story(p);
                    });
                    scroll.schedule.Execute(() => scroll.ScrollTo(content.Q<Button>("ConfirmReplay"))).StartingIn(50);
                });
                return;
            }
            switch (s.Stage)
            {
                case 0:
                    Beat(p.opening);
                    Option(p.first,Connection.Cooperate);
                    Option(p.second,Connection.Meet);
                    break;
                case 1:
                    Beat((s.decisions[0] == Connection.Cooperate ? p.one : p.two)+"\n\n"+p.outing);
                    if (p.romance && session.Single && PlayerAge>=18 && p.age>=18)
                    {
                        Beat("“I'd like this to be a date, if you would too.”");
                        Option("Yes, let's make it a date",Connection.Date);
                    }
                    Option("Spend time as friends",Connection.Friends);
                    Option("Make it a friendly competition",Connection.Challenge);
                    break;
                case 2:
                    Beat(career==null ? "Three months later\n\n"+p.plan : p.plan);
                    Option(p.promise,Connection.Cooperate);
                    Option(p.alternative,Connection.Meet);
                    break;
                case 3:
                    Beat(s.decisions[2] == Connection.Cooperate ? p.kept : p.changed);
                    if (s.Dating)
                    {
                        Beat("After months of dates, "+first+" asks, “Can we call this a relationship?”");
                        Option("Yes, let's be a couple",Connection.Couple);
                        Option("I'd rather stay friends",Connection.Part);
                    }
                    else
                    {
                        if (s.Rivalry(rules)>0) Beat(first+" offers a truce before the next challenge.");
                        Option("Call a truce",Connection.Resolve);
                        Option("Keep the rivalry going",Connection.Challenge);
                        Option("Meet again as friends",Connection.Friends);
                    }
                    break;
                case 4:
                    Beat((career==null ? "Two seasons later\n\n" : "")+p.future+"\n\n“You know, I'd love to marry you. How do you feel?”");
                    Option("Plan our wedding together",Connection.Marry);
                    Option("Stay together without marrying",Connection.Wait);
                    break;
            }
        }
    }
}
