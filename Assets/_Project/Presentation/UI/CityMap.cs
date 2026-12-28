using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        static string VenueTitle(AcademyWeek w,District area) => area switch {
                District.Home=>w.apartment ? "CLUB DISTRICT FLAT" : "FAMILY HOME",
                District.Ground=>"TRAINING GROUND", District.Stadium=>"NORTH STAND",
                District.Cafe=>"HARBOUR CAFÉ", District.Market=>"MARKET STREET",
                District.Station=>"CENTRAL STATION", _=>"LANTERN PIER"
            };

        void OpenMap(District? selected=null,bool inside=false)
        {
            var w=Week;
            if(w.Choosing || w.PassingShirt || w.Assessing || w.skillBook.activeSlot>=0) { Draw(); return; }
            int slot=w.slot;
            var guide=new GlasswaterGuide(w,catalogue,cityPack);
            var area=selected ?? guide.focus;
            body.Clear();
            scroll.scrollOffset=Vector2.zero;
            if(!inside) DistrictGuide(w,guide,area);
            else Option("BackToCity","‹    GLASSWATER     /     City map",()=>Explore(area));
            Meters();
            if(w.Matchday && area!=District.Stadium)
            {
                Text("MATCHDAY","academy-title");
                Text("Finish your fixture before making other plans.");
                Option("MapKickoff","Go to the stadium",()=>OpenMap(District.Stadium),true);
                return;
            }

            string title=VenueTitle(w,area);
            VisualElement room=null;
            if(inside)
            {
                Text(title,"city-title");
                room=new VisualElement {name="Interior"};
                room.AddToClassList("interior");
                var painting=HomeArt(area);
                painting.StretchToParentSize();
                room.Add(painting);
                if(area==District.Pier) Atmosphere(painting,guide.weather,w.Period,true);
                body.Add(room);
                Text("Tap a marker   ·   Swipe to explore   ·   Pull down for city","map-key");
            }
            else Banner(title,Times[w.Period].ToUpperInvariant(),area);
            if(w.Matchday)
            {
                MatchdayActions(w,slot);
                if(inside) Furnish(room,area);
                return;
            }
            string hours=area switch {
                District.Ground=>"Morning duties   ·   Afternoon drills",
                District.Stadium=>"Fixture days   ·   Archive open daily",
                District.Cafe=>"Family supper   ·   Evenings",
                District.Pier=>"Promenade all day   ·   After Hours at night",
                District.Station=>"Afternoon departures   ·   Passes by trip",
                District.Market=>"Open all day   ·   Camera and housing",
                _=>"Open all day   ·   Rest in a free slot"
            };
            Text(hours,"city-meta");
            if(guide.At(area) is CityPerson visitor)
            {
                var row=new VisualElement();
                row.AddToClassList("visitor-row");
                row.Add(CityScreen.Portrait(visitor));
                row.Add(new Label(visitor.name+"    /    "+visitor.job));
                body.Add(row);
            }
            if(guide.encounter?.area==area)
                Option("StreetMeet","?   "+guide.encounter.speaker+"   /   Say hello",()=>StreetPreview(guide.encounter,inside),true);
            if(guide.evening?.person is CityPerson person && GlasswaterGuide.Locate(person.place)==area)
            {
                EveningButton(guide.evening);
            }
            else
            {
                var today=LocalEvent.OnDay(w.Day);
                int previous=w.locals.Last(area);
                if(guide.local?.area==area)
                {
                    var local=guide.local;
                    string quote=previous==0 ? local.line : previous>0 ? local.returned : local.missed;
                    Text(local.host+"   /   “"+quote+"”","city-beat");
                    Option("LocalEvent",local.title+"   ·   This "+Times[w.Period].ToLowerInvariant(),()=>{
                        if(w==Week && w.slot==slot && w.LocalNow==local) Draw(local.session);
                    },true);
                }
                else
                {
                    if(today.area==area && w.Period<today.period && w.Signed && !w.Resting && !w.ReturnDue)
                        Text(Times[today.period]+"   /   "+today.title+" with "+today.host,"city-tag");
                    if(previous!=0)
                    {
                        var past=LocalEvent.OnDay((Math.Abs(previous)-1)/3%7);
                        Text((previous<0 ? "Expired" : "Joined")+"   /   "+past.title+" with "+past.host,"city-tag");
                    }
                }
                LocalConversation(area,title,guide);
            }
            foreach(var e in guide.visits)
                if(GlasswaterGuide.Locate(e.location)==area)
                    Option("Story"+e.id,e.location+"   /   "+e.title,()=>Invitation(e,slot));
            if(guide.outing is LifeEvent outing && (GlasswaterGuide.Locate(outing.place)==area || area==District.Station))
            {
                string travel=Array.Exists(outing.routes,r=>w.Journey(r)==JourneyKind.Travel) ?
                    "Distant option uses this afternoon and evening." :
                    Array.Exists(outing.routes,r=>w.Journey(r)==JourneyKind.Pass) ?
                    "Your pass saves the evening on the distant route." : "One afternoon. No extra travel time.";
                Text(travel,"city-tag");
                Option("MapOuting",outing.place+"   /   "+outing.title,()=>LifeVisit(outing),true);
            }

            void Activity(int id,string label)
            {
                if(!w.Offered(id)) return;
                int cost=AcademyWeek.Sessions[id].cost;
                Option("MapSession"+id,label+"   /   "+(-cost).ToString("+0;-0;0")+" energy",()=>{
                    if(w==Week && slot==w.slot && w.Available(id)) Draw(id);
                }).SetEnabled(w.Available(id));
            }
            switch(area)
            {
                case District.Home:
                    Activity(0,"Full rest");
                    if(w.ReturnDue) Activity(1,"Return session");
                    if(w.apartment && w.lifestyle.Owns(LifestyleItem.Cinema)) Activity(11,"Home screening");
                    else if(w.cameraOwned) Activity(11,"Home film review");
                    if(!w.apartment && w.lifestyle.Owns(LifestyleItem.DiningRoom)) Activity(12,"Host family supper");
                    Option("MapFamily","Family and legacy",Family);
                    if(w.Signed) Option("MapHousing","Housing and weekly costs",Budget);
                    break;
                case District.Stadium:
                    Text(WeekCup(w) is CupDraw tie ? tie.Stage+"   /   "+tie.Rival : (w.Away ? "Next away   /   " : "Next home   /   ")+ClubName(w.Opponent),"city-tag");
                    Option("MapLeague","Fixtures and standings",League);
                    if(w.Signed) Option("MapHonours","Visit the trophy room",Honours);
                    if(w.callbacks.Count>0 || !string.IsNullOrEmpty(w.parentStory))
                        Option("MapMemories","Match memories",MatchMemories);
                    break;
                case District.Ground:
                    if(w.Resting) Text("Medical rest. Film review is available in a free afternoon or evening.");
                    if(guide.club!=null) Option("MapClub",guide.club.title,()=>ClubVisit(w,slot,guide.club));
                    if(w.IntakeOpen) Option("MapTrial","Academy trial",Intake);
                    if(w.ReturnDue) Activity(1,"Return session");
                    else for(int id=1;id<AcademyWeek.Sessions.Length;id++)
                        if(id!=12) Activity(id,AcademyWeek.Sessions[id].name);
                    Option("MapLocker","Techniques",Locker);
                    break;
                case District.Market:
                    if(w.Signed) Option("MapAgent","Visit your agent",AgentDesk);
                    if(w.Signed) Option("MapStyle","Lifestyle   /   Shop the collection",LifestyleHub);
                    if(w.Signed) Option("MapShop","Browse goods and prices",Budget);
                    if(w.Window && !w.OpenTraining) Option("MapAgent","Agent   /   Contract offers",Contracts);
                    break;
                case District.Cafe:
                    if(w.Offered(12))
                    {
                        var dinner=w.Preview(12);
                        if(dinner!=null) Text($"Bring a dish to the family table. Free supper   ·   +{dinner.family-w.family} family bond","city-tag");
                        Activity(12,"Family dinner");
                    }
                    else Text(w.ReturnDue ? "Finish your return session first." : "Come back this evening for the family table.");
                    break;
                case District.Pier:
                    if(guide.evening?.person==null) Text("Evening invitations appear when someone has plans.");
                    else if(GlasswaterGuide.Locate(guide.evening.person.place)!=area)
                        Option("FindEvening","Tonight   /   "+guide.evening.person.place,()=>OpenMap(GlasswaterGuide.Locate(guide.evening.person.place)));
                    if(!w.ReturnDue) Activity(1,"Recovery walk");
                    break;
                case District.Station:
                    if(guide.outing==null) Text("No personal journeys scheduled for this slot.");
                    if(w.Signed) Option("MapTravel","Travel and balance",Budget);
                    break;
            }
            if(inside) Furnish(room,area);
        }

        void DistrictGuide(AcademyWeek w,GlasswaterGuide guide,District area)
        {
            Text($"{Days[w.Day].ToUpperInvariant()}   /   {Times[w.Period].ToUpperInvariant()}     ·     {w.credits} CR","city-meta");
            Text("GLASSWATER","city-title");
            var map=new VisualElement { name="Waterfront" };
            map.AddToClassList("waterfront");
            body.Add(map);
            var image=new Image { image=Resources.Load<Texture2D>("Glasswater/City"),scaleMode=ScaleMode.ScaleAndCrop };
            image.StretchToParentSize();
            map.Add(image);
            var tint=new VisualElement { pickingMode=PickingMode.Ignore };
            tint.StretchToParentSize();
            Color sky=w.Period==2 ? new Color32(28,10,76,125) :
                w.Period==0 ? new Color32(255,162,59,25) : new Color32(5,29,54,18);
            tint.style.backgroundColor=sky;
            map.Add(tint);
            Atmosphere(tint,guide.weather,w.Period);

            void Pin(District district,string label,int x,int y)
            {
                var button=new Button(()=>OpenMap(district)) {name="Pin"+district,text=label};
                button.AddToClassList("map-pin");
                button.EnableInClassList("selected",area==district);
                button.style.left=Length.Percent(x);
                button.style.top=Length.Percent(y);
                map.Add(button);
                if(guide.Highlight(district) || w.Matchday && district==District.Stadium)
                {
                    var marker=new Label(guide.encounter?.area==district ? "?" : "!") {pickingMode=PickingMode.Ignore};
                    marker.AddToClassList("map-event");
                    button.Add(marker);
                    if(PlayerPrefs.GetInt("Touchline.Menu.ReduceMotion",0)==0)
                    {
                        bool lit=false;
                        marker.schedule.Execute(()=>marker.EnableInClassList("lit",lit=!lit)).Every(900);
                    }
                }
            }
            Pin(District.Market,"SHOPS",17,14);
            Pin(District.Pier,"PIER",50,16);
            Pin(District.Cafe,"CAFÉ",83,24);
            Pin(District.Stadium,"STADIUM",17,47);
            Pin(District.Station,"STATION",56,47);
            Pin(District.Home,w.apartment ? "FLAT" : "HOME",33,82);
            Pin(District.Ground,"TRAINING",83,78);
            Text("!   Event    ?   Chance meeting    ·    "+Outlook(guide.weather),"map-key");
        }
    }
}
