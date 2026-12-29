using System;
using System.Collections.Generic;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        // Left to right along the original 2:1 panorama.
        static readonly (District area,string label,int x,int y)[] stops={
            (District.Market,"SHOPS",12,22),(District.Stadium,"STADIUM",22,52),
            (District.Home,"HOME",36,86),(District.Station,"STATION",58,49),
            (District.Pier,"PIER",67,22),(District.Cafe,"CAFÉ",79,56),
            (District.Ground,"TRAINING",86,78)
        };
        VisualElement explorer;

        void CloseExplorer()
        {
            if(explorer==null) return;
            explorer.RemoveFromHierarchy();
            explorer=null;
            scroll.style.display=exit.style.display=DisplayStyle.Flex;
        }

        void Explore(District? selected=null)
        {
            var w=Week;
            if(w.Choosing || w.PassingShirt || w.Assessing || w.skillBook.activeSlot>=0) { Draw(); return; }
            var guide=new GlasswaterGuide(w,catalogue,cityPack);
            var focus=selected ?? guide.focus;
            body.Clear();
            scroll.style.display=DisplayStyle.None;
            explorer=new VisualElement {name="Explorer"};
            explorer.AddToClassList("explorer");
            page.Insert(page.IndexOf(dock),explorer);
            void Labelled(string value,string style)
            {
                var label=new Label(value);
                label.AddToClassList(style);
                explorer.Add(label);
            }
            Labelled($"{Days[w.Day].ToUpperInvariant()}   /   {Times[w.Period].ToUpperInvariant()}     ·     {w.credits} CR","city-meta");
            var skyline=new VisualElement();
            skyline.AddToClassList("skyline"); explorer.Add(skyline);
            var name=new Label("GLASSWATER"); name.AddToClassList("city-title"); skyline.Add(name);
            var weather=new Label(Outlook(guide.weather)); weather.AddToClassList("forecast"); skyline.Add(weather);
            var view=new VisualElement {name="CityViewport"};
            view.AddToClassList("city-window");
            explorer.Add(view);
            var world=new VisualElement();
            world.style.position=Position.Absolute;
            view.Add(world);
            var image=new Image {image=Resources.Load<Texture2D>("Glasswater/City"),scaleMode=ScaleMode.StretchToFill,
                tintColor=w.Period==2 ? new Color32(154,161,226,255) : w.Period==0 ? new Color32(255,230,193,255) : Color.white};
            image.StretchToParentSize();
            world.Add(image);
            Atmosphere(image,guide.weather,w.Period);
            int index=Array.FindIndex(stops,s=>s.area==focus);
            float zoom=1;
            Vector2 centre=new(stops[index].x*.01f,.5f);
            Vector2 size=default;
            var locator=new VisualElement();
            locator.AddToClassList("city-locator");
            explorer.Add(locator);
            var range=new VisualElement();
            range.AddToClassList("city-range");
            locator.Add(range);
            void Layout()
            {
                Vector2 bounds=view.contentRect.size;
                if(!(bounds.x>0 && bounds.y>0)) return;
                size=new Vector2(2,1)*(Mathf.Max(bounds.x/2,bounds.y,310)*zoom);
                var half=bounds/size*.5f;
                centre.x=Mathf.Clamp(centre.x,half.x,1-half.x);
                centre.y=Mathf.Clamp(centre.y,half.y,1-half.y);
                world.style.width=size.x; world.style.height=size.y;
                world.style.left=bounds.x*.5f-size.x*centre.x;
                world.style.top=bounds.y*.5f-size.y*centre.y;
                range.style.left=Length.Percent(100*(centre.x-half.x));
                range.style.width=Length.Percent(200*half.x);
            }
            view.RegisterCallback<GeometryChangedEvent>(_=>Layout());
            void Enter(District area)
            {
                CloseExplorer();
                OpenMap(area,true);
            }
            foreach(var stop in stops)
            {
                var area=stop.area;
                string label=area==District.Home && w.apartment ? "FLAT" : stop.label;
                bool live=guide.Highlight(area) || w.Matchday && area==District.Stadium;
                var pin=Marker(world,"Visit"+area,label,stop.x,stop.y,()=>Enter(area));
                pin.EnableInClassList("live",live);
                if(guide.At(area) is CityPerson visitor)
                {
                    var face=CityScreen.Portrait(visitor);
                    face.name="VisitorPortrait";
                    face.AddToClassList("visitor");
                    pin.Add(face);
                }
                if(live)
                {
                    var badge=new Label(guide.encounter?.area==area ? "?" : "!") {pickingMode=PickingMode.Ignore};
                    badge.AddToClassList("live-dot");
                    pin.Add(badge);
                }
            }
            Labelled("Drag or pinch    ·    !  Event    ?  Chance meeting","map-key");
            var visit=new Button(()=>Enter(stops[index].area)){name="VisitSelected"};
            var destination=new VisualElement {name="Destination"};
            destination.AddToClassList("city-tools");
            explorer.Add(destination);
            var detail=new Label();
            detail.AddToClassList("place-detail"); explorer.Add(detail);
            void RefreshVisit()
            {
                var stop=stops[index];
                string title=stop.area==District.Home && w.apartment ? "FLAT" : stop.label;
                visit.text="VISIT "+title;
                detail.text=w.Matchday ? (stop.area==District.Stadium ? "Matchday   ·   Kick-off" : "Play your fixture at the stadium first") :
                    guide.encounter?.area==stop.area ? "Chance meeting" :
                    guide.At(stop.area) is CityPerson guest ? guest.name+"   ·   "+guest.job :
                    guide.Highlight(stop.area) ? "Event available" : stop.area switch {
                        District.Home=>"Rest & family", District.Ground=>"Training & kit",
                        District.Stadium=>"Fixtures & archive", District.Pier=>"Walks & nightlife",
                        District.Cafe=>"Dinner & friends", District.Station=>"Routes & travel",
                        _=>"Shopping & housing"
                    };
            }
            RefreshVisit();
            Gestures(view,(delta,factor,anchor)=>{
                if(size.x<=0) return;
                float old=zoom;
                zoom=Mathf.Clamp(zoom*factor,1,2.5f);
                centre+=(anchor-view.worldBound.center)/size*(1-old/zoom)-delta/size;
                Layout();
                for(int i=0;i<stops.Length;i++)
                    if(Mathf.Abs(centre.x*100-stops[i].x)<Mathf.Abs(centre.x*100-stops[index].x)) index=i;
                RefreshVisit();
            },null);
            var bar=new VisualElement();
            bar.AddToClassList("city-tools");
            explorer.Add(bar);
            void Tool(string id,string label,Action act) => bar.Add(new Button(act){name=id,text=label});
            void Step(int direction)
            {
                index=(index+direction+stops.Length)%stops.Length;
                centre=new Vector2(stops[index].x,stops[index].y)*.01f;
                Layout(); RefreshVisit();
            }
            destination.Add(new Button(()=>Step(-1)){name="PreviousPlace",text="‹"});
            destination.Add(visit);
            destination.Add(new Button(()=>Step(1)){name="NextPlace",text="›"});
            Tool("CityGuide","CITY GUIDE",()=>{CloseExplorer(); OpenMap(stops[index].area);});
            Tool("ZoomOut","−",()=>{zoom=Mathf.Max(1,zoom-.5f); Layout();});
            Tool("ZoomIn","+",()=>{zoom=Mathf.Min(2.5f,zoom+.5f); Layout();});
        }

        static Button Marker(VisualElement stage,string id,string label,int x,int y,Action act)
        {
            var button=new Button(act){name=id,text=label,userData=act};
            button.AddToClassList("landmark");
            button.style.left=Length.Percent(x);
            button.style.top=Length.Percent(y);
            stage.Add(button);
            return button;
        }

        void Furnish(VisualElement room,District area)
        {
            void Spot(int x,int y,params (string id,string label)[] choices)
            {
                foreach(var (id,label) in choices)
                {
                    var option=body.Q<Button>(id);
                    if(option==null || !option.enabledSelf || option.userData is not Action act) continue;
                    Marker(room,"Touch"+id,label,x,y,act);
                    return;
                }
            }
            var talk=("VenueTalk","Talk");
            var meet=("CareerCity","Meet");
            var local=("LocalEvent","Join");
            var chance=("StreetMeet","Say hi");
            switch(area)
            {
                case District.Home:
                    Spot(29,52,meet,talk,("MapFamily","Family"));
                    Spot(77,76,("MapSession0","Rest"),("MapHousing","Rent"));
                    break;
                case District.Ground:
                    Spot(25,42,meet,chance,local,("MapClub","Coach"),talk);
                    Spot(80,70,("MapSession"+Week.Duty,"Train"),("MapLocker","Kit"));
                    break;
                case District.Stadium:
                    Spot(52,45,("CareerPlay","Play"),meet,chance,("MapOuting","Visit"),talk);
                    Spot(20,80,("MapLeague","Fixtures"));
                    break;
                case District.Market:
                    Spot(79,50,meet,chance,talk);
                    Spot(28,76,("MapShop","Shop"));
                    break;
                case District.Cafe:
                    Spot(22,46,meet,chance,talk);
                    Spot(68,74,local,("MapSession12","Dinner"),("MapOuting","Visit"));
                    break;
                case District.Pier:
                    Spot(23,71,meet,chance,local,talk);
                    Spot(78,72,("MapSession1","Walk"));
                    break;
                case District.Station:
                    Spot(26,62,meet,chance,talk);
                    Spot(78,68,("MapOuting","Routes"),("MapTravel","Pass"));
                    break;
            }
            Gestures(room,null,delta=>{
                if(delta.y>Mathf.Abs(delta.x)) Explore(area);
                else if(Mathf.Abs(delta.x)>Mathf.Abs(delta.y))
                {
                    int i=Array.FindIndex(stops,s=>s.area==area);
                    OpenMap(stops[(i+(delta.x<0 ? 1 : -1)+stops.Length)%stops.Length].area,true);
                }
            });
        }

        // Own the contact until release. A drag or pinch starting over a marker must never activate it.
        static void Gestures(VisualElement surface,Action<Vector2,float,Vector2> move,Action<Vector2> swipe,Action tap=null)
        {
            var touches=new Dictionary<int,Vector2>();
            Vector2 start=default;
            bool dragged=false,multi=false;
            surface.RegisterCallback<PointerDownEvent>(e=>{
                if(e.button!=0) return;
                e.StopImmediatePropagation();
                if(touches.Count==0) { start=e.position; dragged=multi=false; }
                else multi=true;
                touches[e.pointerId]=e.position;
                surface.CapturePointer(e.pointerId);
            },TrickleDown.TrickleDown);
            surface.RegisterCallback<PointerMoveEvent>(e=>{
                if(!touches.TryGetValue(e.pointerId,out var old)) return;
                e.StopImmediatePropagation();
                Vector2 point=e.position;
                touches[e.pointerId]=point;
                if((point-start).sqrMagnitude>64) dragged=true;
                if(touches.Count==1 && dragged) move?.Invoke(point-old,1,point);
                if(touches.Count!=2 || move==null) return;
                foreach(var other in touches)
                {
                    if(other.Key==e.pointerId) continue;
                    float distance=Vector2.Distance(old,other.Value);
                    if(distance>8) move((point-old)*.5f,Vector2.Distance(point,other.Value)/distance,(point+other.Value)*.5f);
                }
            },TrickleDown.TrickleDown);
            surface.RegisterCallback<PointerUpEvent>(e=>{
                if(!touches.Remove(e.pointerId)) return;
                e.StopImmediatePropagation();
                surface.ReleasePointer(e.pointerId);
                if(multi) return;
                Vector2 point=e.position,delta=point-start;
                if(delta.magnitude>=46) { swipe?.Invoke(delta); return; }
                if(dragged || delta.magnitude>8) return;
                if(tap!=null) { tap(); return; }
                foreach(var pin in surface.Query<Button>(className:"landmark").ToList())
                    if(pin.worldBound.Contains(point) && pin.worldBound.Contains(start))
                    {
                        ((Action)pin.userData)();
                        return;
                    }
            },TrickleDown.TrickleDown);
            surface.RegisterCallback<PointerCancelEvent>(e=>touches.Remove(e.pointerId));
            surface.RegisterCallback<PointerCaptureOutEvent>(e=>touches.Remove(e.pointerId));
        }
    }
}
