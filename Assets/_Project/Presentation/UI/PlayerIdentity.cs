using System;
using System.Text;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    [Serializable]
    internal struct MatchStyle
    {
        public int build,trim,shirtNumber;
        public int Number => shirtNumber is >=1 and <=99 ? shirtNumber : 7;

        public string ApplyNumber(string text) => Number==7 ? text : text?.Replace("No. 7","No. "+Number);

        // Match actor IDs stay stable for careers and recorded matches.
        public int ShirtFor(int actor)
        {
            if(actor==7) return Number;
            int shirt=FullMatch.ShirtNumber(actor);
            bool teammate=actor is >=1 and <=11 or >=23 and <=27;
            return teammate && shirt==Number ? 7 : shirt;
        }
        public bool longSleeves,trainInKit;
        public string Model(bool training) => training && !trainInKit ? "Drill07" :
            longSleeves ? "Sleeves07" : "Glasswater07";
    }

    [Serializable]
    internal struct PlayerIdentity
    {
        public bool created;
        public string display,shirt;
        public int ambition,casual;
        public MatchStyle style;

        public string Summary(AcademyWeek week) =>
            (created ? display+"    /    " : "")+$"{style.Number:00}   RW    ·    "+(week.PreferredFoot=="L" ? "Left" : "Right")+" foot";

        public string Goal(AcademyWeek w) => ambition switch
        {
            1 => w.room.captain ? "Club captain  ✓" : "Captain my club",
            2 => w.goals>0 ? "First club goal  ✓" : "Score my first goal",
            _ => w.national?.caps>0 ? "International debut  ✓" : "Earn my first cap"
        };

        // Keep user text single-line and out of UI Toolkit rich-text markup.
        public static string Clean(string raw)
        {
            var result=new StringBuilder();
            foreach(char ch in raw)
                if(char.IsLetterOrDigit(ch) || ch==' ' || ch=='-' || ch=='\'' || ch=='’' ||
                    char.GetUnicodeCategory(ch)==System.Globalization.UnicodeCategory.NonSpacingMark)
                    result.Append(ch);
            return result.ToString().Trim();
        }
    }

    internal sealed partial class AcademyHub
    {
        void Identity(Action back,bool creating=false)
        {
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            var w=Week;
            var draft=save.identityV1;
            string look=save.Look;
            bool left=w.PreferredFoot=="L";
            bool locked=w.Signed && !string.IsNullOrEmpty(w.preferredFootV1);
            bool jacket=w.lifestyle.Wears(LifestyleItem.Jacket);
            bool everyday=jacket || draft.casual!=0;
            Text(creating ? "01    /    CREATE YOUR PLAYER" : "PLAYER IDENTITY    /    GENERATION "+w.generation,"city-meta");
            var portrait=new Portrait(body);
            var badge=ProfileText(body,"","academy-title");
            var info=ProfileText(body,"","city-tag");

            VisualElement Row()
            {
                var line=new VisualElement();
                line.AddToClassList("look-row"); body.Add(line);
                return line;
            }
            TextField Input(VisualElement row,string id,string label,string initial,int length)
            {
                var box=new VisualElement(); box.AddToClassList("identity-input"); row.Add(box);
                ProfileText(box,label,"city-meta");
                var field=new TextField {name=id,maxLength=length,value=initial ?? ""};
                box.Add(field);
                return field;
            }
            var names=Row();
            var display=Input(names,"DisplayName","DISPLAY NAME",draft.display,18);
            var shirt=Input(names,"ShirtName","SHIRT NAME",draft.shirt,9);
            var number=Input(names,"ShirtNumber","NO. 1–99",draft.style.Number.ToString(),2);
            number.parent.style.flexGrow=.53f;
            var options=Row();
            Button confirm=null,foot=null,goal=null,build=null,trim=null,outfit=null;
            foot=Option("PreferredFoot","",()=>{ left=!left; Refresh(); });
            options.Add(foot); foot.SetEnabled(!locked);
            goal=Option("Ambition","",()=>{ draft.ambition=(draft.ambition+1)%3; Refresh(); });
            options.Add(goal);
            var styles=Row();
            build=Option("Physique","",()=>{ draft.style.build=(draft.style.build+1)%3; Refresh(); });
            trim=Option("KitTrim","",()=>{ everyday=false; draft.style.trim=1-draft.style.trim; Refresh(); });
            outfit=Option("Everyday","",()=>{
                draft.casual=(draft.casual+1)%3;
                everyday=draft.casual!=0;
                Refresh();
            });
            styles.Add(build); styles.Add(trim); styles.Add(outfit);
            outfit.SetEnabled(!jacket);
            if(creating) Option("EditFace","Face & hair   ›",()=>{
                // Keep the fields and portrait alive while the nested studio is open.
                foreach(var child in body.Children()) child.style.display=DisplayStyle.None;
                var studio=new VisualElement();
                body.Add(studio);
                scroll.scrollOffset=Vector2.zero;
                void Return()
                {
                    studio.RemoveFromHierarchy();
                    foreach(var child in body.Children()) child.style.display=StyleKeyword.Null;
                    scroll.scrollOffset=Vector2.zero;
                    Refresh();
                }
                Studio(studio,look,w.Age,null,code=>{ look=code; Return(); },Return,false,draft.style,HomeStrip);
            });
            var actions=Row();
            actions.Add(Option("CancelIdentity",creating ? "Use defaults" : "Cancel",back));
            confirm=Option("SaveIdentity",creating ? "Choose nation  ›" : "Save player",()=>{
                if(!ValidNumber() || w!=Week || !string.IsNullOrEmpty(save.fixture)) return;
                draft.style.shirtNumber=int.Parse(number.value);
                draft.display=Display();
                draft.shirt=Shirt();
                draft.created=true;
                if(!locked) w.preferredFootV1=left ? "L" : "R";
                save.identityV1=draft; save.lookV1=look; save.Store(); back();
            },true);
            actions.Add(confirm);
            Text("Swipe to turn. You start as a right winger. "+
                (locked ? "Your preferred foot is fixed." : "Choose your preferred foot before signing.")+
                (creating ? " You can change your kit on the next screen." : " Tide boots override kit trim."),"city-job");
            display.RegisterValueChangedCallback(_=>Caption());
            number.RegisterValueChangedCallback(_=>Refresh());
            shirt.RegisterValueChangedCallback(_=>Caption());
            Refresh();

            string Display()
            {
                var value=PlayerIdentity.Clean(display.value);
                return value=="" ? "Academy winger" : value;
            }
            string Shirt()
            {
                var value=PlayerIdentity.Clean(shirt.value);
                if(value=="") value=PlayerIdentity.Clean(display.value);
                if(value=="") return "WINGER";
                return value.Substring(0,Math.Min(value.Length,9)).ToUpperInvariant();
            }
            bool ValidNumber() => int.TryParse(number.value,out int n) && n>=1 && n<=99;
            void Caption()
            {
                badge.text=Display();
                confirm.SetEnabled(ValidNumber());
                if(!ValidNumber()) { info.text="Choose a shirt number from 1 to 99"; return; }
                draft.style.shirtNumber=int.Parse(number.value);
                info.text=$"{draft.style.Number:00}   "+Shirt()+"   /   RW    ·    "+(everyday ? "Off duty" : "Match kit");
            }
            void Refresh()
            {
                Caption();
                foot.text="Foot   ·   "+(left ? "Left" : "Right");
                goal.text=draft.Goal(w);
                build.text=draft.style.build switch { 1=>"Lean",2=>"Broad",_=>"Athletic" };
                trim.text=draft.style.trim==1 ? "Pearl trim" : "Gold trim";
                outfit.text=jacket ? "Varsity" : draft.casual switch {1=>"Coral tee",2=>"Sage tee",_=>"Club kit"};
                portrait.Show(look,w.Age,true,draft.style,everyday ? draft.casual : 0,
                    everyday && jacket ? "Varsity07" : null,!everyday && w.lifestyle.Wears(LifestyleItem.Boots),HomeStrip);
            }
        }
    }
}
