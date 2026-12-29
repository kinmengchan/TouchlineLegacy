using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        static string Outlook(CityWeather sky) => sky switch {
            CityWeather.Breeze=>"Sea breeze", CityWeather.Mist=>"Harbour mist",
            CityWeather.Showers=>"Showers", _=>"Clear skies"
        };

        static void Atmosphere(VisualElement image,CityWeather weather,int period,bool pier=false)
        {
            var sky=new VisualElement {name="Atmosphere",pickingMode=PickingMode.Ignore};
            sky.StretchToParentSize();
            Color tint=weather switch {
                CityWeather.Showers=>new Color32(12,36,78,102),
                CityWeather.Mist=>new Color32(194,220,229,79),
                CityWeather.Breeze=>new Color32(13,123,157,29),
                _=>new Color32(255,207,115,14)
            };
            sky.style.backgroundColor=tint;
            image.Add(sky);
            bool still=PlayerPrefs.GetInt("Touchline.Menu.ReduceMotion",0)!=0;
            float time=0;
            if(!still)
                sky.schedule.Execute(()=>{
                    if(!sky.enabledInHierarchy) return;
                    time=Time.unscaledTime;
                    sky.MarkDirtyRepaint();
                }).Every(50);
            sky.generateVisualContent+=ctx=>{
                Vector2 size=sky.contentRect.size;
                if(size.x<=0 || size.y<=0) return;
                var pen=ctx.painter2D;
                if(weather==CityWeather.Showers)
                {
                    for(int layer=0;layer<2;layer++)
                    {
                        pen.lineWidth=layer==0 ? 1 : 1.6f;
                        pen.strokeColor=new Color(.82f,.93f,1,layer==0 ? .32f : .55f);
                        pen.BeginPath();
                        // Repeatable scatter without touching Unity's global random state.
                        uint state=(uint)(73+layer);
                        int count=pier ? 22 : 108;
                        for(int i=0;i<count;i++)
                        {
                            state=unchecked(state*1664525u+1013904223u);
                            float y=Mathf.Repeat((state>>16)/65536f+time*(.68f+layer*.3f),1);
                            state=unchecked(state*1664525u+1013904223u);
                            float x=Mathf.Repeat((state>>16)/65536f-y*.13f,1);
                            var start=new Vector2(x*size.x,y*size.y);
                            pen.MoveTo(start);
                            pen.LineTo(start+new Vector2(-3,9)*(1+layer*.6f));
                        }
                        pen.Stroke();
                    }
                    return;
                }
                if(weather==CityWeather.Mist)
                {
                    pen.fillColor=new Color(.9f,.97f,1,.025f);
                    for(int i=0;i<24;i++)
                    {
                        float x=Mathf.Repeat(i*.3983f+time*.016f,1.5f)-.25f;
                        pen.BeginPath();
                        pen.Arc(new Vector2(x*size.x,size.y*(.2f+i%4*.112f)),size.y*.38f,0,360);
                        pen.Fill();
                    }
                }
                // Reflections follow the painted water. Never place birds inside the pier shelter.
                for(int i=0;i<18;i++)
                {
                    float sparkle=.5f+.5f*Mathf.Sin(time*2.6f+i*9);
                    float x=pier ? .08f+i*.022f : .45f+i*.019f;
                    float y=pier ? .46f+i%4*.014f : .195f+i%3*.013f;
                    var point=new Vector2(x*size.x,y*size.y);
                    pen.strokeColor=new Color(1,.97f,.77f,sparkle*.84f);
                    pen.lineWidth=1.6f;
                    pen.BeginPath(); pen.MoveTo(point);
                    pen.LineTo(point+Vector2.right*(2+sparkle*9)); pen.Stroke();
                }
                if(pier || period==2) return;
                pen.strokeColor=new Color(.02f,.13f,.26f,.85f);
                pen.lineWidth=1.8f;
                pen.BeginPath();
                float speed=weather==CityWeather.Breeze ? .096f : .047f;
                for(int i=0;i<6;i++)
                {
                    float x=Mathf.Repeat(.08f+i*.333f+(i%2)*.04f+time*speed,1);
                    var point=new Vector2(x*size.x,(.067f+i%3*.028f)*size.y);
                    float lift=2+Mathf.Sin(time*5+i)*2;
                    pen.MoveTo(point+new Vector2(-8,-lift)); pen.LineTo(point);
                    pen.LineTo(point+new Vector2(8,-lift));
                }
                pen.Stroke();
            };
        }

        void StreetPreview(StreetEncounter scene,bool inside)
        {
            var w=Week;
            var after=w.Preview(scene.session);
            if(after==null) { OpenMap(scene.area,inside); return; }
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            Option("StreetBack","‹    Keep exploring",()=>OpenMap(scene.area,inside));
            Conversation(scene.person?.name ?? scene.speaker,scene.Returning ? "BACK TOGETHER" : "CHANCE MEETING",
                scene.area,OutfitAt(scene.area),scene.Returning ? Reaction.Warm : Reaction.Listening,scene.person,Neighbour(scene.area,w.apartment));
            if(scene.person!=null) Text(scene.person.job,"city-meta");
            Dialogue(scene.line);
            Text("Free   ·   Uses this afternoon. Other plans for this slot will close.","city-tag");
            void Choice(bool other,AcademyWeek forecast)
            {
                int id=other ? scene.AlternativeSession : scene.session;
                string activity=AcademyWeek.Sessions[id].name;
                Text(activity.ToUpperInvariant()+"    /    "+(forecast==null ? "Unavailable" :
                    $"Energy {w.energy} → {forecast.energy}    Fatigue {w.fatigue} → {forecast.fatigue}"),"city-meta");
                Option(other ? "StreetOther" : "StreetJoin",other ? scene.Alternative : scene.reply,()=>{
                    if(w!=Week || !string.IsNullOrEmpty(save.fixture) || !scene.Join(w,catalogue,cityPack,other)) return;
                    save.Store();
                    if(!scene.HasStory) { Draw(); return; }
                    body.Clear(); scroll.scrollOffset=Vector2.zero;
                    Conversation(scene.speaker,activity.ToUpperInvariant(),scene.area,OutfitAt(scene.area),
                        other ? Reaction.Determined : Reaction.Warm,scene.person,Neighbour(scene.area,w.apartment));
                    Dialogue(scene.Answer(other));
                    Meters();
                    Option("StreetDone","Continue to evening",()=>Draw(),true);
                },!other).SetEnabled(forecast!=null);
            }
            Choice(false,after);
            if(scene.Alternative!=null) Choice(true,w.Preview(scene.AlternativeSession));
            Option("StreetLeave","Maybe another time",()=>OpenMap(scene.area,inside));
        }
    }
}
