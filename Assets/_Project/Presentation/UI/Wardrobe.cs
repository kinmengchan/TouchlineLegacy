using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        ClubStrip HomeStrip => Week.Signed ? ClubStrip.Home(Week.Team(0)) : default;

        enum Attire { OffDuty, Training, Match }

        static Attire OutfitAt(District area) => area switch {
            District.Ground=>Attire.Training,
            District.Stadium=>Attire.Match,
            _=>Attire.OffDuty
        };

        static string OutfitName(Attire context,PlayerIdentity identity,bool jacket)
        {
            if(context==Attire.OffDuty)
            {
                if(jacket) return "Varsity jacket";
                if(identity.casual==1) return "Coral tee";
                if(identity.casual==2) return "Sage tee";
            }
            if(context==Attire.Training && !identity.style.trainInKit) return "Training pullover";
            return identity.style.longSleeves ? "Long sleeves" : "Short sleeves";
        }

        void ShowOutfit(Portrait portrait,Attire context,bool full) =>
            ShowOutfit(portrait,context,full,save.identityV1,Week.lifestyle.Wears(LifestyleItem.Jacket));

        void ShowOutfit(Portrait portrait,Attire context,bool full,PlayerIdentity player,bool jacket,bool away=false,bool fixture=false)
        {
            bool street=context==Attire.OffDuty && (jacket || player.casual>0);
            string asset=street ? (jacket ? "Varsity07" : "Street07") : player.style.Model(context==Attire.Training);
            var strip=away ? HomeStrip.Away : HomeStrip;
            if(fixture && Week.Signed)
            {
                var cup=Week.CupToday;
                if(cup==null && Week.International) strip=default;
                else if(cup?.Away??Week.Away)
                    strip=HomeStrip.Visiting(ClubStrip.Home(cup?.Rival??Week.Team(Week.Opponent)));
            }
            portrait.Show(save.Look,Week.Age,full,player.style,street ? player.casual : 0,asset,
                !street && context!=Attire.Training && Week.lifestyle.Wears(LifestyleItem.Boots),strip);
        }

        void OutfitLine(Attire context)
        {
            var kit=save.identityV1;
            if(!save.wardrobeV1 && !kit.created && !Week.lifestyle.Wears(LifestyleItem.Jacket)) return;
            var strip=new VisualElement { name="EventOutfit",pickingMode=PickingMode.Ignore };
            body.Add(strip);
            ShowOutfit(new Portrait(strip,true),context,false);
            ProfileText(strip,kit.created ? kit.display : "No. 7","city-meta");
            ProfileText(strip,OutfitName(context,kit,Week.lifestyle.Wears(LifestyleItem.Jacket)),"city-tag");
        }

        void Wardrobe(Action back)
        {
            var w=Week;
            var draft=save.identityV1;
            int slot=w.slot,revision=w.lifeRevision;
            bool owned=w.lifestyle.Owns(LifestyleItem.Jacket);
            bool equipped=w.lifestyle.Wears(LifestyleItem.Jacket);
            bool jacket=equipped,away=false;
            var context=Attire.OffDuty;
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            if(w.Signed)
            {
                var club=new VisualElement();
                club.style.flexDirection=FlexDirection.Row;
                club.style.alignItems=Align.Center;
                body.Add(club);
                club.Add(Crest(w.Team(0)));
                ProfileText(club,"   "+w.Team(0)+$"    /    {save.identityV1.style.Number:00}","city-meta");
            }
            else Text($"MY PLAYER    /    {save.identityV1.style.Number:00}","city-meta");
            Text("Wardrobe","academy-title");
            var tabs=new VisualElement(); tabs.AddToClassList("look-row"); body.Add(tabs);
            var portrait=new Portrait(body);
            var title=ProfileText(body,"","city-name");
            var note=ProfileText(body,"","city-tag");
            var choices=new VisualElement(); body.Add(choices);
            var actions=new VisualElement(); actions.AddToClassList("look-row"); body.Add(actions);
            actions.Add(Option("CancelWardrobe","Cancel",back));
            var confirm=Option("SaveWardrobe","Save outfits",()=>{
                if(w!=Week || slot!=w.slot || !string.IsNullOrEmpty(save.fixture)) return;
                if(jacket!=equipped && (!owned || !w.Shop(slot,revision,catalogue.lifestyle,LifestyleItem.Jacket))) return;
                save.identityV1=draft;
                save.wardrobeV1=true;
                save.Store(); back();
            },true);
            actions.Add(confirm);
            Text("Swipe to turn. Save applies all three outfits. Your attributes stay the same.","city-job");
            void Tab(Attire value,string label) =>
                tabs.Add(Option("Wear"+value,label,()=>{ context=value; Refresh(); }));
            Tab(Attire.OffDuty,"Off duty"); Tab(Attire.Training,"Training"); Tab(Attire.Match,"Matchday");
            Refresh();

            void Refresh()
            {
                foreach(var button in tabs.Children())
                    button.EnableInClassList("active",button.name=="Wear"+context);
                choices.Clear();
                void Pick(string key,string label,bool selected,Action change)
                {
                    var button=Option(key,label,()=>{ change(); Refresh(); });
                    button.EnableInClassList("worn",selected);
                    choices.Add(button);
                }
                if(context==Attire.OffDuty)
                {
                    Pick("Coral","Coral tee   /   Joggers",!jacket && draft.casual==1,()=>{ jacket=false; draft.casual=1; });
                    Pick("Sage","Sage tee   /   Joggers",!jacket && draft.casual==2,()=>{ jacket=false; draft.casual=2; });
                    Pick("Varsity",owned ? "Varsity jacket" : "Varsity jacket   /   Preview",jacket,()=>jacket=true);
                    Pick("ClubCasual","Club kit",!jacket && draft.casual==0,()=>{ jacket=false; draft.casual=0; });
                }
                else if(context==Attire.Training)
                {
                    Pick("Warmup","Warm-up pullover",!draft.style.trainInKit,()=>draft.style.trainInKit=false);
                    Pick("PracticeKit","Use match kit",draft.style.trainInKit,()=>draft.style.trainInKit=true);
                }
                else
                {
                    if(w.Signed) Pick("PreviewAway",away ? "View home kit   ›" : "View away kit   ›",false,()=>away=!away);
                    Pick("ShortKit","Short sleeves",!draft.style.longSleeves,()=>draft.style.longSleeves=false);
                    Pick("LongKit","Long sleeves",draft.style.longSleeves,()=>draft.style.longSleeves=true);
                    if(!w.lifestyle.Wears(LifestyleItem.Boots))
                        Pick("SwitchTrim",draft.style.trim==0 ? "Gold trim   ›" : "Pearl trim   ›",false,
                            ()=>draft.style.trim=1-draft.style.trim);
                }
                bool preview=context==Attire.Match && w.Signed;
                title.text=(preview ? (away ? "Away   /   " : "Home   /   ") : "")+OutfitName(context,draft,jacket);
                bool locked=jacket && !owned;
                bool blocked=jacket!=equipped && !w.CanManageLife;
                note.text=locked ? "Preview only. Unlock the jacket in Lifestyle or pick a tee to save." :
                    blocked ? "Change the jacket on a free day." :
                    context==Attire.Training ? "Live drills and training sessions" :
                    context==Attire.Match ? (w.lifestyle.Wears(LifestyleItem.Boots) ? "Tide boots equipped" : "Academy trials and fixtures") :
                    "Player card and personal events";
                confirm.SetEnabled(!locked && !blocked);
                ShowOutfit(portrait,context,true,draft,jacket,preview && away);
            }
        }
    }
}
