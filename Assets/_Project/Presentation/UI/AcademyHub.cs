using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    [Serializable]
    internal sealed class AcademySave
    {
        public const string LegacyKey="Touchline.Academy.v1";
        public static bool Legacy;
        public static string Key => Legacy ? LegacyKey : "Touchline.Academy.Offers.v1";
        public AcademyWeek week;
        public string fixture="";
        public static bool Launch,Return;

        public static AcademySave Load(SquadSheet sheet)
        {
            if(!PlayerPrefs.HasKey(Key))
                return new AcademySave { week=new AcademyWeek { offerSeed=Guid.NewGuid().GetHashCode()|1, ratings=(int[])sheet.players[FullMatch.User].ratings.Clone() } };
            var save=JsonUtility.FromJson<AcademySave>(PlayerPrefs.GetString(Key));
            if(save?.week?.version!=1 || save.week.ratings?.Length!=sheet.labels.Length)
                throw new InvalidOperationException("Unsupported academy save");
            save.week.coach??="";
            return save;
        }
        public void Store()
        {
            PlayerPrefs.SetString(Key,JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }
    }

    internal sealed class AcademyHub
    {
        static readonly string[] Days={"Monday","Tuesday","Wednesday","Thursday","Friday","Saturday","Sunday"};
        static readonly string[] Times={"Morning","Afternoon","Evening"};
        readonly VisualElement page=new(), body=new();
        readonly ScrollView scroll=new();
        readonly SquadSheet sheet=JsonUtility.FromJson<SquadSheet>(Resources.Load<TextAsset>("Glasswater/SquadRecords").text);
        readonly AcademyCatalogue catalogue=JsonUtility.FromJson<AcademyCatalogue>(
            Resources.Load<TextAsset>("Glasswater/Career").text);
        AcademySave save;
        readonly Action openMatch;
        AcademyWeek Week => save.week;

        public AcademyHub(VisualElement root,Action openMatch,Action close)
        {
            this.openMatch=openMatch;
            save=AcademySave.Load(sheet);
            page.AddToClassList("city"); page.AddToClassList("academy");
            root.Add(page);
            scroll.verticalScrollerVisibility=ScrollerVisibility.Hidden;
            page.Add(scroll);
            body.AddToClassList("city-content"); scroll.Add(body);
            var exit=new Button(()=>{page.RemoveFromHierarchy(); close();}) { name="ExitAcademy",text="‹    Main menu" };
            exit.AddToClassList("city-exit"); page.Add(exit);
            Draw();
        }

        void Text(string text,string style="city-job")
        {
            var label=new Label(text);
            label.AddToClassList(style); body.Add(label);
        }
        Button Option(string id,string title,Action action,bool primary=false)
        {
            var b=new Button(action) { name=id,text=title };
            b.EnableInClassList("active",primary);
            body.Add(b); return b;
        }
        void Fixture(bool simulate)
        {
            if(!Week.Matchday || AcademySave.Launch) return;
            if(string.IsNullOrEmpty(save.fixture))
            {
                var game=Week.Kickoff(simulate);
                if(!game.knockout && !Week.Signed) for(int i=11;i<22;i++) game.squad[i].team=catalogue.clubs[Week.Opponent].name;
                save.fixture=JsonUtility.ToJson(game);
                save.Store();
            }
            AcademySave.Launch=true;
            openMatch();
        }
        void Detail(string heading)
        {
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            Option("WeekBack","‹    Back to the week",()=>Draw());
            Text(heading,"academy-title");
        }
        Nation Country(string code) => Array.Find(catalogue.nations,n=>n.code==code);

        string ClubName(int i) => Week.Signed ? Week.Team(i) : catalogue.clubs[i].name;
        void SwitchCareer()
        {
            AcademySave.Legacy=!AcademySave.Legacy;
            save=AcademySave.Load(sheet);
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
            var image=new Image { image=Resources.Load<Texture2D>("Glasswater/City"),scaleMode=ScaleMode.ScaleAndCrop };
            image.AddToClassList("academy-photo"); body.Add(image);
            Text(offers ? "ACADEMY    /    02     CLUB OFFERS" : "ACADEMY    /    01     NATIONALITY","city-meta");
            Text(offers ? "CHOOSE YOUR CLUB" : region==null ? "CHOOSE YOUR NATION" : region.ToUpperInvariant(),"academy-title");
            if(offers)
            {
                var country=Country(w.offerCountry);
                Text($"{country.name}    /    D{country.leagues.Length}    ·    {country.leagues[country.leagues.Length-1]}","city-tag");
                Text("Age 16    /    Right wing    /    60 credits per week");
                for(int i=0;i<w.offers.Length;i++)
                {
                    string club=w.offers[i];
                    Option("Offer"+i,$"0{i+1}     {club}    ›",()=>{
                        body.Clear(); scroll.scrollOffset=Vector2.zero;
                        Text("ACADEMY    /    SIGNING","city-meta");
                        Text(club,"academy-title");
                        Text(country.name+"   /   "+country.leagues[country.leagues.Length-1],"city-tag");
                        Text("This will be your first club. Your nation stays with you for this career. National selection depends on your overall and reputation.","city-beat");
                        Option("SignClub","Sign for "+club,()=>{
                            if(!w.Sign(catalogue.nations,country.code,club)) return;
                            save.Store(); Draw();
                        },true);
                        Option("Compare","Review all three offers",()=>Opening());
                    });
                }
                Option("ChangeCountry","Choose another nation",()=>Opening(""));
            }
            else if(string.IsNullOrEmpty(region))
            {
                Text("Pick a region to see its nations. Three clubs from your nation’s lowest division will offer you a place.","city-beat");
                string last=null;
                foreach(var nation in catalogue.nations)
                {
                    string area=nation.region;
                    if(area==last) continue;
                    last=area;
                    Option("Start"+area,area,()=>Opening(area));
                }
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
            Detail("WORLD FOOTBALL");
            var w=Week;
            Text($"OVR {w.Overall}     /     REP {w.Reputation}     /     SELECTION {w.Selection}","city-meta");
            Text("70% overall + 30% reputation. Appearances, wins, goals and trust build your reputation.");
            if(w.Registered)
            {
                var n=w.national;
                Text($"{Country(n.country).name}    /    {n.caps} caps    /    {n.goals} goals    /    {n.trophies} cups","city-name");
                Text($"{n.year} · {n.Title} · {n.Stage}","city-tag");
                Text($"Week {n.nextSlot/21%14+1}   /   Wednesday vs {Country(n.Rival).name}");
                Text(n.selected ? "Squad place secured" : $"Monday selection cutoff   {n.Cutoff}","city-tag");
                if(n.verdict.Length>0) Text(n.verdict);
                Option("Bracket","Tournament draw",()=>{
                    Detail(n.Title);
                    Text(n.Stage,"city-meta");
                    for(int i=0;i<n.draw.Length;i+=2)
                        Text(Country(n.draw[i]).name+"   v   "+Country(n.draw[i+1]).name,
                            n.draw[i]==n.country || n.draw[i+1]==n.country ? "city-tag" : "city-job");
                    Text("INTERNATIONAL RECORD","city-meta");
                    for(int i=n.history.Count-1;i>=0;i--) Text(n.history[i]);
                    Option("BackWorld","World football",World);
                });
            }
            else Text("Choose your country below. Regional cups and the World Pinnacle Cup alternate every two years. National duty is optional.","city-beat");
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
            if(w.Signed) Text(Country(w.national.country).leagues[w.division],"city-tag");
            if(w.lastSeason.Length>0) Text(w.lastSeason,"city-tag");
            Text("LEAGUE    /    GOAL DIFFERENCE    /    POINTS","city-meta");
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
        void Family()
        {
            var w=Week;
            int slot=w.slot;
            Detail($"GENERATION {w.generation}    /    {w.Year}");
            Text($"Age {w.Age}    ·    Family bond {w.family}    ·    {w.archive.Count} retired","city-meta");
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
            else Text($"{(w.adopted ? "Adopted child" : "Child")}    /    Age {w.Year-w.childYear}");
            if(w.Age>=18 && w.Day==6)
                Option("Retire","Preview retirement",()=>{
                    Detail("PASS THE SHIRT");
                    Text($"{w.Year} → {w.NextYear}    /    Age 16    /    Next academy intake","city-meta");
                    Text(w.childYear==0 ? "A family epilogue establishes your successor." : "Your child enters the academy.");
                    Text("An independent start. Keep your family record and story collection. Ratings, contacts, money and training start fresh. Intervening years are skipped.","city-beat");
                    Option("Handover","Retire and begin generation "+(w.generation+1),()=>{
                        if(save.week!=w) return;
                        var next=w.Successor(slot,sheet.players[FullMatch.User].ratings);
                        if(next==null) return;
                        PlayerPrefs.SetString(AcademySave.Key+".beforeHandover",JsonUtility.ToJson(save));
                        PlayerPrefs.Save();
                        save.week=next; save.Store(); Draw();
                    },true);
                });
            else if(w.Age>=18) Text("Review retirement on Sundays.");
            foreach(var entry in w.archive) Text(entry,"city-tag");
        }

        void Contracts()
        {
            Detail("NEXT SEASON");
            var w=Week;
            int season=w.Season;
            Text("RIGHT WING    /    ONE SEASON","city-meta");
            Text("Minutes are forecasts. Skip this window to stay on your current terms without a bonus. Moving clubs resets local chemistry. A loan restores your original partnership on return.","city-beat");
            var choices=w.Choices();
            for(int i=0;i<choices.Length;i++)
            {
                int choice=i;
                var d=choices[i];
                Text(d.title.ToUpperInvariant()+"    /    "+Country(w.national.country).leagues[d.tier],"city-meta");
                Text(d.club,"city-name");
                Text($"{60+d.bonus} credits per week    ·    Up to {d.minutes} min");
                if(d.loan) Text($"Return after match {2*(w.Count(d.tier)-1)}   /   "+w.Team(0),"city-tag");
                Option("Contract"+i,"Review "+d.title.ToLowerInvariant(),()=>{
                    Detail(d.title.ToUpperInvariant());
                    Text(d.club,"city-name");
                    Text($"Season {season}   /   {60+d.bonus} credits per week","city-meta");
                    Text(d.loan ? "Return to "+w.Team(0)+" at season end." : "This closes the current offer window.");
                    Option("AcceptDeal","Sign agreement",()=>{
                        if(!w.AcceptDeal(season,choice)) return;
                        save.Store(); Draw();
                    },true);
                    Option("CompareDeals","Compare offers",Contracts);
                });
            }
        }

        void Honours()
        {
            Detail("GOLDEN MERIDIAN");
            var w=Week;
            Text($"WORLD PLAYER OF THE YEAR    /    {w.GoldenMeridians} WON","city-meta");
            Text("Club and international performances count. Results are announced after the final league match. Face the leading player from every top-flight club in 64 nations. Play ten league games at a 7.5 average. Below D1 you also need a world title, four caps and an 8.5 average.");
            Text("Rising Star rewards an average of 7.5 or higher in a season with at least ten club games before age 21.","city-job");
            var current=w.campaign;
            if(current!=null && current.games+current.caps>0)
            {
                Text($"{current.year}    /    IN PROGRESS    ·    {current.Score} pts","city-tag");
                SeasonStats(current);
            }
            if(w.honours!=null)
                for(int i=w.honours.Count-1;i>=0;i--)
                {
                    var h=w.honours[i];
                    Option("Year"+h.year,$"{h.year}    /    {(h.rank==0 ? "Unranked" : "#"+h.rank)}    ·    {h.club}",()=>Ceremony(h),h.rank==1);
                }
            if(w.coach.Length>0) Text(w.coach,"city-beat");
        }
        void SeasonStats(SeasonRecord h)
        {
            Text($"{h.games} club matches   ·   {h.goals} goals   ·   {h.wins} wins");
            Text($"{h.caps} caps   ·   {h.internationalGoals} international goals   ·   {h.Average/10f:0.0} avg");
            Text($"Form  {h.FormPoints}    Goals  {h.GoalPoints}    Team  {h.TeamPoints}    Tier  {h.LevelPoints}","city-tag");
        }
        void Ceremony(SeasonRecord h)
        {
            Detail("GOLDEN MERIDIAN");
            Text($"{h.year}   /   WORLD PLAYER OF THE YEAR","city-meta");
            Text(h.rank==0 ? "Not nominated. "+h.reason : h.rank==1 ? "You won the Golden Meridian!" : $"You finished #{h.rank} with {h.Score} points.","city-beat");
            Text($"FINAL FIVE    /    {h.fieldSize} CLUBS","city-meta");
            for(int i=0;i<h.ballot.Length;i++) Text(h.ballot[i],i+1==h.rank ? "city-tag" : "city-name");
            if(h.risingStar) Text("RISING STAR    /    Under 21","city-meta");
            if(h.leagueTitle) Text($"D{h.tier} CHAMPIONS    /    {h.club}","city-meta");
            if(h.cup) Text("INTERNATIONAL CUP WINNER","city-meta");
            SeasonStats(h);
            Option("AllYears","Career honours",Honours);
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

        void Journal()
        {
            Detail($"MY STORY    /    {Week.journal.Count} of 40");
            Text($"Trust  {Week.trust}    ·    Attention  {Week.attention}    ·    Family  {Week.family}","city-meta");
            var collected=new System.Collections.Generic.HashSet<string>(Week.memories);
            collected.UnionWith(Week.journal);
            Text($"Family collection   {collected.Count} of 48");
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
            Detail(e.title);
            Text(e.location,"city-meta");
            if(Callback(e)!="") Text(Callback(e),"city-tag");
            Text(e.beat,"city-beat");
            foreach(string id in e.excludes)
            {
                var other=Array.Find(catalogue.events,item=>item.id==id);
                if(other!=null) Text("Closes this route   /   "+other.title,"city-tag");
            }
            Option("Visit","Spend this slot here",()=>{
                if(!Week.Visit(slot,e)) return;
                save.Store(); Draw();
            },true);
            Option("Later","Maybe later",()=>Draw());
        }
        void Draw(int preview=-1)
        {
            if(Week.Choosing) { Opening(); return; }
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            var w=Week;
            int slot=w.slot;
            var image=new Image { image=Resources.Load<Texture2D>("Glasswater/City"),scaleMode=ScaleMode.ScaleAndCrop };
            image.AddToClassList("academy-photo"); body.Add(image);
            if(w.Signed) Text($"D{w.division+1}   ·   {Country(w.national.country).leagues[w.division]}","city-tag");
            Text($"{(w.Signed ? w.Team(0).ToUpperInvariant() : "GLASSWATER")}    /    WEEK {w.Week:00}    /    {w.credits} CR","city-meta");
            Text(Days[w.Day].ToUpperInvariant()+"   ·   "+Times[w.Period],"academy-title");
            var strip=new VisualElement(); strip.AddToClassList("week-strip"); body.Add(strip);
            for(int i=0;i<7;i++)
            {
                var d=new Label(i==5 ? "FIX" : Days[i].Substring(0,2).ToUpperInvariant());
                d.EnableInClassList("today",i==w.Day); strip.Add(d);
            }
            Text($"Readiness   {w.Readiness}     /     {w.Recommended} min recommended","city-name");
            Text($"Energy  {w.energy}       Fatigue  {w.fatigue}       Sharpness  {w.sharpness}");
            if(w.energy<35 || w.fatigue>=70) Text("Heavy legs   /   Consider recovery","city-tag");
            if(preview>=0)
            {
                var next=w.Preview(preview);
                var a=AcademyWeek.Sessions[preview];
                Text(a.name.ToUpperInvariant(),"city-meta");
                Text($"Energy   {w.energy} → {next.energy}       Fatigue   {w.fatigue} → {next.fatigue}","city-name");
                Text($"Readiness   {w.Readiness} → {next.Readiness}     /     {next.Recommended} min");
                if(w.Period==2) Text("Includes overnight recovery","city-tag");
                if(a.skill>=0)
                {
                    int i=a.skill;
                    Text($"{sheet.labels[i]}   {w.ratings[i]} → {next.ratings[i]}     /     Practice   {next.practice[i]*.5f:0.#} of 10","city-tag");
                    if(next.ratings[i]>=80) Text("Further levels require mastery.");
                }
                if(next.family>w.family) Text($"Family bond   {w.family} → {next.family}");
                if(next.chemistry>w.chemistry) Text($"Chemistry   {w.chemistry} → {next.chemistry}");
                Option("Book","Confirm   /   "+a.name,()=>{
                    if(!w.Book(slot,preview)) return;
                    save.Store(); Draw();
                },true);
                Option("Rethink","Choose another activity",()=>Draw());
                return;
            }
            if(w.last.Length>0) Text("Last   /   "+w.last,"city-tag");
            if(w.Round==0 && w.honours!=null && w.honours.Count>0)
            {
                var h=w.honours[w.honours.Count-1];
                Text(w.lastSeason,"city-tag");
                Option("Ceremony",h.year+"    /    Golden Meridian results",()=>Ceremony(h),true);
            }
            if(w.Window) Option("Contracts","Compare next season’s offers",Contracts);
            if(!string.IsNullOrEmpty(w.contractNote)) Text(w.contractNote,"city-job");
            if(w.coach.Length>0 && w.played%4==0) Text(w.coach,"city-job");
            if(w.Period==2)
                Option("CareerCity","After Hours    /    Meet someone",()=>{
                    page.style.display=DisplayStyle.None;
                    new CityScreen(page.parent,()=>{page.style.display=DisplayStyle.Flex; Draw();},save);
                });
            foreach(var story in catalogue.events)
                if(w.Eligible(story))
                    Option("Story"+story.id,story.location+"   /   "+story.title,()=>Invitation(story,slot));
            if(w.Matchday)
            {
                if(w.International)
                {
                    Text(w.national.Title+"   /   "+w.national.Stage,"city-meta");
                    Text(Country(w.national.country).name+"   v   "+Country(w.national.Rival).name,"city-name");
                }
                else
                {
                    Text("SATURDAY FIXTURE","city-meta");
                    Text((w.Away ? "Away   /   " : "Home   /   ")+ClubName(w.Opponent),"city-name");
                }
                if(string.IsNullOrEmpty(save.fixture))
                {
                    Option("CareerPlay","Play key moments",()=>Fixture(false),true);
                    Option("CareerSim","Simulate match",()=>Fixture(true));
                }
                else Option("CareerContinue","Resume match",()=>Fixture(false),true);
            }
            else
            {
                Text(w.Period==0 && w.Day!=6 ? "CLUB DUTY" : w.Period==2 ? "EVENING PLANS" : "DEVELOPMENT","city-meta");
                foreach(int i in new[]{2,3,4,5,6,7,8,9,10,11,12,13,1,0})
                {
                    if(!w.Offered(i)) continue;
                    var a=AcademyWeek.Sessions[i];
                    string cost=a.cost==0 ? "Free" : $"{-a.cost:+0;-0} energy";
                    Option("Session"+i,a.name+"     /     "+cost,()=>Draw(i),i==w.Duty && w.Period==0)
                        .SetEnabled(w.Available(i));
                }
            }
            if(!w.Matchday)
                Option("FastWeek","Advance to next fixture",()=>{
                    Detail("UNTIL KICKOFF");
                    Text("Complete club duties and recover in free slots until the next fixture. Skip optional invitations. No credits spent.","city-beat");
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
            Option("WorldFootball","World football   /   National team",World);
            var tabs=new VisualElement(); tabs.AddToClassList("city-tabs"); body.Add(tabs);
            tabs.Add(Option("Table","League table",League));
            tabs.Add(Option("Journal","My story",Journal));
            Option("Honours","Career honours    /    Golden Meridian",Honours);
            Option("Family","Family    /    Generation "+w.generation+"    ·    Age "+w.Age,Family);
            CareerSwitch();
            Text("NO. 7    /    ACADEMY RECORD","city-meta");
            Text($"{w.played} played    {w.wins}W   {w.draws}D   {w.played-w.wins-w.draws}L     /     {w.goals} goals","city-name");
            if(w.played>0) Text(w.result);
            if(!string.IsNullOrEmpty(w.matchGrowth)) Text(w.matchGrowth,"city-tag");
            Text($"Family bond   {w.family}      /      Chemistry   {w.chemistry}");
            foreach(var a in AcademyWeek.Sessions)
                if(a.skill>=0) Text($"{sheet.labels[a.skill]}   {w.ratings[a.skill]}      ·      {w.practice[a.skill]*.5f:0.#} / 10");
        }
    }
}
