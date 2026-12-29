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
        public int build,trim;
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
            (created ? display+"    /    " : "")+"07   RW    ·    "+(week.PreferredFoot=="L" ? "Left" : "Right")+" foot";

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
        void Identity(Action back)
        {
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            var w=Week;
            var draft=save.identityV1;
            bool left=w.PreferredFoot=="L";
            bool locked=w.Signed && !string.IsNullOrEmpty(w.preferredFootV1);
            bool jacket=w.lifestyle.Wears(LifestyleItem.Jacket);
            bool everyday=jacket || draft.casual!=0;
            Text("PLAYER IDENTITY    /    GENERATION "+w.generation,"city-meta");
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
            var options=Row();
            Button foot=null,goal=null,build=null,trim=null,outfit=null;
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
            var actions=Row();
            actions.Add(Option("CancelIdentity","Cancel",back));
            actions.Add(Option("SaveIdentity","Save player",()=>{
                if(w!=Week || !string.IsNullOrEmpty(save.fixture)) return;
                draft.display=Display();
                draft.shirt=Shirt();
                draft.created=true;
                if(!locked) w.preferredFootV1=left ? "L" : "R";
                save.identityV1=draft; save.Store(); back();
            },true));
            Text("Swipe to turn. The first trial is for a right winger wearing 07. "+
                (locked ? "Your preferred foot is fixed." : "Choose your preferred foot before signing.")+
                " Tide boots override kit trim.","city-job");
            display.RegisterValueChangedCallback(_=>Caption());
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
            void Caption()
            {
                badge.text=Display();
                info.text="07   "+Shirt()+"   /   RW    ·    "+(everyday ? "Off duty" : "Match kit");
            }
            void Refresh()
            {
                Caption();
                foot.text="Foot   ·   "+(left ? "Left" : "Right");
                goal.text=draft.Goal(w);
                build.text=draft.style.build switch { 1=>"Lean",2=>"Broad",_=>"Athletic" };
                trim.text=draft.style.trim==1 ? "Pearl trim" : "Gold trim";
                outfit.text=jacket ? "Varsity" : draft.casual switch {1=>"Coral tee",2=>"Sage tee",_=>"Club kit"};
                portrait.Show(save.Look,w.Age,true,draft.style,everyday ? draft.casual : 0,
                    everyday && jacket ? "Varsity07" : null,!everyday && w.lifestyle.Wears(LifestyleItem.Boots),HomeStrip);
            }
        }
    }
}
