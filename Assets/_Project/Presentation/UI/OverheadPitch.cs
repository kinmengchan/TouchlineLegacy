using System;
using Touchline.Domain;
using Touchline.Gameplay;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    // Projects the latest fixed-tick state. Only No. 7 accepts manual steering.
    internal sealed class OverheadPitch
    {
        readonly GlasswaterFixture fixture;
        readonly Camera camera;
        readonly EyeView eye;
        readonly VisualElement screen;
        readonly Button viewToggle,replayShot,stopReplay;
        readonly System.Collections.Generic.List<BreakState> frames=new(240);
        double replayTick;
        float reactionLeft;
        readonly bool reducedMotion=PlayerPrefs.GetInt("Touchline.Menu.ReduceMotion",0)!=0;
        bool previousView;

        void SwitchView()
        {
            eye.SetView(!eye.Chase);
            viewToggle.text=eye.Chase ? "1ST PERSON" : "BEHIND";
            if (!eye.Replay) eye.Show(state,glance,run.Guiding,timing.Choosing);
        }

        void Watch()
        {
            if (frames.Count==0 || eye.Replay) return;
            previousView=eye.Chase;
            eye.Replay=true;
            replayTick=0;
            screen.AddToClassList("receiving");
            screen.AddToClassList("replaying");
            brief.style.display=DisplayStyle.None;
            stopReplay.style.display=DisplayStyle.Flex;
            viewToggle.style.display=DisplayStyle.Flex;
            eye.SetView(true);
            viewToggle.text="1ST PERSON";
            eye.Show(frames[0]);
        }

        void EndReplay()
        {
            if (!eye.Replay) return;
            eye.Replay=false;
            eye.SetView(previousView);
            eye.Hide();
            screen.RemoveFromClassList("receiving");
            screen.RemoveFromClassList("replaying");
            stopReplay.style.display=viewToggle.style.display=DisplayStyle.None;
            viewToggle.text=eye.Chase ? "1ST PERSON" : "BEHIND";
            brief.style.display=DisplayStyle.Flex;
            Layout();
        }
        readonly ReceiveControls receiveHud;
        public void Dispose()
        {
            run.SetPaused(true);
            controls.Cancel();
            receiveHud.Hide();
            eye.Dispose();
        }
        readonly VisualElement field = new() { name = "Pitch" };
        readonly Label score, clock, role;
        readonly Button[] choices;
        readonly Label[] shirts = new Label[4];
        readonly VisualElement ball = new() { name = "Ball", pickingMode = PickingMode.Ignore };
        BreakState state;
        int selected;
        readonly RunControls controls;
        readonly SteeringProfile profile;
        readonly VisualElement overlay, brief;
        readonly Label evidence, heading, reason, body;
        readonly Button ready;
        readonly Label you;
        WingerRun run;
        DecisionClock timing;
        readonly Button playOn;
        ReceiveTiming modeTiming=ReceiveTiming.Guided;
        bool receiveAssist=true;
        int glance, lastTenths=-1;
        bool toggle;
        readonly VisualElement scanRow;

        void Glance(int side)
        {
            if (!camera || run==null || run.Paused || run.Play.Result!=PlayResult.Live) return;
            glance=side;
            if (glance!=0 || run.Play.Window.Count>0) eye.Show(state,glance,run.Guiding,timing.Choosing);
            else { eye.Hide(); Layout(); }
        }

        void Shoulder(int side,string id,string text)
        {
            var button=new Label(text) { name=id };
            scanRow.Add(button);
            button.RegisterCallback<PointerDownEvent>(e=>{
                if (toggle) Glance(glance==side ? 0 : side);
                else { button.CapturePointer(e.pointerId); Glance(side); }
            });
            void End(int pointer)
            {
                if (button.HasPointerCapture(pointer)) button.ReleasePointer(pointer);
                if (!toggle && glance==side) Glance(0);
            }
            button.RegisterCallback<PointerUpEvent>(e=>End(e.pointerId));
            button.RegisterCallback<PointerCancelEvent>(e=>End(e.pointerId));
            button.RegisterCallback<PointerCaptureOutEvent>(e=>End(e.pointerId));
        }

        public OverheadPitch(VisualElement root, Camera camera, string json, string steering, Action<string> navigate)
        {
            screen=root;
            this.camera = camera;
            camera.orthographic = true;
            camera.transform.rotation = Quaternion.Euler(90, 0, 0);
            profile = JsonUtility.FromJson<SteeringProfile>(steering);
            fixture = JsonUtility.FromJson<GlasswaterFixture>(json);
            root.AddToClassList("break-screen");
            var top = Row(root, "board");
            Text(top, "GLASSWATER", "team");
            score = Text(top, "", "score");
            Text(top, "KILNBRIDGE", "team away");
            var strip = Row(root, "strip");
            var direction = Text(strip, "ATTACK", "period direction");
            direction.generateVisualContent += DrawDirection;
            clock = Text(strip, "", "clock");
            role = Text(strip, "", "period");

            root.Add(field);
            field.generateVisualContent += Draw;
            field.RegisterCallback<GeometryChangedEvent>(_ => Layout());
            for (int i = 0; i < shirts.Length; i++)
                shirts[i] = Text(field, "", "shirt");
            field.Add(ball);
            ball.AddToClassList("match-ball");
            ball.generateVisualContent += DrawBall;
            you = Text(field, "YOU", "you");
            you.name = "You";
            eye = new EyeView(field,camera);
            receiveHud=new ReceiveControls(root,field,camera,eye,()=>timing.End());
            scanRow=Row(field,"scan-row");
            scanRow.name="Shoulders";
            scanRow.pickingMode=PickingMode.Ignore;
            scanRow.style.display=DisplayStyle.None;
            Shoulder(-1,"ShoulderLeft","<   SCAN");
            Shoulder(1,"ShoulderRight","SCAN   >");
            playOn=Control(field,"PlayOn","First touch",()=>{ if (timing.Mode!=ReceiveTiming.Guided) timing.End(); });
            playOn.style.display=DisplayStyle.None;
            viewToggle=Control(field,"ViewToggle","BEHIND",SwitchView);
            stopReplay=Control(field,"StopReplay","End replay",EndReplay);
            stopReplay.style.display=viewToggle.style.display=DisplayStyle.None;
            brief = new VisualElement { name = "Brief" };
            field.Add(brief);
            heading = Text(brief,"07   /   TRADITIONAL WINGER","brief-heading");
            reason = Text(brief,"Their fullback jumps early. Stretch the line.","brief-reason");
            body = Text(brief,@"Hold width. Stay onside until release.
Lift your thumb in 3D. Choose when ready.
On loss, get goal-side unless covered.","brief-body");
            ready = Control(brief,"Ready","Start run",() =>
            {
                if (run.Play.Result != PlayResult.Live) Select(selected,state.Mirrored);
                brief.style.display = DisplayStyle.None;
                scanRow.style.display=DisplayStyle.Flex;
            });
            replayShot=Control(brief,"ReplayShot","Watch shot",Watch);
            replayShot.style.display=DisplayStyle.None;
            var movement=Row(root,"run-controls");
            movement.pickingMode=PickingMode.Ignore;
            controls = new RunControls(movement, Pause);
            var variants = Row(root, "variants");
            choices = new Button[fixture.variants.Length];
            for (int i = 0; i < choices.Length; i++)
            {
                int index = i;
                string name = fixture.variants[i].name;
                choices[i] = Control(variants, name, name.ToUpperInvariant(),
                    () => Select(index, state.Mirrored));
            }
            Control(variants, "Flank", "SWITCH", () => Select(selected, !state.Mirrored));
            overlay = new VisualElement { name = "Paused" };
            overlay.StretchToParentSize();
            root.Add(overlay);
            Text(overlay, "PAUSED", "pause-title");
            Text(overlay, "Drag left pad to move. Hold Sprint to accelerate.", "hint");
            evidence = Text(overlay,"","brief-heading");
            Button mode=null,assist=null;
            mode=Control(overlay,"ScanMode","Shoulder   /   Hold",()=>{
                toggle=!toggle;
                mode.text=toggle ? "Shoulder   /   Toggle" : "Shoulder   /   Hold";
            });
            assist=Control(overlay,"Assisted","Last seen   /   Off",()=>{
                eye.Assisted=!eye.Assisted;
                assist.text=eye.Assisted ? "Last seen   /   On" : "Last seen   /   Off";
            });
            Button receive=null;
            receive=Control(overlay,"ReceiveAssist","Receive assist   /   On",()=>{
                receiveAssist=!receiveAssist;
                run.ReceiveAssist=receiveAssist;
                receive.text=receiveAssist ? "Receive assist   /   On" : "Receive assist   /   Off";
            });
            Button gestures=null;
            gestures=Control(overlay,"Gestures","Aiming   /   Drag",()=>{
                receiveHud.TapMode=!receiveHud.TapMode;
                gestures.text=receiveHud.TapMode ? "Aiming   /   Tap presets" : "Aiming   /   Drag";
            });
            Button practice=null;
            practice=Control(overlay,"Timing","Timing   /   Guided",()=>{
                modeTiming=modeTiming switch {
                    ReceiveTiming.Guided => ReceiveTiming.Standard,
                    ReceiveTiming.Standard => ReceiveTiming.Untimed,
                    _ => ReceiveTiming.Guided
                };
                timing.Mode=modeTiming;
                lastTenths=-1;
                practice.text="Timing   /   "+modeTiming;
            });
            Control(overlay, "Resume", "Resume", () => SetPaused(false));
            Control(overlay, "Retry", "Retry same start", () => Select(selected, state.Mirrored));
            var links = Row(overlay, "pitch-links");
            Control(links, "MainMenu", "<   Main menu", () => navigate("MainMenu"));
            Control(links, "InteractiveMoment3D", "11 v 11   >", () => navigate("InteractiveMoment3D"));
            Select(0, false);
        }

        static VisualElement Row(VisualElement parent, string style)
        {
            var row = new VisualElement();
            row.AddToClassList("pitch-row");
            row.AddToClassList(style);
            parent.Add(row);
            return row;
        }

        static Label Text(VisualElement parent, string text, string style)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            foreach (var token in style.Split(' ')) label.AddToClassList(token);
            parent.Add(label);
            return label;
        }

        static Button Control(VisualElement parent, string id, string title, Action action)
        {
            var button = new Button(action) { name = id, text = title };
            parent.Add(button);
            return button;
        }

        void Select(int index, bool mirror)
        {
            EndReplay();
            reactionLeft=0;
            frames.Clear();
            viewToggle.style.display=replayShot.style.display=DisplayStyle.None;
            lastTenths=-1;
            timing=new DecisionClock { Mode=modeTiming };
            playOn.style.display=DisplayStyle.None;
            glance=0;
            receiveHud.Hide();
            eye.Reset();
            selected = index;
            state = fixture.Load(fixture.variants[index].name, mirror).State;
            if (run != null && run.Play.Result != PlayResult.Live) brief.style.display = DisplayStyle.None;
            if (brief.style.display.value==DisplayStyle.None) scanRow.style.display=DisplayStyle.Flex;
            run = new WingerRun(state, profile, true) { ReceiveAssist=receiveAssist };
            run.Play.EnableReceiving();
            eye.Contact=run.Play.Contact;
            controls.Reset(run);
            SetPaused(false);
            for (int i = 0; i < choices.Length; i++)
                choices[i].EnableInClassList("chosen", i == index);
            role.text = mirror ? "LEFT WING" : "RIGHT WING";
            score.text = $"{state.HomeGoals}  -  {state.AwayGoals}";
            int seconds = state.ClockTicks / fixture.hz;
            clock.text = $"{seconds / 60:00}:{seconds % 60:00}";
            Layout();
        }

        public void Pause()
        {
            EndReplay();
            evidence.text = $"In position   {run.PositionedTicks / 60f:0.0} s";
            SetPaused(true);
        }

        void SetPaused(bool paused)
        {
            if (paused) { receiveHud.Cancel(); eye.CancelLook(); controls.Cancel(); Glance(0); }
            run.SetPaused(paused);
            overlay.style.display = paused ? DisplayStyle.Flex : DisplayStyle.None;
        }

#if UNITY_EDITOR
        public void StartForward() => run.Input(1,RunControl.Steer,RunPhase.Down,0,1000);
#endif
        public void Advance(float delta)
        {
            if (eye.Replay)
            {
                replayTick+=delta*fixture.hz*.5;
                if (replayTick>=frames.Count+18) EndReplay();
                else eye.Show(frames[Math.Min((int)replayTick,frames.Count-1)]);
                return;
            }
            if(run.Paused) return;
            if(reactionLeft>0)
            {
                reactionLeft-=delta;
                if(reactionLeft>0)
                    eye.ShowDrillOutcome(state,run.Play.Result,reducedMotion ? .35f : .85f-reactionLeft,reducedMotion);
                else FinishBreak();
                return;
            }
            if(run.Play.Result!=PlayResult.Live) return;
            if (!run.Started) { if (glance!=0) eye.Show(state,glance,run.Guiding,timing.Choosing); return; }
            if (brief.style.display.value != DisplayStyle.None)
            {
                brief.style.display = DisplayStyle.None;
                scanRow.style.display=DisplayStyle.Flex;
            }
            controls.Refresh();
            receiveHud.Advance(delta);
            double remaining=delta;
            run.Play.GuidedFollowUp=modeTiming==ReceiveTiming.Guided;
            while (!run.Play.AwaitingFollowUp && timing.Next(ref remaining))
            {
                run.Step();
                if (run.Play.Window.Count>0) frames.Add(run.State);
                if (run.Play.Result!=PlayResult.Live) { timing.End(); break; }
                if (run.Play.Contact.FollowUp)
                {
                    timing.End();
                    eye.Contact=run.Play.Contact;
                }
                else if (run.Play.Contact.Struck) timing.End();
                else if (run.Play.Window.Count>0)
                {
                    timing.Start(run.Play.Window.Count);
                    timing.Approach(run.Play.NearContact(run.State));
                }
            }
            bool follow=run.Play.AwaitingFollowUp;
            playOn.style.display=timing.Active || follow ? DisplayStyle.Flex : DisplayStyle.None;
            if (follow) playOn.text="3   /   ON BALL   ∞";
            else if (timing.Active)
            {
                int tenths=(int)Math.Ceiling((4-timing.Elapsed)*10);
                if (modeTiming==ReceiveTiming.Guided)
                    playOn.text=timing.Choosing ? "2   /   CHOOSE   ∞" : "1   /   RECEIVE";
                else if (timing.Untimed) playOn.text="FIRST TOUCH   ∞";
                else if (tenths!=lastTenths) playOn.text=$"FIRST TOUCH   {tenths/10}.{tenths%10} s";
                lastTenths=timing.Untimed ? -1 : tenths;
            }
            int before = state.ClockTicks / fixture.hz;
            state = run.State;
            int seconds = state.ClockTicks / fixture.hz;
            if (seconds != before) clock.text = $"{seconds / 60:00}:{seconds % 60:00}";
            if ((glance!=0 || run.Play.Window.Count>0) && run.Play.Result==PlayResult.Live)
            {
                eye.Show(state,glance,run.Guiding,timing.Choosing);
                if (run.Play.Window.Count>0)
                {
                    viewToggle.style.display=DisplayStyle.Flex;
                    bool guided=modeTiming==ReceiveTiming.Guided;
                    receiveHud.Show(run.Play,state,guided && timing.Active && !timing.Choosing,timing.Choosing || follow);
                    if (run.Play.Contact.Struck) role.text="LIVE";
                }
                return;
            }
            if(eye.Active && run.Play.Result is PlayResult.Tackled or PlayResult.Saved or PlayResult.Intercepted or PlayResult.Missed)
            {
                reactionLeft=reducedMotion ? .55f : .85f;
                viewToggle.style.display=scanRow.style.display=DisplayStyle.None;
                receiveHud.Hide();
                controls.Cancel();
                eye.RememberCamera();
                eye.ShowDrillOutcome(state,run.Play.Result,0,reducedMotion);
                return;
            }
            FinishBreak();
        }

        void FinishBreak()
        {
            viewToggle.style.display=DisplayStyle.None;
            if (eye.Active) { receiveHud.Hide(); eye.Hide(); Layout(); }
            PositionWinger();
            Shirt(1,state.Carrier);
            Shirt(2,state.Defender);
            Shirt(3,state.Keeper);
            Place(ball,Project(state.Ball.X,state.Ball.Y),13,13);
            if (run.Play.Result == PlayResult.Live) return;
            controls.Cancel();
            score.text = $"{state.HomeGoals}  -  {state.AwayGoals}";
            heading.text = "BREAK   /   " + run.Play.Result.ToString().ToUpperInvariant();
            reason.text = run.Play.Result switch
            {
                PlayResult.Goal => run.Play.Contact.FollowUp ? "You scored after controlling the ball!" : run.Play.Contact.Struck ? "You scored first time!" : "No. 8 found space to finish.",
                PlayResult.Returned => "No. 8 received your return pass.",
                PlayResult.Received => "You met the ball on the wing.",
                PlayResult.Intercepted => "No. 4 cut out the delivery.",
                PlayResult.Missed => "The ball ran beyond your reach.",
                PlayResult.Offside => "You were beyond the line at release.",
                PlayResult.Saved => "The keeper reached it first.",
                PlayResult.Tackled => "No. 4 closed down the carrier.",
                _ => "The opening closed."
            };
            body.text = $"In position   {run.PositionedTicks/60f:0.0} s\nTry a different run from the same start.";
            if (run.Play.Contact.Struck)
            {
                var touch=run.Play.Contact;
                if (run.Play.Result==PlayResult.Missed) reason.text="The ball went loose.";
                if (run.Play.Result==PlayResult.Received) reason.text="You kept control after your touch.";
                if (touch.Carrying && run.Play.Result==PlayResult.Received)
                    reason.text=touch.Action==FirstAction.Shield ? "You protected the ball from No. 4." : "You carried the ball into space.";
                body.text=$"{touch.Used} foot   /   {touch.Action}\nBall travel   {touch.Travel/1000f:0.0} m";
            }
            else if (run.Play.Result==PlayResult.Missed)
                body.text=receiveAssist ? "Try lifting your thumb when 3D starts.\nNo. 7 will run to meet the pass." :
                    "Keep running to meet the pass or turn\non Receive assist in Pause.";
            var shot=run.Play.Contact;
            if (shot.Shot==ShotStage.Struck)
            {
                replayShot.style.display=DisplayStyle.Flex;
                string aim=shot.AimX==0 ? "Centre" : shot.AimX<0 ? "Left" : "Right";
                string height=shot.AimHeight>1700 ? "High" : shot.AimHeight<700 ? "Low" : "Mid";
                body.text=$"{shot.Method}  {shot.Power}%   /   {height} {aim}\n{shot.Used} foot   /   {shot.Travel/1000f:0.0} m";
                if (run.Play.Result==PlayResult.Intercepted) reason.text="No. 4 blocked your shot.";
                if (run.Play.Result==PlayResult.Missed) reason.text="Your shot went wide.";
            }
            else if (shot.Shot==ShotStage.Interrupted) body.text="Shot requested, no clean contact.";
            else if (shot.Shot==ShotStage.Late) body.text="Release Shoot before the ball arrives.";
            else if (shot.Shot==ShotStage.Cancelled) body.text="Shot cancelled before release.";
            scanRow.style.display=DisplayStyle.None;
            ready.text = "Retry same start";
            brief.style.display = DisplayStyle.Flex;
        }

        void PositionWinger()
        {
            var winger = Project(state.Winger.x, state.Winger.y);
            Shirt(0,state.Winger);
            float y = Mathf.Min(winger.y + 26,field.contentRect.height-9);
            Place(you,new Vector2(winger.x,y),36,15);
            field.MarkDirtyRepaint();
        }

        // Frame both sidelines. On short displays keep the full centre circle
        // and the attacking end, cropping only the distant defending half.
        const float HalfWidth = 34, HalfLength = 52, Runoff = 4;
        const float CircleRadius = 9.15f;
        float Unit => field.contentRect.height / (2 * camera.orthographicSize);
        float MarkerRadius => Mathf.Clamp(2 * Unit, 10, 11);
        void Layout()
        {
            if (!camera || eye.Active) return;
            float w = field.contentRect.width, h = field.contentRect.height;
            if (!(w > 0 && h > 0)) return;
            camera.aspect = w/h;
            camera.orthographicSize = Mathf.Max((HalfWidth + Runoff) / camera.aspect, 34);
            camera.transform.position = new Vector3(0, 60, Mathf.Max(0, HalfLength + Runoff - camera.orthographicSize));
            Shirt(1, state.Carrier);
            Shirt(2, state.Defender);
            Shirt(3, state.Keeper);
            PositionWinger();
            Place(ball, Project(state.Ball.X, state.Ball.Y), 13, 13);
            field.MarkDirtyRepaint();
        }

        void Shirt(int index, BreakActor actor)
        {
            var shirt = shirts[index];
            if (string.IsNullOrEmpty(shirt.text))
            {
                shirt.name = "Shirt" + actor.id;
                shirt.text = actor.id.ToString();
            }
            var point = Project(actor.x, actor.y);
            if (actor.id == state.BallOwner) Place(shirt, point + Vector2.up * 17, 19, 16);
            else Place(shirt, point, 22, 22);
            shirt.EnableInClassList("owner", actor.id == state.BallOwner);
            shirt.EnableInClassList("light-kit", index == 2 || index == 3);
        }

        static void Place(VisualElement view, Vector2 at, float w, float h)
        {
            view.style.left = at.x - w/2;
            view.style.top = at.y - h/2;
            view.style.width = w;
            view.style.height = h;
        }

        Vector2 Project(int x, int y) => Pitch(x*.001f, y*.001f);

        Vector2 Pitch(float x, float y)
        {
            var v = camera.WorldToViewportPoint(new Vector3(x, 0, y));
            return new Vector2(v.x*field.contentRect.width, (1-v.y)*field.contentRect.height);
        }

        static void Disc(Painter2D p, Vector2 center, float radius, Color color)
        {
            p.fillColor = color;
            p.BeginPath(); p.Arc(center, radius, 0, 360); p.Fill();
        }

        static void DrawBall(MeshGenerationContext ctx)
        {
            var p = ctx.painter2D;
            var center = new Vector2(6.5f, 6.5f);
            Disc(p, center, 6.5f, Ink);
            Disc(p, center, 5.5f, Color.white);
            Disc(p, center, 1.9f, Ink);
            for (int i = 0; i < 5; i++)
            {
                float a = i*2*Mathf.PI/5;
                Disc(p, center + 5*new Vector2(Mathf.Sin(a), Mathf.Cos(a)), 1.3f, Ink);
            }
        }

        static readonly Color Ink = new Color32(3,21,42,255);
        static readonly Color Lime = new Color32(236,255,26,255);
        static readonly Color Teal = new Color32(0,235,217,255);

        static void DrawDirection(MeshGenerationContext ctx)
        {
            var p = ctx.painter2D;
            p.strokeColor = Teal;
            p.lineWidth = 2;
            for (int i=0; i<2; i++)
            {
                var tip = new Vector2(6, 8+i*6);
                p.BeginPath();
                p.MoveTo(tip+new Vector2(-5,5));
                p.LineTo(tip);
                p.LineTo(tip+new Vector2(5,5));
                p.Stroke();
            }
        }

        void Draw(MeshGenerationContext ctx)
        {
            var p = ctx.painter2D;
            if (eye.Active) return;
            float unit = Unit;
            void Line(Vector2 a, Vector2 b)
            {
                p.BeginPath(); p.MoveTo(a); p.LineTo(b); p.Stroke();
            }
            void Box(Vector2 a, Vector2 b, bool fill)
            {
                p.BeginPath(); p.MoveTo(a); p.LineTo(new Vector2(b.x,a.y));
                p.LineTo(b); p.LineTo(new Vector2(a.x,b.y)); p.ClosePath();
                if (fill) p.Fill(); else p.Stroke();
            }
            // A single continuous surface, symmetric around halfway.
            const int bands = 20;
            const float band = 2 * HalfLength / bands;
            for (int i = 0; i < bands; i++)
            {
                p.fillColor = i%2 == 0 ? new Color32(16,126,91,255) : new Color32(15,114,85,255);
                Box(Pitch(-HalfWidth,HalfLength-i*band), Pitch(HalfWidth,HalfLength-(i+1)*band), true);
            }
            p.strokeColor = new Color(1,1,1,.82f);
            p.lineWidth = 1.6f;
            Box(Pitch(-HalfWidth,HalfLength),Pitch(HalfWidth,-HalfLength),false);
            Line(Pitch(-HalfWidth,0),Pitch(HalfWidth,0));
            p.BeginPath(); p.Arc(Pitch(0,0),CircleRadius*unit,0,360); p.Stroke();
            Disc(p,Pitch(0,0),2.5f,Color.white);
            DrawEnd(1);
            DrawEnd(-1);

            void DrawEnd(int end)
            {
                Vector2 At(float x, float depth) => Pitch(x,end*(HalfLength-depth));
                p.strokeColor = new Color(1,1,1,.82f);
                p.lineWidth = 1.6f;
                Box(At(-20.16f,0),At(20.16f,16.5f),false);
                Box(At(-9.16f,0),At(9.16f,5.5f),false);
                Disc(p,At(0,11),2.4f,Color.white);
                float cut = Mathf.Asin(5.5f/CircleRadius)*Mathf.Rad2Deg;
                float turn = end == 1 ? 0 : 180;
                p.BeginPath(); p.Arc(At(0,11),CircleRadius*unit,turn+cut,turn+180-cut); p.Stroke();
                p.BeginPath(); p.Arc(At(-HalfWidth,0),unit,end==1 ? 0 : 270,end==1 ? 90 : 360); p.Stroke();
                p.BeginPath(); p.Arc(At(HalfWidth,0),unit,end==1 ? 90 : 180,end==1 ? 180 : 270); p.Stroke();

                p.lineWidth = .8f;
                p.strokeColor = new Color(1,1,1,.48f);
                for (int i=-6; i<=6; i++) Line(At(i*.61f,0),At(i*.61f,-2.5f));
                for (int i=1; i<=5; i++) Line(At(-3.66f,-i*.5f),At(3.66f,-i*.5f));
                p.strokeColor = Color.white;
                p.lineWidth = 2.6f;
                Box(At(-3.66f,-2.5f),At(3.66f,0),false);
            }
            DrawMarker(state.Winger,0);
            DrawMarker(state.Carrier,1);
            DrawMarker(state.Defender,2);
            DrawMarker(state.Keeper,3);

            void DrawMarker(BreakActor actor,int role)
            {
                var c = Project(actor.x, actor.y);
                float r = MarkerRadius;
                Disc(p,c+Vector2.up*2,r,new Color(0,0,0,.32f));
                if (role == 0)
                {
                    Disc(p,c,r+6,new Color(1,1,0,.23f));
                    Disc(p,c,r+4,Lime);
                    Disc(p,c,r+1.5f,Ink);
                }
                if (role == 3)
                {
                    p.fillColor = Ink; Box(c-Vector2.one*r,c+Vector2.one*r,true);
                    p.fillColor = new Color32(255,201,70,255);
                    Box(c-Vector2.one*(r-1.5f),c+Vector2.one*(r-1.5f),true);
                }
                else if (role == 2)
                {
                    // A filled disc and contrasting rings distinguish teams without hue.
                    Disc(p,c,r,Ink);
                    Disc(p,c,r-1.25f,new Color32(255,231,209,255));
                    Disc(p,c,r-2.25f,Ink);
                    Disc(p,c,r-3,new Color32(255,124,95,255));
                }
                else
                {
                    Disc(p,c,r,Teal);
                    Disc(p,c,actor.id == state.BallOwner ? r-3.5f : r-1.75f,Ink);
                }
            }
        }
    }
}
