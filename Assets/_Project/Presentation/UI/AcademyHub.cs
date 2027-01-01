using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    [Serializable]
    internal sealed partial class AcademySave
    {
        public const string LegacyKey="Touchline.Academy.v1";
        public static bool Legacy;
        const string Selection="Touchline.Academy.ActiveSlot";
        public const int SlotCount=3;
        public static int Slot=1;
        public static string SlotKey(int slot)
        {
            if(slot<1 || slot>SlotCount) throw new ArgumentOutOfRangeException(nameof(slot));
            const string first="Touchline.Academy.Offers.v1";
            return slot==1 ? first : first+".slot"+slot;
        }
        public static string Key => Legacy ? LegacyKey : SlotKey(Slot);
        public static void RestoreSlot()
        {
            Slot=Mathf.Clamp(PlayerPrefs.GetInt(Selection,1),1,SlotCount);
            if(!PlayerPrefs.HasKey(SlotKey(Slot))) Slot=1;
        }
        public static void RememberSlot()
        {
            if(Legacy || !PlayerPrefs.HasKey(Key)) return;
            PlayerPrefs.SetInt(Selection,Slot);
            PlayerPrefs.Save();
        }
        [NonSerialized] string storageKey;
        public AcademyWeek week;
        public string fixture="";
        public CrowdProfile crowdV1,recordedCrowdV1,parentCrowdV1;
        public string recordedPlay,parentPlay,playLabel,parentLabel;
        public TechniqueFilm recordedMomentV1,farewellMomentV1;
        public bool showComparisonV1;
        public string farewellPlayV1;
        public bool passFarewellV1;
        public int playVersion,playGame;
        public PlayerIdentity identityV1,parentIdentityV1;
        public bool wardrobeV1;
        public MatchStyle recordedStyleV1,parentFilmStyleV1;
        public string lookV1,parentLookV1,recordedLookV1,parentFilmLookV1;
        public int recordedAge,parentFilmAge;
        public string Look => FootballerLook.Valid(lookV1) ? lookV1 : FootballerLook.ForPlayer(7);
        public static string Revisit;

        public void CaptureDecision(FullMatch match)
        {
            if(match.testimonialV1)
            {
                if(week.testimonialLiveV1 && match.pending && match.owner==FullMatch.User &&
                    !match.defending && !match.shotSelected && !match.delegated && !match.finished &&
                    string.IsNullOrEmpty(farewellPlayV1))
                {
                    farewellPlayV1=JsonUtility.ToJson(match);
                    farewellMomentV1=TechniqueFilm.BeginMoment(match);
                }
                return;
            }
            if(!week.Signed || !week.AwaitingReview || match.Practice || match.clubCup || match.knockout || !match.pending ||
                match.delegated || match.defending || match.owner!=FullMatch.User ||
                match.shotSelected || match.restart!=Restart.None || match.finished ||
                playGame==week.played+1) return;
            playVersion=1;
            playGame=week.played+1;
            recordedCrowdV1=crowdV1;
            recordedStyleV1=identityV1.style;
            recordedLookV1=Look; recordedAge=week.Age;
            recordedPlay=JsonUtility.ToJson(match);
            recordedMomentV1=TechniqueFilm.BeginMoment(match);
            playLabel=$"S{week.Season}   R{week.Round+1}   /   {match.Minute}′   ·   "+week.Team(week.Opponent);
        }
        public void RestoreFamilyMoment()
        {
            if(week.generation<=1 || week.FamilyTrial || playVersion!=1 || string.IsNullOrEmpty(parentPlay)) return;
            var snapshot=JsonUtility.FromJson<FullMatch>(parentPlay);
            if(snapshot?.squad?.Length>=22 && snapshot.owner==FullMatch.User && snapshot.pending)
                week.parentMomentV1=TechniqueFilm.BeginMoment(snapshot);
        }

        public static bool Launch,Return,Walkout;

        public static AcademySave Load(SquadSheet sheet) => Read(sheet,Key);
        public static AcademySave Read(SquadSheet sheet,string key)
        {
            if(!PlayerPrefs.HasKey(key))
                return new AcademySave { storageKey=key,week=new AcademyWeek { offerSeed=Guid.NewGuid().GetHashCode()|1, ratings=(int[])sheet.players[FullMatch.User].ratings.Clone() } };
            var save=JsonUtility.FromJson<AcademySave>(PlayerPrefs.GetString(key));
            if(save?.week==null || !save.week.Upgrade() || save.week.ratings?.Length!=sheet.labels.Length)
                throw new InvalidOperationException("Unsupported academy save");
            save.storageKey=key;
            save.week.coach??="";
            save.RememberResults();
            return save;
        }
        public void Store()
        {
            lookV1=Look;
            RecordMilestones();
            PlayerPrefs.SetString(storageKey,JsonUtility.ToJson(this));
            if(!Legacy && storageKey==Key) PlayerPrefs.SetInt(Selection,Slot);
            PlayerPrefs.Save();
        }
    }

    internal sealed partial class AcademyHub
    {
        static readonly string[] Days={"Monday","Tuesday","Wednesday","Thursday","Friday","Saturday","Sunday"};
        static readonly string[] Times={"Morning","Afternoon","Evening"};
        readonly VisualElement page=new(), body=new();
        readonly ScrollView scroll=new();
        readonly SquadSheet sheet=JsonUtility.FromJson<SquadSheet>(Resources.Load<TextAsset>("Glasswater/SquadRecords").text);
        readonly AcademyCatalogue catalogue=JsonUtility.FromJson<AcademyCatalogue>(
            Resources.Load<TextAsset>("Glasswater/Career").text);
        AcademySave save;
        readonly VisualElement dock=new(), header=new() { name="CareerHeader" };
        readonly VisualElement advanceBar=new() { name="AdvanceBar" };
        readonly Button exit;
        readonly CityPack cityPack=JsonUtility.FromJson<CityPack>(Resources.Load<TextAsset>("Glasswater/AfterHours").text);
        readonly Action openMatch;
        AcademyWeek Week => save.week;

        public AcademyHub(VisualElement root,Action openMatch,Action close,AcademySave loaded)
        {
            this.openMatch=openMatch;
            save=loaded;
            save.RestoreFamilyMoment();
            Week.EnableWorld(catalogue.worldPlayers);
            Week.EnableMarket(catalogue.market);
            Week.EnableRotation(catalogue.rotation);
            page.AddToClassList("city"); page.AddToClassList("academy");
            root.Add(page);
            scroll.verticalScrollerVisibility=ScrollerVisibility.Hidden;
            exit=new Button(()=>{page.RemoveFromHierarchy(); close();}) { name="ExitAcademy",text="‹   MAIN MENU" };
            exit.AddToClassList("academy-exit"); header.Add(exit); page.Add(header);
            page.Add(scroll);
            body.AddToClassList("city-content"); scroll.Add(body);
            advanceBar.style.display=DisplayStyle.None; page.Add(advanceBar);
            dock.AddToClassList("career-dock"); page.Add(dock);
            void Tab(string id,string name,Action open)
            {
                var button=new Button(()=>{CloseExplorer(); open(); SelectTab(id);}) {name=id,text=name};
                dock.Add(button);
            }
            InstallPhone();
            Tab("Today","TODAY",()=>Draw());
            Tab("ClubTab","CLUB",ClubHome);
            Tab("CityMap","CITY",()=>Explore());
            Tab("PlayerTab","PLAYER",Player);
            if(Week.Choosing && !PlayerPrefs.HasKey(AcademySave.Key))
            {
                SelectTab("Today");
                Identity(()=>Draw(),true);
                return;
            }
            Draw();
            if(save.showComparisonV1 && Week.CanCompare && !Week.hideComparisonV1)
            {
                save.showComparisonV1=false;
                save.Store();
                FamilyComparison();
            }
        }

        void ClubHome()
        {
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            var w=Week;
            Banner(ClubName(0),$"SEASON {w.Season}    /    WEEK {w.Week}",District.Stadium);
            if(w.Signed)
            {
                int rank=Array.IndexOf(w.Standings(),0)+1;
                Text(w.Round==0 ? "OPENING ROUND" : $"#{rank}   IN LEAGUE     /     {w.points[0]} PTS     /     {w.scored[0]-w.conceded[0]:+0;-0;0} GD","city-tag");
                NextFixture(w);
            }
            Option("Table","League, fixtures & cups    ›",League,true);
            if(w.Window && !w.OpenTraining)
                Option("ClubOffers",w.RivalLive ? BidDeadline(w) : "Transfer window   /   Compare offers    ›",Contracts);
            var links=HubLinks();
            if(w.Signed) HubLink(links,"ClubRoom","Dressing room","Squad & coach",SquadDesk);
            HubLink(links,"WorldFootball","World football","National team",World);
            HubLink(links,"Journal","My story","Match memories",Journal);
        }

        void SelectTab(string id)
        {
            if(id=="Table" || id=="WorldFootball" || id=="Journal") id="ClubTab";
            dock.style.display=Week.Choosing ? DisplayStyle.None : DisplayStyle.Flex;
            RefreshPhone();
            foreach(var button in dock.Children()) button.EnableInClassList("current",button.name==id);
        }

        void Banner(string title,string subtitle,District? venue=null,int lifestyleTile=-1)
        {
            var banner=new VisualElement();
            banner.AddToClassList("career-banner");
            body.Add(banner);
            var image=lifestyleTile>=0 ? LifestyleArt(lifestyleTile) : venue.HasValue ? HomeArt(venue.Value) :
                new Image {image=Resources.Load<Texture2D>("Glasswater/City"),scaleMode=ScaleMode.ScaleAndCrop};
            image.StretchToParentSize(); banner.Add(image);
            var badge=new Label(subtitle);
            badge.AddToClassList("career-badge"); banner.Add(badge);
            var label=new Label(title);
            label.AddToClassList("career-headline"); label.AddToClassList("academy-title"); banner.Add(label);
        }

        // The name is stable across promotion, so the badge follows its club.
        static VisualElement Crest(string club) => ClubStrip.Home(club).Badge();

        internal static void Versus(VisualElement parent,string home,string away,string context)
        {
            var match=new VisualElement(); match.AddToClassList("fixture-pair"); parent.Add(match);
            void Club(string name)
            {
                var team=new VisualElement(); team.AddToClassList("pair-club"); match.Add(team);
                team.Add(Crest(name));
                var label=new Label(name); label.AddToClassList("pair-name"); team.Add(label);
            }
            Club(home);
            var mid=new Label(context); mid.AddToClassList("pair-mid"); match.Add(mid);
            Club(away);
        }

        void Meters(VisualElement parent=null)
        {
            var row=new VisualElement(); row.AddToClassList("meter-row"); (parent??body).Add(row);
            void Meter(string label,int value,string style)
            {
                var meter=new VisualElement(); meter.AddToClassList("meter"); row.Add(meter);
                var title=new Label(label+"   "+value); meter.Add(title);
                var track=new VisualElement(); track.AddToClassList("track"); meter.Add(track);
                var fill=new VisualElement(); fill.AddToClassList(style); track.Add(fill);
                fill.style.width=Length.Percent(value);
            }
            Meter("ENERGY",Week.energy,"energy");
            Meter("FATIGUE",Week.fatigue,"fatigue");
            Meter("SHARP",Week.sharpness,"sharpness");
        }
        // Older reports store literal No. 7 in their generated prose.
        string CareerCopy(string text) => save.identityV1.style.ApplyNumber(text);
        void Text(string text,string style="city-job")
        {
            var label=new Label(CareerCopy(text));
            label.AddToClassList(style); body.Add(label);
        }
        Button Option(string id,string title,Action action,bool primary=false)
        {
            var b=new Button(action) { name=id,text=title,userData=action };
            b.EnableInClassList("active",primary);
            if(id.StartsWith("Story")) b.AddToClassList("story-choice");
            if(id.StartsWith("Offer")) b.AddToClassList("offer-choice");
            if(id.StartsWith("Session")) b.AddToClassList("training-choice");
            body.Add(b); return b;
        }
        void OpenLesson(int slot,int session,int skill=-1,bool mentor=false)
        {
            if(!string.IsNullOrEmpty(save.fixture) || AcademySave.Launch) return;
            var g=Week.BookLesson(slot,session,skill,mentor);
            if(g==null) return;
            save.fixture=JsonUtility.ToJson(g);
            save.Store();
            ResumeLesson();
        }

        void ResumeLesson()
        {
            if(AcademySave.Launch) return;
            AcademySave.Launch=true;
            openMatch();
        }

        void TrialPreview(int slot,int index,bool mentor=false)
        {
            var book=Week.skillBook;
            int session=TechniqueBook.Session[index];
            var activity=AcademyWeek.Sessions[session];
            Detail(mentor ? "MENTOR SESSION" : book.MirrorDue((Technique)index) ? "MIRRORED CHALLENGE" : "TECHNIQUE TRIAL");
            Banner(TechniqueBook.Names[index].ToUpperInvariant(),mentor ? $"{save.identityV1.style.Number:00}   /   ONE LIVE ATTEMPT" : $"{save.identityV1.style.Number:00}   /   TWO FROM THREE");
            DrawFilm(AcademyWeek.Demonstration((Technique)index));
            Text(mentor ? Week.MentorBrief((Technique)index) : TechniqueBook.Hint[index],"city-name");
            Text("Use the named technique on each attempt. "+(index<4 ?
                "Beat the defender and keep possession." : "Score before the keeper recovers."),"city-beat");
            Text($"One session   ·   −{activity.cost} energy   ·   +{activity.load} fatigue","city-tag");
            Text(mentor ? "Succeed once to open the regular trial. You can retry another day." : "You can pause and return to this attempt. Missing the target keeps the trial open for another booked session.");
            Option("ConfirmTrial",mentor ? "Train with mentor" : "Book trial",()=>OpenLesson(slot,session,index,mentor),true);
            Option("CancelTrial","Back to techniques",Locker);
        }

        void Locker()
        {
            Detail("TECHNIQUES");
            var w=Week;
            var book=w.skillBook;
            bool locked=!string.IsNullOrEmpty(save.fixture);
            Banner($"MATCH KIT   {book.Slots} / 3",locked ? "LOCKED UNTIL FULL TIME" : $"{save.identityV1.style.Number:00}   ·   RIGHT WING");
            var row=new VisualElement();
            row.AddToClassList("kit-row"); body.Add(row);
            int used=0;
            for(int i=0;i<TechniqueBook.Count;i++)
                if(book.Equipped((Technique)i))
                {
                    var chip=new Label(TechniqueBook.Names[i].ToUpperInvariant());
                    chip.AddToClassList("kit-filled"); row.Add(chip); used++;
                }
            for(int i=used;i<3;i++) row.Add(new Label($"0{i+1}   EMPTY"));
            Text("Win two of three live attempts. Use a learned move in three fixtures for Reliable, then six and a mirrored trial for Mastered.");
            if(w.films.Exists(w.CanStudy)) Option("ParentLesson","Family film   /   Choose one early trial",Family,true);
            if(!string.IsNullOrEmpty(book.feedback)) Text(book.feedback,"city-beat");
            for(int i=0;i<TechniqueBook.Count;i++)
            {
                int index=i,session=TechniqueBook.Session[i],slot=w.slot;
                var id=(Technique)i;
                bool on=book.Equipped(id);
                Text(TechniqueBook.Names[i].ToUpperInvariant()+"    /    "+book.Rank(id),"city-name");
                Text(TechniqueBook.Hint[i]);
                Option("Film"+i,"▷    Watch demonstration",()=>Watch(AcademyWeek.Demonstration(id),false));
                if(book.Has(id))
                {
                    Text($"Best trial   {book.best[i]}/3   ·   Successful fixtures   {book.Uses(id)}","city-meta");
                    Option("Equip"+i,on ? "Remove from kit" : book.Slots==3 ? "Kit full" : "Equip",()=>{
                        if(string.IsNullOrEmpty(save.fixture) && book.Toggle(id)) { save.Store(); Locker(); }
                    },on).SetEnabled(!locked && (on || book.Slots<3));
                    if(!book.MirrorDue(id)) continue;
                }
                var activity=AcademyWeek.Sessions[session];
                if(w.MentorAvailable(id))
                {
                    var story=Array.Find(catalogue.events,e=>e.id==TechniqueBook.MentorStory(id));
                    bool letter=w.MentorLetter(id);
                    Text(story.title+(letter ? "   /   Letter from your former mentor" : "   /   Mentor invitation"),"city-tag");
                    Option("Mentor"+i,letter ? "Read the letter   ›" : "Meet your mentor   ›",()=>TrialPreview(slot,index,true),true)
                        .SetEnabled(!locked && w.Available(session));
                }
                bool ready=book.Ready(id);
                string label=book.MirrorDue(id) ? "Mirrored challenge" : ready ? "Take trial" :
                    activity.name+"   "+book.sessions[session]+"/"+TechniqueBook.Required[i];
                if(!locked && w.Available(session))
                    Option("TrainMove"+i,label+"   ·   −"+activity.cost+" energy",()=>{
                        if(ready) TrialPreview(slot,index);
                        else Draw(session);
                    },ready);
                else Text(label+"   ·   Check a free afternoon","city-tag");
            }
        }

        void Fixture(bool simulate,bool shortShift=false)
        {
            if(!Week.Matchday || AcademySave.Launch) return;
            AcademySave.Walkout=!simulate && string.IsNullOrEmpty(save.fixture);
            if(string.IsNullOrEmpty(save.fixture))
            {
                var game=Week.Kickoff(simulate,catalogue.nations,shortShift);
                if(!game.knockout && !Week.Signed)
                {
                    game.usV1=ClubPlan.From(catalogue.clubs[0]);
                    game.themV1=ClubPlan.From(catalogue.clubs[Week.Opponent]);
                    for(int i=11;i<22;i++) game.squad[i].team=catalogue.clubs[Week.Opponent].name;
                }
                for(int i=0;i<sheet.players.Length;i++)
                {
                    if(i==FullMatch.User) continue;
                    var stats=sheet.players[i].ratings;
                    game.SetFallbackProfile(i+1,stats);
                }
                save.crowdV1=CrowdProfile.For(Week,game);
                save.fixture=JsonUtility.ToJson(game);
                save.Store();
            }
            AcademySave.Launch=true;
            openMatch();
        }
        void Detail(string heading)
        {
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            Option("WeekBack","‹    Today",()=>Draw());
            Text(heading,"academy-title");
        }
        Nation Country(string code) => Array.Find(catalogue.nations,n=>n.code==code);

        string ClubName(int i) => Week.Signed ? Week.Team(i) : catalogue.clubs[i].name;
        void SwitchCareer()
        {
            AcademySave.Legacy=!AcademySave.Legacy;
            save=AcademySave.Load(sheet);
            Week.EnableWorld(catalogue.worldPlayers);
            Week.EnableMarket(catalogue.market);
            Week.EnableRotation(catalogue.rotation);
            Draw();
        }
        void CareerSwitch()
        {
            if(PlayerPrefs.HasKey(AcademySave.LegacyKey))
                Option("SwitchCareer",AcademySave.Legacy ? "Nation career" : "Continue Glasswater save",SwitchCareer);
        }
        void Opening(string region=null)
        {
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            var w=Week;
            bool offers=region==null && !string.IsNullOrEmpty(w.offerCountry);
            Banner(offers ? "CHOOSE YOUR CLUB" : region==null ? "CHOOSE YOUR NATION" : region.ToUpperInvariant(),
                offers ? "03    CLUB OFFERS" : "02    ROAD TO THE FIRST TEAM");
            if(offers)
            {
                var country=Country(w.offerCountry);
                Text($"{country.name}    /    D{country.leagues.Length}    ·    {country.leagues[country.leagues.Length-1]}","city-tag");
                Text($"Age 16    /    Right wing    /    {country.Games(country.leagues.Length-1)} league games");
                for(int i=0;i<w.offers.Length;i++)
                {
                    string club=w.offers[i];
                    var offer=Option("Offer"+i,club,()=>{
                        body.Clear(); scroll.scrollOffset=Vector2.zero;
                        body.Add(Crest(club));
                        Text("ACADEMY    /    SIGNING","city-meta");
                        Text(club,"academy-title");
                        Text(save.identityV1.Summary(w),"city-tag");
                        Text(country.name+"   /   "+country.leagues[country.leagues.Length-1],"city-tag");
                        Text("This will be your first club. Your nation stays with you for this career. National selection depends on your overall and reputation.","city-beat");
                        Option("SignClub","Sign for "+club,()=>{
                            if(!w.Sign(catalogue.nations,country.code,club)) return;
                            w.JoinIntake();
                            w.preferredFootV1=w.PreferredFoot;
                            save.Store(); Draw();
                        },true);
                        Option("Compare","Review all three offers",()=>Opening());
                        AppearanceLink(()=>Opening());
                    });
                    offer.Add(Crest(club));
                }
                Option("ChangeCountry","Choose another nation",()=>Opening(""));
            }
            else if(string.IsNullOrEmpty(region))
            {
                Text("Choose your region. Three clubs will offer you a start in your nation’s lowest division.","city-beat");
                var regions=new VisualElement(); regions.AddToClassList("region-grid"); body.Add(regions);
                string last=null;
                foreach(var nation in catalogue.nations)
                {
                    string area=nation.region;
                    if(area==last) continue;
                    last=area;
                    int countries=Array.FindAll(catalogue.nations,x=>x.region==area).Length;
                    var card=Option("Start"+area,area.ToUpperInvariant(),()=>Opening(area));
                    var count=new Label($"{countries} nations   ›") {pickingMode=PickingMode.Ignore};
                    count.AddToClassList("region-count"); card.Add(count); regions.Add(card);
                }
                AppearanceLink(()=>Opening());
            }
            else
            {
                Option("Regions","‹   All regions",()=>Opening(""));
                foreach(var n in catalogue.nations)
                    if(n.region==region)
                        Option("Start"+n.code,n.name+"    /    D"+n.leagues.Length+"   ·   "+n.leagues[n.leagues.Length-1],()=>{
                            if(!w.Shortlist(n)) return;
                            save.Store(); Opening();
                        });
            }
            CareerSwitch();
        }

        void World()
        {
            var w=Week;
            SelectTab("ClubTab");
            LegacyHeader("Club",ClubHome);
            if(w.Registered) NationalPanel(w);
            else
            {
                Banner("World football","SELECT YOUR COUNTRY",District.Stadium);
                Text("National duty is optional. Regional cups and the World Pinnacle Cup alternate every two years.","city-beat");
            }
            Text("LEAGUES BY REGION","city-meta");
            string prior="";
            foreach(var nation in catalogue.nations)
            {
                string area=nation.region;
                if(area==prior) continue;
                prior=area;
                Option("Region"+area,area,()=>{
                    Detail(area);
                    Option("BackWorld","‹   World football",World);
                    foreach(var item in catalogue.nations)
                        if(item.region==area)
                            Option("Nation"+item.code,item.name+"    /    "+item.leagues.Length+" DIV",()=>Division(item,0));
                });
            }
        }

        void Division(Nation nation,int tier)
        {
            var w=Week;
            Detail(nation.name);
            Option("BackWorld","‹   World football",World);
            Text(nation.cup+"    /    "+new[]{"Developing","Established","Elite"}[nation.strength-1],"city-meta");
            if(!w.Registered && !w.Matchday)
                Option("Represent"+nation.code,"Represent "+nation.name,()=>{
                    Detail("NATIONAL TEAM");
                    Text(nation.name,"city-meta");
                    Text("This country stays with your player for the whole career. The coach chooses the squad before each tournament.","city-beat");
                    Text($"Regional cutoff   {NationalCareer.Required(nation.strength,false)}     /     World cutoff   {NationalCareer.Required(nation.strength,true)}");
                    Option("SignNation","Confirm   /   "+nation.name,()=>{
                        if(!w.Register(catalogue.nations,nation.code)) return;
                        save.Store(); World();
                    },true);
                    Option("CancelNation","Keep browsing",World);
                },true);
            for(int i=0;i<nation.leagues.Length;i++)
            {
                int index=i;
                Option("Tier"+i,$"D{i+1}    /    {nation.leagues[i]}",()=>Division(nation,index),tier==index);
            }
            var pyramid=new LeaguePyramid(nation,w.startYear+w.Season-1,w.Round,w);
            int count=pyramid.Count(tier);
            if(w.worldVersion==1)
                Option("CountrySquads","Scout "+nation.name,()=>{
                    var clubs=Array.ConvertAll(pyramid.table,t=>t.name);
                    ScoutLeague(pyramid.squads,clubs,()=>Division(nation,tier));
                });
            Text($"ROUND {pyramid.completed[tier]} OF {2*(count-1)}    /    GD    /    PTS","city-meta");
            for(int i=0;i<count;i++)
            {
                var t=pyramid.table[pyramid.Offset(tier)+i];
                Text($"{i+1}.   {t.name}     {t.goals-t.against:+0;-0;0}     {t.points} pts","city-job");
            }
            if(nation.leagues.Length>1) Text("At season end, the champions move up and the bottom club drops to the division below where available.","city-tag");
        }

        void League()
        {
            var w=Week;
            Detail($"SEASON {w.Season}    /    {w.Round} of {w.SeasonGames}");
            if(w.Signed) Text(Country(w.ClubCountry).leagues[w.division],"city-tag");
            if(w.lastSeason.Length>0) Text(w.lastSeason,"city-tag");
            Text("LEAGUE    /    GOAL DIFFERENCE    /    POINTS","city-meta");
            if(w.Signed)
            {
                Option("ClubCups","Club cups    /    Draws and results",Cups);
                Option("ScoutLeague","Scouting   /   Squads and transfers",()=>ScoutLeague(w.ActiveSquads,w.roster,League),true);
                var h=w.continuity.Find(w.ClubCountry);
                string club=w.Team(0);
                Text($"Coach since {w.ManagerSince(club,w.Year)}   /   Budget index {h?.Budget(club) ?? LeagueHistory.OpeningBudget}","city-tag");
                Text($"No. 9   /   Academy intake {LeagueHistory.Member(club,w.Year,9)}","city-tag");
                if(h!=null && h.champions.Count>0) Text("Last title   /   "+h.champions[h.champions.Count-1],"city-tag");
            }
            int place=1;
            foreach(int id in w.Standings())
            {
                Text($"{place++}.   {ClubName(id)}     {w.scored[id]-w.conceded[id]:+0;-0;0}     {w.points[id]} pts",
                    id==0 ? "city-tag" : "city-job");
            }
            Text("UPCOMING FIXTURES","city-meta");
            for(int r=w.Round;r<w.SeasonGames;r++)
                Text($"{r+1:00}   /   {(w.AwayAt(r) ? "AWAY" : "HOME")}   /   {ClubName(w.OpponentAt(r))}");
        }
        void FinalRun(AcademyWeek w)
        {
            if(w!=Week || AcademySave.Launch || !w.PassingShirt) return;
            if(w.testimonialLiveV1)
            {
                if(string.IsNullOrEmpty(save.fixture)) return;
            }
            else
            {
                if(!string.IsNullOrEmpty(save.fixture)) return;
                var game=w.StartFarewell(w.slot);
                if(game==null) return;
                for(int i=0;i<sheet.players.Length;i++)
                    if(i!=FullMatch.User) game.SetFallbackProfile(i+1,sheet.players[i].ratings);
                save.crowdV1=CrowdProfile.For(w,game);
                save.fixture=JsonUtility.ToJson(game);
                save.Store();
            }
            AcademySave.Walkout=false;
            ResumeLesson();
        }

        void CareerTribute(AcademyWeek w)
        {
            string legend=w.PassingShirt ? w.legendClubV1 : w.LegendClub(catalogue.familyLife);
            if(!string.IsNullOrEmpty(legend)) Text("CLUB LEGEND   /   "+legend,"city-tag");
            Figures(("League games",w.played-w.unusedGames),("Goals",w.goals),("Caps",w.national?.caps??0));
            Text($"League titles {w.honours.FindAll(h=>h.leagueTitle).Count}    ·    Golden Meridians {w.GoldenMeridians}    ·    International cups {w.national?.trophies??0}","city-meta");
            SeasonRecord best=null;
            foreach(var h in w.honours)
                if(h.games>0 && (best==null || h.goals>best.goals)) best=h;
            if(best!=null) Text($"Best scoring season   /   {best.year}   ·   {best.club}   ·   {best.goals} goals","city-beat");
        }

        void Summer()
        {
            var w=Week;
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            dock.style.display=DisplayStyle.None;
            if(w.testimonialLiveV1)
            {
                Banner("ONE LAST RUN",w.Team(0)+"   /   TESTIMONIAL",District.Stadium);
                Option("ResumeFarewell","Resume farewell match",()=>FinalRun(w),true);
                return;
            }
            if(w.continuity.digest.Count==0)
            {
                MilestoneStage(Milestone.Retirement,$"GEN {w.generation}    →    GEN {w.generation+1}",w.Age,save.retirementV1);
                if(w.FarewellAvailable)
                {
                    Text("87′   /   1–1   ·   Your midfielder turns. The stand calls for one last run.","city-beat");
                    Option("PlayFarewell","Play the testimonial",()=>FinalRun(w),true);
                    Text("Optional exhibition. Continue below to skip. Career statistics are final.","city-meta");
                }
                if(!string.IsNullOrEmpty(w.testimonialResultV1))
                    Text("FINAL WHISTLE   /   "+w.testimonialResultV1,"city-tag");
                CareerTribute(w);
                Text(w.childYear==0 ? "The flags come down. You fold the shirt and take it home. One day someone else will pull it on." :
                    w.Year-w.childYear<5 ? "You fold the shirt into a box. On the lid you write the year your child was born. "+w.childYear+"." :
                    "Your child waits by the tunnel. “Do I have to play like you?” You shake your head. “Show me what you see.”","city-beat");
                if(w.homeLife.otherYear>0)
                    Text($"Next player born {w.childYear}   ·   Sibling born {w.homeLife.otherYear} stays in the family story.","city-meta");
                if(!string.IsNullOrEmpty(save.farewellPlayV1))
                {
                    bool final=save.passFarewellV1 || string.IsNullOrEmpty(save.recordedPlay);
                    Text(final ? "Family film   /   Your last match" : "Family film   /   "+save.playLabel,"city-tag");
                    if(!string.IsNullOrEmpty(save.recordedPlay))
                        Option("ChooseFilm",final ? "Keep the earlier film" : "Pass down the final move",()=>{
                            if(Week!=w || w.continuity.digest.Count!=0) return;
                            save.passFarewellV1=!final; save.Store(); Summer();
                        });
                }
            }
            else Banner("PASS THE SHIRT",$"GEN {w.generation}    →    GEN {w.generation+1}");
            int year=w.continuity.checkpoint;
            Text($"{year}    /    "+(year==w.NextYear ? "ACADEMY INTAKE" : "SUMMER BREAK"),"academy-title");
            if(year<w.NextYear)
            {
                Text($"Your successor starts in {w.NextYear}. Each summer saves automatically.");
                void Advance(bool all)
                {
                    if(save.week!=w || year!=w.continuity.checkpoint) return;
                    do
                    {
                        if(!w.AdvanceHandover(w.continuity.checkpoint)) break;
                        save.Store();
                    } while(all);
                    Summer();
                }
                Option("NextSummer","Play out "+year,()=>Advance(false),true);
                if(year+1<w.NextYear) Option("AllSummers","Skip to "+w.NextYear,()=>Advance(true));
            }
            else
            {
                Text("Age 16    ·    A new squad and a fresh start");
                Option("Intake","Choose your nation",()=>{
                    if(save.week!=w) return;
                    var next=w.Successor(w.slot,sheet.players[FullMatch.User].ratings);
                    if(next==null) return;
                    save.parentIdentityV1=save.identityV1;
                    save.identityV1=default; save.wardrobeV1=false;
                    if(!string.IsNullOrEmpty(save.farewellPlayV1) && (save.passFarewellV1 || string.IsNullOrEmpty(save.recordedPlay)))
                    {
                        save.recordedPlay=save.farewellPlayV1;
                        save.recordedMomentV1=save.farewellMomentV1;
                        save.recordedCrowdV1=save.crowdV1;
                        save.recordedStyleV1=save.identityV1.style;
                        save.recordedLookV1=save.Look;
                        save.recordedAge=w.Age;
                        save.playVersion=1;
                        save.playLabel="Final move   /   "+w.testimonialResultV1;
                    }
                    next.parentMomentV1=save.recordedMomentV1;
                    save.recordedMomentV1=save.farewellMomentV1=null;
                    save.passFarewellV1=false; save.farewellPlayV1=null;
                    save.parentCrowdV1=save.recordedCrowdV1;
                    save.crowdV1=save.recordedCrowdV1=default;
                    save.parentFilmStyleV1=save.recordedStyleV1;
                    save.recordedStyleV1=default;
                    save.parentLookV1=save.Look;
                    save.parentFilmLookV1=save.recordedLookV1 ?? save.parentLookV1;
                    save.parentFilmAge=save.recordedAge;
                    save.recordedLookV1=null; save.recordedAge=0;
                    save.lookV1=FootballerLook.Original;
                    save.parentPlay=save.recordedPlay; save.parentLabel=save.playLabel;
                    save.recordedPlay=save.playLabel=null; save.playGame=0;
                    next.EnableRotation(catalogue.rotation);
                    save.PassShirt(next); save.RestoreFamilyMoment(); save.Store(); Draw();
                },true);
            }
            Digest(w);
        }

        void Digest(AcademyWeek w)
        {
            var rows=w.continuity.digest;
            if(rows.Count==0) return;
            Text("THE YEARS BETWEEN","city-name");
            Text("Year   /   Champions   /   Former club division","city-tag");
            for(int i=rows.Count-1;i>=0;i--) Text(rows[i],"city-job");
        }

        void Family()
        {
            var w=Week;
            int slot=w.slot;
            LegacyHeader("Today",()=>Draw());
            Banner("My family",$"GENERATION {w.generation}    /    {w.Year}",District.Home);
            Figures(("Age",w.Age),("Family bond",w.family),("Retired",w.generation-1));
            if(!string.IsNullOrEmpty(save.parentIdentityV1.display))
                Text("Previous generation    /    "+save.parentIdentityV1.display,"city-tag");
            if(save.familyPrizesV1?.Count>0)
                Option("FamilyPrizes","Relive family milestones   ›",()=>FamilyCeremony(save.familyPrizesV1.Count-1));
            FamilyLinks(w);
            if(w.films.Count>0)
            {
                Text("FAMILY FILM ROOM","city-name");
                if(w.films.Exists(w.CanStudy))
                {
                    Text("Study one move from your parent in season one, or train independently. Both paths keep the footage.");
                    Option("IndependentTraining","Train independently",()=>{
                        Detail("YOUR OWN ROUTE");
                        Text("Give up early family trial access this season. The films stay available.");
                        Option("ConfirmIndependent","Choose independent training",()=>{
                            if(w.TrainIndependently()) save.Store();
                            Family();
                        },true);
                        Option("CancelIndependent","Back",Family);
                    });
                }
                foreach(var film in w.films)
                    Option("Archive"+film.generation+"-"+(int)film.move,
                        $"G{film.generation}   ·   {film.year}   /   "+TechniqueBook.Names[(int)film.move],()=>Watch(film,true),w.CanStudy(film));
            }
            if(w.Age<18) Text("Family planning opens at 18. No relationship is required.");
            else if(w.childYear==0)
            {
                if(w.Period==2)
                {
                    void Plan(bool adopt)
                    {
                        Detail(adopt ? "ADOPTION" : "START A FAMILY");
                        Text("Welcome a child this evening. Both paths offer the same future academy opportunities.","city-beat");
                        Option("FamilyConfirm","Confirm this family milestone",()=>{
                            if(!w.PlanFamily(slot,adopt)) return;
                            save.Store(); Draw();
                        },true);
                    }
                    Option("Adopt","Explore adoption",()=>Plan(true));
                    Option("Child","Explore having a child",()=>Plan(false));
                }
                else Text("Return in the evening to plan a family.");
            }
            else Children(w);
            if(w.Age>=18 && w.Day==6)
                Option("Retire","Preview retirement",()=>{
                    LegacyHeader("My family",Family);
                    Banner("Pass the shirt",$"GENERATION {w.generation}    →    {w.generation+1}",District.Home);
                    Figures(("Retire at",w.Age),("Intake",w.NextYear),("Start at",16));
                    Text("Choose your next player’s look at intake. Family resemblance is optional.","city-tag");
                    Text(w.childYear==0 ? "A family epilogue establishes your successor." : "Your child enters the academy.");
                    CareerTribute(w);
                    if(w.Signed) Text(w.Resting || w.ReturnDue ? "Recovery first. Retiring now skips the testimonial." :
                        "After confirming, play the final minutes of a testimonial or go straight to the family handover.","city-meta");
                    int selectedYear=w.childYear;
                    if(w.homeLife.otherYear>0)
                    {
                        Text($"You’ll play as the child born in {selectedYear}. Their sibling, born in {w.homeLife.otherYear}, stays non-playable.","city-meta");
                        Option("ReviewSuccessor","Change successor",Family);
                    }
                    if(w.homeLife.visits>=catalogue.familyLife.mentorVisits)
                        Text("Your successor can join you for one private film review in season one.","city-tag");
                    if(w.films.Exists(f=>f.generation==w.generation))
                        Text("Your successor can study one signature move in the first season. Trial results and mastery start fresh.","city-tag");
                    Text("An independent start. Keep your family record and story collection. Ratings, contacts, money and training start fresh. Follow each summer or skip to the academy intake.","city-beat");
                    Text($"STORIES    /    {w.journal.Count} OF 40","city-meta");
                    Option("ReviewStories","Review unfinished stories",StoryRoutes);
                    if(w.CanCatchUp) Option("DelayRetirement","Stay one week for unfinished stories",()=>{
                        if(!w.DelayRetirement(slot)) return;
                        save.Store(); StoryRoutes();
                    });
                    Option("Handover","Retire and begin generation "+(w.generation+1),()=>{
                        if(save.week!=w || !string.IsNullOrEmpty(save.fixture) || w.PassingShirt || selectedYear!=w.childYear) return;
                        string before=JsonUtility.ToJson(save);
                        if(!w.BeginHandover(slot,catalogue.familyLife)) return;
                        PlayerPrefs.SetString(AcademySave.Key+".beforeHandover",before);
                        PlayerPrefs.Save();
                        save.Store(); Draw();
                    },true);
                });
            else if(w.Age>=18) Text("Review retirement on Sundays.");
            Digest(w);
            foreach(var entry in w.archive) Text(entry,"city-tag");
        }

        void Contracts()
        {
            var w=Week;
            int season=w.Season;
            MarketHeader(w.Midseason ? "Pre-contracts" : "Transfer window",
                $"SEASON {(w.Midseason ? season+1 : season)}   /   {w.WindowSlots} PERIODS LEFT");
            if(w.ScoutBacked) Text(w.division>0 ? "Scout backing opens a transfer one tier up." : "Scout backing adds 5 weekly credits to the D1 transfer offer.","city-tag");
            if(w.RenewalExtra>0) Text($"Kept promises   ·   +{w.RenewalExtra} weekly credits on renewal","city-tag");
            TransferBrief(w);
            Text("OFFERS   /   WEEKLY PAY & EXPECTED MINUTES","city-meta");
            var choices=w.Choices();
            for(int position=0;position<choices.Length;position++)
            {
                int i=choices.Length==4 ? (position+3)%4 : position;
                int choice=i;
                var d=choices[i];
                DealCard("Contract"+i,d,d.title,Country(w.ClubCountry).leagues[d.tier],()=>{
                    Detail(d.title.ToUpperInvariant());
                    Banner(d.club,$"SEASON {(w.Midseason ? season+1 : season)}   /   RIGHT WING",District.Ground);
                    Terms(d);
                    Text("One season. The coach reviews minutes after four games. Fitness limits still apply.");
                    if(d.fee>0) Text($"Club fee   /   {d.fee} CR   ·   Buyer funds {w.TransferFunds(w.ClubCountry,d.club)} CR");
                    Text($"Weekly bonus   +{d.bonus}   /   Budget limit   +{d.room}","city-tag");
                    Text($"Coach focus   /   {AcademyWeek.Sessions[d.drill].name}");
                    Text(d.reps>0 ? $"Keep {d.reps} rehearsals with the same striker." : "Build a partnership with your number nine.");
                    if(w.Midseason) Text("You stay here until the final whistle. A failed registration reopens your options.","city-beat");
                    Text(d.loan ? "Return to "+w.Team(0)+" at season end." : "This closes the current offer window.");
                    if(choice==3) Text(BidDeadline(w),"city-tag");
                    if(w.ManagerAnswered && w.saga.loyal && choice==1)
                        Text($"Breaking your word costs {w.saga.terms.brokenTrust} trust with your old coach if the transfer goes through.","city-tag");
                    Negotiate(w,d,choice);
                    Option("AcceptDeal",w.CanFund(d) ? "Sign agreement" : "Buyer cannot fund this fee",()=>{
                        if(!w.AcceptDeal(season,choice)) return;
                        save.Store(); Draw();
                    },true).SetEnabled(w.CanFund(d));
                    Option("CompareDeals","Compare offers",Contracts);
                },choice==3);
            }
            if(!w.Midseason && w.Age>=w.marketRules.minimumAge)
                Option("OverseasOffers",w.DeadlineDay ? "Deadline day   /   Late offers" : "Compare overseas offers",InternationalMarket,true);
            if(w.Homecoming()!=null) Option("ReviewHomecoming","Your first club   /   Review offer",ClubStory,true);
            Option("OfferAgent",w.CounterUsed ? "Negotiated   /   "+w.agent.club : "Ask your agent for advice",AgentDesk);
            Text(w.Midseason ? "Finish the season here. Your move depends on the final division and wage budget." :
                "Stay on base pay or sign for one season. Minutes depend on fitness and form.");
        }

        string Callback(AcademyCatalogue.Story e)
        {
            if(e.callbackFrom==null) return "";
            string id=Array.Find(e.callbackFrom,Week.journal.Contains);
            if(id==null) return "";
            return id switch
            {
                "court2"=>"The organiser still talks about your wall pass at the final.",
                "court3"=>"The scout sent a clip of the fullback you beat at the showcase.",
                "press2"=>"Your public interview is playing on the dressing-room TV.",
                "press3"=>"The captain remembers that you kept the footage in the room.",
                "film2"=>"Your family brought the only copy of the reel.",
                "film3"=>"A supporter from the screening brought a second angle.",
                "partner2"=>"Your striker points to the near post. You both know the signal.",
                "partner3"=>"Your striker waits for the delayed cutback you rehearsed.",
                "rail2"=>"The trialist kept the ticket from the journey you shared.",
                "rail3"=>"The captain remembers your call from the station.",
                "shirt2"=>"In the stands a child wears the number you dedicated to the old team.",
                "shirt3"=>"The youth group has adopted your new shirt number.",
                "move2"=>"A rival scout recognises you from the private trial.",
                "move3"=>"The young fullback still uses the advice you gave during the rebuild.",
                "home2"=>"Someone has set an extra place beside you at the family table.",
                "home3"=>"The family has gathered around your video lesson.",
                _=>""
            };
        }

        void Dialogue(string line,bool mine=false)
        {
            var bubble=ProfileText(body,line,"speech");
            bubble.EnableInClassList("mine",mine);
        }

        void ChoiceCard(Button action,string goal,string effect)
        {
            var panel=new VisualElement();
            panel.AddToClassList("decision-panel");
            body.Add(panel);
            ProfileText(panel,goal,"decision-goal");
            if(!string.IsNullOrEmpty(effect)) ProfileText(panel,effect,"decision-effect");
            panel.Add(action);
        }

        static bool ShowMoment(AcademyWeek w,CareerMoment offer) =>
            offer!=null && (w.Period!=2 || AcademyWeek.IsArc(offer.id));

        void TurningPoint(CareerMoment offer)
        {
            var w=Week;
            int slot=w.slot;
            bool arc=AcademyWeek.IsArc(offer.id);
            string start=arc ? AcademyWeek.ArcStart(offer.id) : "";
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            Option("WeekBack","‹    Today",()=>Draw());
            string chapter=!arc ? "TURNING POINT" : start==offer.id ? "CAREER STORY   ·   1 OF 2" : "CAREER STORY   ·   2 OF 2";
            var venue=arc ? StoryVenue(start) : District.Stadium;
            Conversation(offer.title,chapter,venue,OutfitAt(venue),
                start=="arc.home" ? Reaction.Troubled : Reaction.Determined);
            Text($"Season {w.Season}   ·   {w.Team(0)}","city-job");
            Text(offer.why,"city-tag");
            string context=offer.id=="arc.home" ? ContactName(w.crises.home)+"   /   Missed evening" : w.MomentContext(offer.id);
            if(context.Length>0) Text(context,"city-meta");
            Text(offer.story,"city-beat");
            if(arc && start==offer.id) Text("Next season remembers your result.","city-tag");
            Text("Two league games. Missing the target costs 1 trust and "+AcademyWeek.BrokenWord+" morale.");
            for(int i=0;i<offer.routes.Length;i++)
            {
                int choice=i;
                var route=offer.routes[i];
                string goal=$"{route.target} {route.Unit}"+(route.cost>0 ? $"   ·   {route.cost} CR upfront" : "");
                var action=Option("Pledge"+i,route.choice,()=>{
                    if(Week!=w || !w.Decide(catalogue.Moments,slot,offer.id,choice)) return;
                    save.Store(); Draw();
                });
                action.SetEnabled(w.credits>=route.cost);
                ChoiceCard(action,goal,route.Reward+(w.credits<route.cost ? "   ·   Not enough credits" : ""));
            }
            Option("DeclinePledge","Pass for now   ·   No penalty",()=>{
                if(Week!=w || !w.Decide(catalogue.Moments,slot,offer.id,-1)) return;
                save.Store(); Draw();
            });
        }

        void CommitmentStatus()
        {
            var w=Week;
            if(!w.HasPledge) return;
            Text("COMMITMENT    /    "+w.pledgeTitle.ToUpperInvariant(),"city-meta");
            if(!string.IsNullOrEmpty(w.pledgeContext)) Text(w.pledgeContext,"city-tag");
            Text($"{w.progress}/{w.pledge.target} {w.pledge.Unit}    ·    {w.GamesLeft} league game{(w.GamesLeft==1 ? "" : "s")} left","city-name");
            Text(w.progress>=w.pledge.target ? "Target met. Reward after your next league game." : w.pledge.choice,"city-tag");
        }

        void ClubVisit(AcademyWeek w,int slot,ClubInvitation invite)
        {
            Detail("THIS WEEK AT THE CLUB");
            Conversation(invite.title,invite.speaker+"   /   "+w.Team(0),District.Ground,
                Attire.Training,Reaction.Listening,guest:invite.speaker=="No. 9" ? SquadSpeaker(9) : ManagerSpeaker(),
                scene:FootballScene.Training);
            Text(invite.history,"city-meta");
            Text(invite.line,"city-beat");
            Text("One free afternoon this week. Counts as normal training.","city-tag");
            void Respond(int drill)
            {
                if(save.week!=w || !string.IsNullOrEmpty(save.fixture) || !w.AnswerClub(slot,invite.contact,drill)) return;
                save.Store(); Draw();
            }
            foreach(int id in new[]{invite.first,invite.second})
            {
                var activity=AcademyWeek.Sessions[id];
                Option("ClubDrill"+id,activity.name+"   /   −"+activity.cost+" energy",()=>Respond(id),true)
                    .SetEnabled(w.Period==1 && w.Available(id));
            }
            if(w.Period!=1) Text("Come back in the afternoon.");
            else if(!w.Available(invite.first) && !w.Available(invite.second)) Text("Recover before training together.");
            Option("SkipClub","Pass this week",()=>Respond(0));
        }

        void TeamConversation(TeamTalk talk)
        {
            var w=Week;
            int slot=w.slot;
            var person=Array.Find(cityPack.people,p=>p.id==talk.person);
            Detail(talk.title);
            Conversation(person.name,person.job+"   /   Dressing room",District.Ground,Attire.Training,
                talk.person=="malik" ? Reaction.Determined : w.lastResult<0 ? Reaction.Troubled : Reaction.Listening,person,scene:FootballScene.Lockers);
            Text(talk.score+(string.IsNullOrEmpty(talk.incident) ? "" : "   ·   "+talk.incident),"city-tag");
            Dialogue(talk.line);
            void Answer(int choice)
            {
                if(save.week!=w || !w.AnswerTalk(slot,talk.round,choice)) return;
                save.Store(); Draw();
            }
            var drill=AcademyWeek.Sessions[talk.drill];
            ChoiceCard(Option("TalkTrain",talk.plan,()=>Answer(1)),
                $"{drill.name}  ·  {drill.cost} energy by next league match",
                w.hideTalkHints ? null : talk.person=="owen" ? "Keep your word to build coach trust." : "Follow through to build a friendship.");
            ChoiceCard(Option("TalkMatch",talk.alternative,()=>Answer(2)),
                talk.person=="malik" ? "Score next league game" : "Complete three passes next league game",
                talk.person=="malik" && !w.hideTalkHints ? "Start a rivalry" : null);
            Option("TalkDecline","Keep this private   /   Pass",()=>Answer(3));
        }

        void TeamFollowUp()
        {
            var w=Week;
            var current=w.LatestTalk;
            if(w.LastResponse is TeamTalk reply)
            {
                var speaker=Array.Find(cityPack.people,p=>p.id==reply.person);
                Text(speaker.name+"   /   "+reply.title,"city-meta");
                Text(reply.reply,"city-beat");
            }
            if(w.Invitation is TeamTalk talk)
            {
                string name=Array.Find(cityPack.people,p=>p.id==talk.person).name;
                Option("TeamTalk",name+"   /   "+talk.title,()=>TeamConversation(talk)).AddToClassList("turning-point");
            }
            if(current==null || !current.Answered || current.Resolved) return;
            string target=current.choice==2 ? current.person=="malik" ? "Score a goal" : "Complete three passes" :
                current.trained ? "Training complete" : AcademyWeek.Sessions[current.drill].name;
            Text(current.title+"   /   "+target+"   ·   Next league game","city-tag");
            if(current.choice==1 && !current.trained && w.Available(current.drill))
                Option("TalkPractice","Review promised session",()=>Draw(current.drill));
        }

        void Journal()
        {
            SelectTab("ClubTab");
            LegacyHeader("Today",()=>Draw());
            Banner("My story",$"GENERATION {Week.generation}   /   SEASON {Week.Season}",District.Ground);
            Text($"Trust  {Week.trust}    ·    Attention  {Week.attention}    ·    Family  {Week.family}","city-meta");
            var collected=new System.Collections.Generic.HashSet<string>(Week.memories);
            collected.UnionWith(Week.journal);
            Option("Timeline","Career timeline    ›",Timeline,true);
            var links=HubLinks();
            if(Week.Signed) HubLink(links,"ClubStory","First shirt","Club stories",ClubStory);
            HubLink(links,"Routes","Story paths",$"{Week.journal.Count} this career",StoryRoutes);
            Text($"Family collection   ·   {collected.Count} of {catalogue.events.Length} stories","city-meta");
            RatingBar(body,100f*collected.Count/catalogue.events.Length);
            CommitmentStatus();
            if(!string.IsNullOrEmpty(Week.clubNote)) Text("Last club session   /   "+Week.clubNote,"city-tag");
            foreach(var letter in Week.letters)
                if(letter.Returning || Week.LetterReady(letter,cityPack))
                    Option("Archive"+letter.role,LetterLabel(letter),()=>ReadLetter(letter));
            if(Week.CanCompare || Week.callbacks.Count>0 || !string.IsNullOrEmpty(Week.parentStory))
                Option("MatchMemories","Match memories",MatchMemories);
            Option("TalkHints",Week.hideTalkHints ? "Show relationship hints" : "Hide relationship hints",()=>{
                Week.hideTalkHints=!Week.hideTalkHints;
                save.Store(); Journal();
            });
            if(Week.talks.Exists(t=>t.Answered))
            {
                int resolved=Week.talks.FindAll(t=>t.Resolved).Count;
                Text($"FIRST SEASON    /    {Week.PromisesKept} OF {resolved} PROMISES KEPT","city-meta");
                for(int i=Week.talks.Count-1;i>=0;i--)
                {
                    var t=Week.talks[i];
                    if(!t.Answered) continue;
                    Text($"R{t.round:00}   /   "+t.title,"city-name");
                    Text(t.score+"    ·    "+(t.choice==1 ? t.plan : t.alternative));
                    Text(t.Resolved ? t.reply : "Follow up after the next league game","city-tag");
                }
            }
            if(Week.city.stories.Length>0)
            {
                Text("PEOPLE IN YOUR STORY","city-meta");
                foreach(var story in Week.city.stories)
                {
                    var resident=Array.Find(cityPack.people,p=>p.id==story.person);
                    if(resident!=null) Text(resident.name+"   ·   "+story.Relationship(cityPack.rules),"city-name");
                }
            }
            if(Week.lifeHistory.Count>0)
            {
                Text("OFF THE PITCH","city-name");
                for(int i=Week.lifeHistory.Count-1;i>=0;i--) Text(Week.lifeHistory[i],"city-beat");
            }
            if(Week.journal.Count==0) Text("Check your invitations during the afternoon.");
            for(int i=Week.journal.Count-1;i>=0;i--)
            {
                var e=Array.Find(catalogue.events,item=>item.id==Week.journal[i]);
                if(e==null) continue;
                Text(e.location+"   /   "+e.title,"city-tag");
                if(Callback(e)!="") Text(Callback(e));
                Text(e.beat);
                if(!string.IsNullOrEmpty(e.effect.mastery)) Text("Trial lead   /   "+e.effect.mastery);
            }
        }
        void Invitation(AcademyCatalogue.Story e,int slot)
        {
            var career=Week;
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            Option("WeekBack","‹    Back to the week",()=>Draw());
            Banner(e.title,e.location,GlasswaterGuide.Locate(e.location));
            OutfitLine(OutfitAt(GlasswaterGuide.Locate(e.location)));
            if(Callback(e)!="") Text(Callback(e),"city-tag");
            Text(e.beat,"city-beat");
            for(int i=0;i<TechniqueBook.Count;i++)
                if(TechniqueBook.MentorStory((Technique)i)==e.id && !Week.skillBook.Ready((Technique)i))
                    Text("Opens a mentor session in Techniques   /   "+TechniqueBook.Names[i],"city-tag");
            var path=StoryCallback.From(e,Week.played);
            if(path!=null && !Week.hideStoryHints) Text("Next training   /   "+AcademyWeek.Sessions[path.drill].name,"city-tag");
            foreach(string id in e.excludes)
            {
                var other=Array.Find(catalogue.events,item=>item.id==id);
                if(other!=null) Text(Week.hideStoryHints ? "Closes another route this career" : "Closes this route   /   "+other.title,"city-tag");
            }
            Option("Visit","Spend this slot here",()=>{
                if(Week!=career || !career.Visit(slot,e)) return;
                save.Store(); Draw();
            },true);
            Option("Later","Maybe later",()=>Draw());
        }
        void Intake()
        {
            var w=Week;
            int slot=w.slot;
            Detail("ACADEMY TRIAL");
            Banner("EARN YOUR PLACE",$"{save.identityV1.style.Number:00}   /   RIGHT WING");
            OutfitLine(Attire.Match);
            if(!string.IsNullOrEmpty(w.parentStory))
            {
                Text(w.parentStory,"city-tag");
                ReplayOffer(true);
            }
            if(!string.IsNullOrEmpty(w.familyNote))
            {
                Text("FROM YOUR PARENT’S FIRST SEASON","city-meta");
                Text(w.familyNote,"city-tag");
            }
            Text("The academy is testing right wingers. Pass two of three to earn a squad trial.","city-beat");
            Text("01    RECEIVE","city-meta");
            Text("Let the pass reach you. Tap Touch to settle it or shield the ball.");
            Text("02    MOVEMENT","city-meta");
            if(w.FamilyTrial)
            {
                Text(w.hideComparisonV1 ? "Read the defender before you move." :
                    "Your parent faced this defender on the other shoulder. Watch the first step and find your own way out.","city-tag");
                ComparisonToggle(Intake);
            }
            Text("Slide Touch forward into space. Travel a metre with the ball under control.");
            Text("03    RECOVERY","city-meta");
            Text("Use Recover to get between the attacker and your goal.");
            Text("Pass two drills for up to 60 minutes or all three for 90. Fitness still applies. Below two, keep a 30-minute role.","city-tag");
            Text(w.played<3 ? "Retry after seven days until your fourth league match." : "Last chance before your four-game review.");
            Option("StartIntake","Play as right winger",()=>{
                if(save.week!=w || !string.IsNullOrEmpty(save.fixture) || AcademySave.Launch) return;
                var match=w.StartIntake(slot);
                if(match==null) return;
                save.fixture=JsonUtility.ToJson(match);
                save.Store(); ResumeLesson();
            },true);
        }

        void EveningButton(CityEvening tonight)
        {
            Option("CareerCity","AFTER HOURS    /    "+tonight.person.place+"\n"+tonight.Title,()=>{
                page.style.display=DisplayStyle.None;
                new CityScreen(page.parent,()=>{page.style.display=DisplayStyle.Flex; Draw();},save);
            }).AddToClassList("story-choice");
        }

        static string LoadForecast(AcademyWeek w,int minutes)
        {
            int low=w.KnockChance(minutes,0),high=w.KnockChance(minutes,10);
            string chance=low==high ? low+"%" : low+"–"+high+"%";
            return $"{minutes} min   /   −{(minutes+1)/2} energy   ·   +{(minutes+2)/3} fatigue"+
                $"\nSprints add up to 10 fatigue. Load knock risk {chance}.";
        }

        void RotationPlan(AcademyWeek w,int slot,bool rest)
        {
            Detail(rest ? "SIT OUT" : "SHORT SHIFT");
            if(rest)
            {
                Text("Your replacement plays the fixture. The result counts. You keep your energy and earn no appearance or XP.","city-tag");
                Option("ConfirmRest","Confirm   /   Simulate without me",()=>{
                    if(!string.IsNullOrEmpty(save.fixture) || !w.WatchFromBench(slot,catalogue.nations,true)) return;
                    save.Store(); Draw();
                },true);
                return;
            }
            Text(LoadForecast(w,30),"city-tag");
            Text("Start the match and come off after 30 minutes. Your replacement finishes the game.","city-beat");
            Option("PlayShort","Play key moments",()=>Fixture(false,true),true);
            Option("SimShort","Simulate short shift",()=>Fixture(true,true));
        }

        void MatchdayActions(AcademyWeek w,int slot,bool stadium=false)
        {
            VisualElement owner=null;
            if(stadium)
            {
                var cup=w.CupToday;
                string title=cup!=null ? cup.title+"   /   "+cup.Stage :
                    w.International ? w.national.Title+"   /   "+w.national.Stage : $"League   /   Round {w.Round+1}";
                if(!w.MustWatch && string.IsNullOrEmpty(save.fixture))
                {
                    var coach=w.International && cup==null ?
                        new Speaker("Varsity07",FootballerLook.CareerLook("national/"+w.national.country),48) : ManagerSpeaker();
                    string venue="STADIUM ARRIVAL   /   "+Days[w.Day].ToUpperInvariant();
                    if(w.Signed && (cup!=null || !w.International))
                    {
                        bool away=cup?.Away??w.Away;
                        venue=(away ? "AWAY   /   " : "HOME   /   ")+ClubStrip.Ground(
                            away ? cup?.Rival??w.Team(w.Opponent) : w.Team(0));
                    }
                    Conversation(title,venue,
                        District.Stadium,Attire.Match,Reaction.Determined,guest:coach);
                    owner=body.Q("Conversation");
                    string cue=w.Congested ? "Pick your sprints. Release the ball before the second defender arrives." :
                        w.WingChance ? "This is your start. Find the striker early and show me you can keep the ball." :
                        cup?.second==true ? "Check the aggregate score. Keep the first pass simple." :
                        "Stay wide until the full-back commits. Check your shoulder before the ball arrives.";
                    Dialogue(cue);
                }
                else
                {
                    Banner(title,"MATCHDAY   /   "+Days[w.Day].ToUpperInvariant(),District.Stadium);
                    owner=body.Q(className:"career-banner");
                }
                if(w.International && cup==null)
                    Versus(body,Country(w.national.country).name,Country(w.national.Rival).name,"VS");
                else
                {
                    bool away=cup?.Away??w.Away;
                    string team=ClubName(0),rival=cup?.Rival??ClubName(w.Opponent);
                    Versus(body,away ? rival : team,away ? team : rival,away ? "AWAY" : "HOME");
                    if(cup?.second==true) Text(FirstScore(cup),"city-tag");
                }
                Meters();
                if(!w.MustWatch && string.IsNullOrEmpty(save.fixture))
                    Text($"RIGHT WING    /    {w.Recommended} MIN    /    READY {w.Readiness}","city-meta");
            }
            else if(w.CupToday is CupDraw tie)
            {
                Text(tie.title+"   /   "+tie.Stage,"city-meta");
                Text((tie.Away ? "Away   /   " : "Home   /   ")+tie.Rival,"city-name");
                if(tie.second) Text(FirstScore(tie),"city-tag");
            }
            else if(w.International)
            {
                Text(w.national.Title+"   /   "+w.national.Stage,"city-meta");
                Text(Country(w.national.country).name+"   v   "+Country(w.national.Rival).name,"city-name");
            }
            else
            {
                Text("SATURDAY FIXTURE","city-meta");
                Text((w.Away ? "Away   /   " : "Home   /   ")+ClubName(w.Opponent),"city-name");
            }
            if(w.WingChance)
            {
                Text("YOUR CHANCE    /    RIGHT WING","city-tag");
                string reason=w.WingDaysOut>0 ? $"{w.WingName} is out for {w.WingDaysOut} more days." :
                    $"{w.WingName} played {w.WingMinutes} minutes. He needs a breather.";
                Text(reason+$" You start. You’ve got {w.Recommended} minutes.","city-beat");
                Text(w.CupToday==null && w.reviewCount==3 ? "Your fourth game. We’ll review your place at full time." :
                    $"Earn a {w.WingTarget/10f:0.0} rating to stay in the rotation. Find your striker and protect the ball.","city-tag");
            }
            if(w.MustWatch && string.IsNullOrEmpty(save.fixture))
            {
                if(w.Resting || w.ReturnDue) Text("Unavailable   /   Complete your return session after recovery.","city-tag");
                else if(w.Reserve) Text(w.WingName+" starts on the right. "+w.RecallHint,"city-beat");
                Option("Bench","Watch from the bench",()=>{
                    if(!w.WatchFromBench(slot,catalogue.nations)) return;
                    save.Store(); Draw();
                },true);
            }
            else if(string.IsNullOrEmpty(save.fixture))
            {
                int incoming=w.IncomingShirt;
                if(incoming!=0 && w.ActiveSquads!=null)
                {
                    var player=w.ActiveSquads.Player(w.Team(0),incoming);
                    int outgoing=w.OutgoingShirt;
                    Text($"No. {incoming} {player.name} starts for No. {outgoing}"+
                        (w.DaysOut(outgoing)>0 ? " (injured)" : " (rested)"),"city-beat");
                }
                if(w.Congested)
                {
                    Text($"ROTATION    /    {w.RecentMinutes} min in the last {catalogue.rotation.windowDays} days","city-meta");
                    Text(LoadForecast(w,w.Recommended),"city-tag");
                    if(w.Recommended>30)
                        Option("ManageLoad","Short shift    /    30 min",()=>RotationPlan(w,slot,false));
                    if(w.CanRestFixture)
                        Option("RestFixture","Sit out this fixture",()=>RotationPlan(w,slot,true));
                }
                Text("KIT    /    "+w.skillBook.Lineup(),"city-tag");
                Option("CareerPlay","Play key moments",()=>Fixture(false),true);
                Option("CareerSim","Simulate match",()=>Fixture(true));
            }
            else Option("CareerContinue","Resume match",()=>Fixture(false),true);
            if(stadium)
            {
                var primary=body.Q<Button>("CareerPlay")??body.Q<Button>("CareerContinue")??body.Q<Button>("Bench");
                PinAdvance(primary,owner);
                var simulation=body.Q<Button>("CareerSim");
                if(simulation!=null) advanceBar.Add(simulation);
            }
        }

        void Draw(int preview=-1)
        {
            Week.invitations=catalogue.events;
            SelectTab("Today");
            if(Week.PassingShirt) { Summer(); return; }
            if(Week.Choosing) { Opening(); return; }
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            var w=Week;
            w.PrepareCups(catalogue.nations);
            if(w.cupCelebration && string.IsNullOrEmpty(save.fixture)) { LiftCup(); return; }
            if(w.Assessing)
            {
                dock.style.display=DisplayStyle.None;
                Banner("ACADEMY TRIAL",$"RIGHT WING   /   {w.intakeStep} OF 3");
                Option("ResumeIntake","Resume assessment",ResumeLesson,true);
                return;
            }
            if(w.skillBook.activeSlot>=0 && !string.IsNullOrEmpty(save.fixture))
            {
                dock.style.display=DisplayStyle.None;
                Banner("TRAINING",w.skillBook.mentorSession ? "MENTOR SESSION" : "BOOKED   ·   "+(w.skillBook.activeAttempt+1)+" / 3");
                Option("ContinueTrial","Resume training",ResumeLesson,true);
                return;
            }
            int slot=w.slot;
            if(preview>=0)
            {
                var next=w.Preview(preview);
                var a=AcademyWeek.Sessions[preview];
                if(next==null) { Draw(); return; }
                DailyHeader(body,w);
                var place=preview==0 || preview==11 || preview==12 ? District.Home : District.Ground;
                bool liveDrill=Array.IndexOf(TechniqueBook.Session,preview)>=0 && string.IsNullOrEmpty(save.fixture);
                if(liveDrill)
                {
                    var coach=Array.Find(cityPack.people,p=>p.id=="owen");
                    Conversation(w.ReturnDue ? "Return session" : a.name,coach.name+"   /   Training",
                        District.Ground,Attire.Training,Reaction.Determined,coach,scene:FootballScene.Training);
                }
                else
                {
                    Banner(w.ReturnDue ? "Return session" : a.name,VenueTitle(w,place),place);
                    OutfitLine(OutfitAt(place));
                }
                Text("AFTER THIS ACTIVITY    /    "+NextPeriod(w).ToUpperInvariant(),"city-meta");
                if(w.homeLife.Pending && w.homeLife.due==slot)
                    Text("This will break your plan with "+ContactName(w.homeLife.person)+".","city-tag");
                if(w.LocalNow is LocalEvent local)
                    Text((preview==local.session ? "Join " : "Will miss ")+local.host+"   /   "+local.title,"city-tag");
                var result=new VisualElement { name="PlanResult" };
                body.Add(result);
                void Change(string title,int current,int after)
                {
                    var column=new VisualElement();
                    result.Add(column);
                    column.Add(new Label(title));
                    var value=new Label($"{current} → {after}");
                    value.AddToClassList("plan-value");
                    column.Add(value);
                }
                Change("Energy",w.energy,next.energy);
                Change("Fatigue",w.fatigue,next.fatigue);
                Change("Readiness",w.Readiness,next.Readiness);
                Text($"Recommended playing time    /    {next.Recommended} min");
                if(w.Period==2) Text("Includes overnight recovery","city-tag");
                if(a.skill>=0)
                {
                    int i=a.skill;
                    Text($"{sheet.labels[i]}   {w.ratings[i]} → {next.ratings[i]}     /     Practice   {next.practice[i]*.5f:0.#} of 10","city-tag");
                    if(next.ratings[i]>=80) Text("Further levels require mastery.");
                }
                if(next.family>w.family) Text($"Family bond   {w.family} → {next.family}");
                if(next.chemistry>w.chemistry) Text($"Chemistry   {w.chemistry} → {next.chemistry}");
                Button live=null;
                if(liveDrill)
                {
                    string cue=preview==2 ? "Score past the keeper" : preview==9 ? "Hold Shield for a beat and release away from pressure" :
                        preview==5 ? "Look over a shoulder and complete a pass" : "Carry forward into the open lane";
                    Text("LIVE DRILL   /   2 OF 3","city-meta");
                    Text(cue+".","city-name");
                    Text("Simulating awards regular practice only.");
                    live=Option("LiveTraining","Play drill    ›",()=>OpenLesson(slot,preview),true);
                }
                bool playable=live!=null;
                var book=Option("Book",(playable ? "Simulate" : "Confirm")+"   →   "+NextPeriod(w),()=>{
                    if(!w.Book(slot,preview)) return;
                    save.Store(); Draw();
                },!playable);
                var change=w.Signed && !w.ReturnDue ? Option("ChangeActivity","Change activity",ChooseActivity) : null;
                var back=Option("Rethink","‹   Back to Today",()=>Draw());
                if(playable && change!=null)
                {
                    var links=new VisualElement {name="TrainingLinks"};
                    body.Add(links);
                    links.Add(back); links.Add(change);
                }
                PinAdvance(live??book,body.Q<Label>("DayTitle"));
                if(playable) advanceBar.Add(book);
                return;
            }
            string day=Days[w.Day].ToUpperInvariant();
            string stage=w.Matchday ? "MATCHDAY" : w.Resting ? "RECOVERY" : day+"   ·   "+Times[w.Period];
            VisualElement today=null;
            if(w.Signed)
            {
                today=new VisualElement {name="TodayPlans"};
                body.Add(today);
                Text("FULL SCHEDULE","city-meta");
                Option("WeekHighlights","Week highlights",WeekReview);
            }
            else Banner(stage,$"SEASON {w.Season:00}    /    WEEK {w.Week:00}    /    {w.credits} CR");
            if(w.Signed) Text($"{w.Team(0).ToUpperInvariant()}    ·    D{w.division+1}   {Country(w.ClubCountry).leagues[w.division]}","city-meta");
            var strip=new VisualElement(); strip.AddToClassList("week-strip"); body.Add(strip);
            for(int i=0;i<7;i++)
            {
                var d=new Label(w.CupAt(w.slot/21*21+i*3+1)!=null ? "CUP" : i==5 ? "FIX" : Days[i].Substring(0,2).ToUpperInvariant());
                d.EnableInClassList("today",i==w.Day); strip.Add(d);
            }
            Text($"READY   {w.Readiness}     /     {w.Recommended} MIN     ·     OVR {w.Overall}","city-name");
            if(today==null) Meters();
            if(w.Resting) Text($"Knock   /   {(w.returnSlot-w.slot+2)/3} days of rest remaining. Film and social time available.","city-tag");
            else if(w.ReturnDue) Text("Return session required before training.","city-tag");
            else if(w.managedReturn) Text("Cleared   /   First appearance capped at 30 minutes.","city-tag");
            if(w.managedReturn || w.Veteran && w.Round+1==w.SeasonGames)
                Option("TodayPath",w.managedReturn ? "Review return options" : "Review season-end pace",CareerPath);
            if(w.FocusAvailable && w.Period==1 && !w.Matchday && !w.Resting)
                Text("Academy focus   /   +1 practice on your first afternoon drill below 80 this week.","city-tag");
            if(w.energy<35 || w.fatigue>=70) Text("Heavy legs   /   Consider recovery","city-tag");
            if(w.intakeVersion==1 && w.played<4)
            {
                if(w.intakeRound>0)
                {
                    string Mark(int bit) => (w.intakeMask&bit)!=0 ? "PASS" : "WORK";
                    Text($"Receive {Mark(1)}   ·   Move {Mark(2)}   ·   Recover {Mark(4)}","city-meta");
                    if(w.IntakeScore<2 && w.slot<w.nextIntake)
                    {
                        int focus=w.IntakeFocus;
                        string advice=w.played<3 ? "Retry in "+((w.nextIntake-w.slot+2)/3)+" days" : "Review after match four";
                        Text("Practice week   /   "+AcademyWeek.Sessions[focus].name+"   ·   "+advice,"city-tag");
                        if(w.Available(focus)) Option("IntakePractice","Review suggested training",()=>Draw(focus));
                    }
                }
                if(w.IntakeOpen) Option("IntakeTrial",w.intakeRound==0 ? "Academy trial   /   Earn your place" : "Retry trial   /   New layout",Intake,true);
            }
            if(w.RivalLive) Option("TodayBid",BidDeadline(w),Contracts);
            if(w.CupToday==null && w.RematchLine() is string rematch) Text(rematch,"city-beat");
            if(w.Signed && !w.International && w.CupToday==null && w.SupporterMemory(w.Team(w.Opponent))<0)
                Text(w.SupporterMemory(w.Team(w.Opponent))==-2 ? "The old stand remembers your broken promise." :
                    "Your former supporters are singing your name again.","city-tag");
            if(w.CampaignLive) Option("TodaySponsor",w.lifestyle.agreement.name+"   /   Due Sunday afternoon",Sponsorships);
            if(w.last.Length>0) Text(w.last,"city-tag");
            if(w.media.Latest is MatchReport report && report.slot+1==slot)
            {
                if(!string.IsNullOrEmpty(report.sponsorUpdate)) Text(report.sponsorUpdate,"city-meta");
                if(!string.IsNullOrEmpty(report.outcome)) Text(report.outcome+$"   /   Media {report.change:+0;-0;0}","city-tag");
            }
            if(w.CoachWaiting) Option("CoachDoor","COACH    /    A word before you go",CoachDoor,true);
            if(w.breakthrough.target>0) Text(w.breakthrough.reply,"city-tag");
            if(w.InterviewOpen)
                Option("MediaRequest","ON AIR    /    Post-match interview",PressRoom).AddToClassList("story-choice");
            if(w.media.promise!=PressAnswer.Pending)
                Text("On record   /   "+(w.media.standing.challenge ? "Score and win" : w.media.promise==PressAnswer.Score ? "Score" : $"Complete {w.media.target} passes")+" next appearance","city-meta");
            TeamFollowUp();
            if(w.CanManageLife && string.IsNullOrEmpty(save.fixture) &&
                (w.TunnelOpen || w.CoachFarewell || w.Homecoming()!=null || w.CommunityReturn && w.CampaignSlot &&
                    (w.CampaignLive ? w.lifestyle.brand==0 : w.Day==0 && w.CanSignCampaign(catalogue.lifestyle.campaigns[0]))))
                Option("TodayJourney","The first shirt   /   Club stories",ClubStory);
            if(w.PersonalityReady(catalogue.personality) && string.IsNullOrEmpty(save.fixture))
                Option("TodayPersona",w.personality.Lead(catalogue.personality).title+"    /    Invitation",PersonalityScreen);
            foreach(var letter in w.letters)
                if(w.LetterReady(letter,cityPack))
                    Option("Mail"+letter.role,LetterLabel(letter),()=>ReadLetter(letter));
            if(w.Signed && (w.room.plan!=SquadPlan.None || w.RoomTopic(catalogue.squadLife)==SquadTopic.Armband))
                Option("TodaySquad",RoomReminder(w),SquadDesk);
            if(w.Signed && w.room.captain) Text("CAPTAIN    /    "+w.Team(0),"city-tag");
            var guide=new GlasswaterGuide(w,catalogue,cityPack);
            if(string.IsNullOrEmpty(save.fixture) && guide.club is ClubInvitation invite)
                Option("ClubInvite",invite.speaker+"   /   "+invite.title,()=>ClubVisit(w,slot,invite)).AddToClassList("story-choice");
            if(string.IsNullOrEmpty(save.fixture) && guide.outing is LifeEvent outing)
                Option("OffPitch","OFF THE PITCH   /   "+outing.title,()=>LifeVisit(outing)).AddToClassList("story-choice");
            if(w.CatchingUp) Option("CatchUp","Story week   /   Choose a visit",StoryRoutes,true);
            if(w.AwaitingReview || w.callbacks.Exists(t=>t.Resolved && t.season==w.Season && t.round==w.Round))
                Option("RecentMemory",w.AwaitingReview ? "Story training   /   Next match" : "Match memories   /   Review",MatchMemories);
            Option("Techniques",$"Techniques   ·   {w.skillBook.Slots}/3    ›",Locker);
            if(w.statPoints>0 && string.IsNullOrEmpty(save.fixture))
                Option("SpendPoints",$"LV {w.Level}    /    {w.statPoints} STAT PT    ·    Upgrade  ›",()=>Growth()).AddToClassList("turning-point");
            if(w.lastXp>0 && w.Period==2 && (w.Day==5 || w.cupNight==w.slot/3+1))
                Text((w.lastLevelUp ? "LEVEL UP    ·    " : "")+$"+{w.lastXp} XP    /    {w.xp} of {w.NextLevelXp}","city-meta");
            CommitmentStatus();
            var lastChapter=w.LatestChapter;
            if(lastChapter!=null && !w.HasPledge && (lastChapter.season==w.Season && lastChapter.round==w.Round ||
                lastChapter.season+1==w.Season && w.Round==0))
                Text(lastChapter.outcome,"city-beat");
            var moment=w.Offer(catalogue.Moments);
            if(ShowMoment(w,moment))
                Option("TurningPoint","TURNING POINT    /    "+moment.title+"   ›",()=>TurningPoint(moment)).AddToClassList("turning-point");
            if(HasDeparture(w) && w.movedTo==w.Team(0) && w.dealSeason==w.Season && w.Round<=2)
                Option("ClubGoodbye","One last lap   /   "+w.formerClub,ClubGoodbye);
            if(w.Round==0 && w.honours!=null && w.honours.Count>0)
            {
                var h=w.honours[w.honours.Count-1];
                Text(w.lastSeason,"city-tag");
                Option("Ceremony",h.year+"    /    Golden Meridian results",()=>Ceremony(h),true);
            }
            if(w.OpenTraining)
            {
                Text("NO BIDS    /    OPEN TRAINING","city-meta");
                Text("Stay on base pay. Earn a recall before the first league game to reopen offers. Training remains available afterward.");
                if(w.Available(13)) Option("OpenTraining","Review combination play",()=>Draw(13),true);
            }
            else if(w.Window) Option("Contracts",w.Midseason ? "Midseason   /   Plan your next move" : "Compare this season’s offers",Contracts);
            if(!string.IsNullOrEmpty(w.contractNote)) Text(w.contractNote,"city-job");
            if(w.Reserve && !w.WingChance) Text(w.RecallHint,"city-beat");
            foreach(var person in cityPack.people)
            {
                int drill=w.GuestDrill(cityPack.rules,person.id);
                if(drill<0) continue;
                var session=AcademyWeek.Sessions[drill];
                Option("Guest"+person.id,person.name+"   /   Extra session",()=>{
                    Detail(person.name.ToUpperInvariant());
                    Text(session.name+"    /    −"+session.cost+" energy","city-name");
                    Text(person.id=="owen" ? "Review the fullback’s movement together. Earn a recall for up to 30 minutes." :
                        person.id=="adi" ? "Read the square pass with Adi. Get extra short passing practice." :
                        "Beat Malik to the first touch. Get extra practice receiving under pressure.","city-beat");
                    Text("Uses this afternoon. Choose one guest session every four league fixtures.");
                    Option("GuestBook","Train together",()=>{
                        if(!w.GuestSession(slot,cityPack.rules,person.id)) return;
                        save.Store(); Draw();
                    },true);
                });
            }
            if(w.coach.Length>0 && w.reviewCount==0) Text(w.coach,"city-job");
            if(w.homeLife.Pending)
                Option("TodayPersonal",PersonalLabel(w,w.homeLife.person),PersonalScreen,w.Period==2);
            if(guide.evening?.person!=null) EveningButton(guide.evening);
            foreach(var story in guide.visits)
                Option("Story"+story.id,story.location+"   /   "+story.title,()=>Invitation(story,slot));
            if(w.Matchday) MatchdayActions(w,slot);
            else
            {
                Text(w.Period==0 && w.Day!=6 ? "CLUB DUTY" : w.Period==2 ? "EVENING PLANS" : "DEVELOPMENT","city-meta");
                foreach(int i in new[]{2,3,4,5,6,7,8,9,10,11,12,13,1,0})
                {
                    if(!w.Offered(i)) continue;
                    var a=AcademyWeek.Sessions[i];
                    string cost=a.cost==0 ? "Free" : $"{-a.cost:+0;-0} energy";
                    Option("Session"+i,(w.ReturnDue ? "Return session" : i==11 && w.cameraOwned ? "Home film review" : a.name)+"     /     "+cost,()=>Draw(i),i==w.Duty && w.Period==0)
                        .SetEnabled(w.Available(i));
                }
            }
            if(!w.Matchday)
                Option("FastWeek","Advance to next fixture",()=>{
                    Detail("UNTIL KICKOFF");
                    Text(KickoffLabel(w)+"   ·   "+(w.NextKickoffSlot-slot)+" periods to advance","city-tag");
                    CommitmentStatus();
                    if(w.Invitation is TeamTalk offer)
                        Option("VisitBeforeSkip","Dressing room   /   "+offer.title,()=>TeamConversation(offer));
                    if(w.LatestTalk is TeamTalk plan && plan.choice==1 && !plan.Resolved && !plan.trained)
                        Text("Still promised   /   "+AcademyWeek.Sessions[plan.drill].name+"   ·   Advancing skips optional practice.","city-tag");
                    if(moment!=null) Option("ReviewMoment",moment.title+"   /   Review before advancing",()=>TurningPoint(moment));
                    Text("Complete club duties, rest and any required return session. Skip optional invitations. No credits spent.","city-beat");
                    if(w.homeLife.Pending && w.homeLife.due<slot+w.WindowSlots)
                        Text("Skipping will break your plan with "+ContactName(w.homeLife.person)+".","city-tag");
                    Option("AdvanceWeek","Confirm   /   Go to matchday",()=>{
                        if(!w.FastForward(slot)) return;
                        save.Store(); Draw();
                    },true);
                });
            if(w.Registered)
            {
                var n=w.national;
                Text(n.selected ? $"CALLED UP    /    {n.country} v {n.Rival}    /    W{n.nextSlot/21%14+1}" :
                    $"{n.country}   /   Selection {w.Selection}   ·   Target {n.Cutoff}","city-tag");
                if(n.verdict.Length>0 && !n.selected) Text(n.verdict);
            }
            if(today!=null) DrawToday(today,guide,moment);
        }

        VisualElement NextFixture(AcademyWeek w,VisualElement parent=null)
        {
            int kickoff=w.NextKickoffSlot;
            int days=kickoff/3-w.slot/3;
            var tie=w.CupAt(kickoff);
            bool international=w.InternationalAt(kickoff);
            string rival=international ? Country(w.national.Rival)?.name??w.national.Rival : tie?.Rival??w.Team(w.Opponent);
            string competition=international ? "National team" : tie!=null ? "Cup" : $"League R{w.Round+1:00}";
            string venue=international ? "" : (tie?.Away??w.Away) ? "  ·  Away" : "  ·  Home";
            string status=w.Matchday ? (string.IsNullOrEmpty(save.fixture) ? "MATCHDAY" : "IN PROGRESS") :
                days==0 ? "Today" : days==1 ? "Tomorrow" : $"In {days} days";

            var card=new VisualElement {name="FixturePreview"};
            (parent??body).Add(card);
            card.Add(Crest(rival));
            var opponent=new VisualElement {name="FixtureOpponent"};
            card.Add(opponent);
            opponent.Add(new Label(w.Matchday ? "CURRENT MATCH" : "NEXT FIXTURE") {name="FixtureHeading"});
            opponent.Add(new Label(rival) {name="FixtureRival"});
            opponent.Add(new Label(competition+venue) {name="FixtureCompetition"});
            var time=new VisualElement {name="FixtureTime"};
            card.Add(time);
            time.Add(new Label(status) {name="FixtureCountdown"});
            time.Add(new Label(Days[kickoff/3%7].Substring(0,3).ToUpperInvariant()+"  "+Hours[kickoff%3]) {name="NextKickoff"});
            return card;
        }

    }
}
