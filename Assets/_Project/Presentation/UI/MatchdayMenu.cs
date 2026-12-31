using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed class MatchdayMenu
    {
        const string MotionKey = "Touchline.Menu.ReduceMotion";
        readonly VisualElement home = new() { name = "Home" };
        readonly VisualElement gallery = new() { name = "Gallery" };
        readonly VisualElement settings = new() { name = "Preferences" };
        readonly VisualElement stage = new();
        bool reduced = PlayerPrefs.GetInt(MotionKey, 0) != 0;
        bool leaving;
        readonly VisualElement[] groups;
        readonly MatchdayEffects effects;

        public MatchdayMenu(VisualElement root, Action<string> navigate, MatchAudio sound)
        {
            if(!AcademySave.Return) AcademySave.RestoreSlot();
            var slots=new VisualElement {name="CareerSlots"};
            groups = new[] { home, gallery, settings, slots };
            root.AddToClassList("matchday");
            stage.AddToClassList("poster");
            root.Add(stage);
            // Fit the whole title and ball inside the safe area even on shorter phones.
            root.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                float width = Mathf.Min(root.contentRect.width, root.contentRect.height * 864 / 1821);
                stage.style.width = width;
                foreach (var group in groups)
                    group.style.width = Mathf.Min(root.contentRect.width, Mathf.Max(width, 340));
            });
            foreach (var group in groups)
            {
                group.AddToClassList("actions");
                stage.Add(group);
            }

            void Open(string scene)
            {
                if (leaving) return;
                leaving = true;
                if (reduced) navigate(scene);
                else
                {
                    stage.AddToClassList("leaving");
                    stage.schedule.Execute(() => navigate(scene)).StartingIn(150);
                }
            }

            Label careerLabel=null,slotsLabel=null;
            var sheet=JsonUtility.FromJson<SquadSheet>(Resources.Load<TextAsset>("Glasswater/SquadRecords").text);
            string SlotTitle()=>AcademySave.Legacy ? "Career slots   ·   Classic" :
                PlayerPrefs.HasKey(AcademySave.Key) ? $"Career slots   ·   0{AcademySave.Slot}" : "Career slots";
            void Careers()
            {
                slots.Clear();
                slots.Add(new Label("CAREER SLOTS"));
                for(int n=1;n<=AcademySave.SlotCount;n++)
                {
                    int slot=n;
                    string key=AcademySave.SlotKey(slot);
                    var button=new Button(()=>{
                        AcademySave.Legacy=false;
                        AcademySave.Slot=slot;
                        Academy();
                    }) {name="CareerSlot"+slot};
                    string title="New career", detail="Create your player    ›";
                    if(PlayerPrefs.HasKey(key))
                    {
                        try
                        {
                            var data=AcademySave.Read(sheet,key);
                            var w=data.week;
                            title=w.Signed ? w.Team(0) : string.IsNullOrEmpty(w.offerCountry) ? "Choose your nation" : "Choose a club";
                            detail=w.Signed ? $"Season {w.Season}   ·   Week {w.Week}   ·   Age {w.Age}" : string.IsNullOrEmpty(w.offerCountry) ? "Choose your nation" : "Review offers";
                            if(!string.IsNullOrEmpty(data.identityV1.display))
                            {
                                detail=w.Signed ? title+"   ·   S"+w.Season+" / W"+w.Week : detail;
                                title=data.identityV1.display;
                            }
                            if(!string.IsNullOrEmpty(data.fixture)) detail="Resume match";
                        }
                        catch(Exception ex)
                        {
                            Debug.LogWarning($"Cannot preview slot {slot}: {ex.Message}");
                            title="Save unavailable"; detail="Data preserved";
                            button.SetEnabled(false);
                        }
                    }
                    button.Add(new Label($"0{slot}    {title}") {pickingMode=PickingMode.Ignore});
                    var subtitle=new Label(detail) {pickingMode=PickingMode.Ignore};
                    subtitle.AddToClassList("slot-detail");
                    button.Add(subtitle);
                    button.EnableInClassList("selected-slot",!AcademySave.Legacy && AcademySave.Slot==slot);
                    slots.Add(button);
                }
                slots.Add(new Button(()=>Show(home)){name="CloseSlots",text="‹   Main menu"});
                Show(slots);
            }
            string CareerTitle()=>PlayerPrefs.HasKey(AcademySave.Key) ? "CONTINUE CAREER" : "START CAREER";
            void Academy()
            {
                AcademySave loaded;
                try { loaded=AcademySave.Load(sheet); }
                catch(Exception ex)
                {
                    Debug.LogWarning("Cannot read career: "+ex.Message);
                    Careers();
                    return;
                }
                AcademySave.RememberSlot();
                effects.SetMotion(false);
                stage.style.display=DisplayStyle.None;
                new AcademyHub(root,()=>Open("InteractiveMoment3D"),()=>{
                    stage.style.display=DisplayStyle.Flex;
                    AcademySave.RestoreSlot();
                    careerLabel.text=CareerTitle();
                    slotsLabel.text=SlotTitle();
                    effects.SetMotion(!reduced);
                    Show(home);
                },loaded);
            }
            careerLabel=Add(home,"Academy",CareerTitle(),Academy,true);
            slotsLabel=Add(home,"SaveSlots",SlotTitle(),Careers);
            Add(gallery,"MatchReview","Match review   /   18 scenarios",()=>{
                if(leaving) return;
                MatchScreen.OpenReview=true;
                Open("InteractiveMoment3D");
            });
            Add(gallery, "InteractiveMoment3D", "Play 11 v 11", () => Open("InteractiveMoment3D"));
            Add(gallery, "Match2D", "Explore demo", () => Open("Match2D"));
            Add(gallery, "CityStories", "After Hours", () =>
            {
                effects.SetMotion(false);
                stage.style.display = DisplayStyle.None;
                new CityScreen(root, () =>
                {
                    stage.style.display = DisplayStyle.Flex;
                    effects.SetMotion(!reduced);
                    Show(home);
                });
            });
            Add(home, "SceneGallery", "Training Ground", () => Show(gallery));
            Add(home, "Settings", "Settings", () => Show(settings));
            Add(gallery, "CharacterCreator", "Character creator", () => Open("CharacterCreator"));
            Add(gallery, "CloseGallery", "Back", () => Show(home));
            Label motion = null;
            motion = Add(settings, "Motion", MotionLabel(), ToggleMotion);
            string MusicTitle() => sound.Music ? "Music   ON" : "Music   OFF";
            string EffectsTitle() => sound.Effects ? "Effects   ON" : "Effects   OFF";
            Label music = null, effectsLabel = null;
            music = Add(settings,"Music",MusicTitle(),() => { sound.ToggleMusic(); music.text = MusicTitle(); });
            effectsLabel = Add(settings,"Effects",EffectsTitle(),() => { sound.ToggleEffects(); effectsLabel.text = EffectsTitle(); });
            Add(settings, "CloseSettings", "Back", () => Show(home));
            effects = new MatchdayEffects(stage, home, home.Q("KickoffFace"));
            effects.SetMotion(!reduced);
            Show(home);

            if(AcademySave.Return) { AcademySave.Return=false; Academy(); }

            string MotionLabel() => reduced ? "Menu motion   OFF" : "Menu motion   ON";
            void ToggleMotion()
            {
                reduced = !reduced;
                effects.SetMotion(!reduced);
                motion.text = MotionLabel();
                PlayerPrefs.SetInt(MotionKey, reduced ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        void Show(VisualElement active)
        {
            if (leaving) return;
            foreach (var group in groups)
            {
                group.style.display = group == active ? DisplayStyle.Flex : DisplayStyle.None;
                group.EnableInClassList("enter", !reduced && group == active);
            }
            active.schedule.Execute(() => active.RemoveFromClassList("enter")).StartingIn(35);
        }

        Label Add(VisualElement parent, string id, string title, Action click, bool primary = false)
        {
            var button = new Button(click) { name = id };
            button.AddToClassList(primary ? "kickoff" : "option");
            var face = new VisualElement { pickingMode = PickingMode.Ignore };
            if (primary) face.name = "KickoffFace";
            face.StretchToParentSize();
            face.generateVisualContent += ctx => Paint(ctx, id, primary);
            // Keep the text in front of the illustrated face.
            button.Add(face);
            var highlight = new VisualElement { pickingMode = PickingMode.Ignore };
            highlight.AddToClassList("press");
            highlight.StretchToParentSize();
            highlight.generateVisualContent += ctx =>
            {
                var p = ctx.painter2D;
                p.fillColor = primary ? Color.white : new Color32(0, 181, 191, 255);
                Outline(p, ctx.visualElement.contentRect);
                p.Fill();
            };
            button.Add(highlight);
            var label = new Label(title) { pickingMode = PickingMode.Ignore };
            button.Add(label);
            parent.Add(button);
            return label;
        }

        static void Outline(Painter2D p, Rect rect)
        {
            float w = rect.width, h = rect.height, y = h / 2;
            p.BeginPath();
            p.MoveTo(new Vector2(y, 1)); p.LineTo(new Vector2(w-2, 1));
            p.LineTo(new Vector2(w-y, h-1)); p.LineTo(new Vector2(2, h-1));
            p.ClosePath();
        }

        void Paint(MeshGenerationContext ctx, string id, bool primary)
        {
            var p = ctx.painter2D;
            var rect = ctx.visualElement.contentRect;
            float w = rect.width, h = rect.height, y = h / 2, x = 43;
            Color ink = new Color32(3, 21, 42, 255);
            Color cyan = new Color32(0, 227, 225, 255);
            Color accent = new Color32(236, 255, 26, 255);
            Color pen = primary ? ink : Color.white;
            p.fillColor = primary ? accent : ink;
            p.strokeColor = primary ? accent : cyan;
            p.lineWidth = 1.5f;
            Outline(p, rect); p.Fill(); p.Stroke();

            if (primary) effects.Shine(p, w, h);
            p.lineWidth = 2;
            p.strokeColor = primary ? ink : cyan;
            p.BeginPath(); p.MoveTo(new Vector2(73, 9)); p.LineTo(new Vector2(59, h-9)); p.Stroke();
            p.strokeColor = p.fillColor = pen;
            void Dot(float radius)
            {
                p.BeginPath(); p.Arc(new Vector2(x,y), radius, 0, 360); p.Stroke();
            }
            if (id == "Settings" || id == "Motion")
            {
                Dot(8); Dot(3);
                for (int i = 0; i < 8; i++)
                {
                    float a = Mathf.PI * i / 4;
                    var v = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    p.BeginPath(); p.MoveTo(new Vector2(x,y)+v*8); p.LineTo(new Vector2(x,y)+v*11); p.Stroke();
                }
            }
            else if (id == "SaveSlots")
            {
                for(int i=-1;i<=1;i++)
                {
                    p.BeginPath(); p.MoveTo(new Vector2(x-9,y+i*7)); p.LineTo(new Vector2(x+9,y+i*7)); p.Stroke();
                }
            }
            else if (id == "SceneGallery")
            {
                for (int i = 0; i < 4; i++)
                {
                    var corner = new Vector2(x-9+i%2*11, y-9+i/2*11);
                    p.BeginPath(); p.MoveTo(corner); p.LineTo(corner+Vector2.right*7);
                    p.LineTo(corner+Vector2.one*7); p.LineTo(corner+Vector2.up*7);
                    p.ClosePath(); p.Fill();
                }
            }
            else
            {
                float d = id.StartsWith("Close", StringComparison.Ordinal) ? -8 : primary ? 12 : 8;
                p.BeginPath(); p.MoveTo(new Vector2(x-d*.6f,y-d)); p.LineTo(new Vector2(x+d,y));
                p.LineTo(new Vector2(x-d*.6f,y+d)); p.ClosePath(); p.Fill();
            }
        }
    }
}
