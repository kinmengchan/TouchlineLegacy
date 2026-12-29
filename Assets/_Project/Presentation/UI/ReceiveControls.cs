using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed class ReceiveControls
    {
        readonly VisualElement panel,field,root,marker,thumb,feet;
        readonly Label status,cancelShot;
        readonly VisualElement sight,reticle;
        readonly VisualElement finish=new VisualElement { name="Finish",pickingMode=PickingMode.Ignore };
        readonly Button[] methods=new Button[6];
        readonly VisualElement stick,knob;
        readonly Label shoot;
        int stickId=-1;
        Vector2 steering,dragDelta;
        bool shotReady;
        double held;
        readonly Label strengthLabel=new Label { name="StrengthLabel" };
        ShotMethod method;
        int strengthPercent=75;
        Point aim;
        int aiming=-1;
        readonly VisualElement presets;
        int bearing,weight;
        bool cancelling;
        public bool TapMode { get; set; }
        readonly string[] directions={"Forward","Right","Back","Left"};
        readonly string[] weights={"Cushion","Set up","Push"};
        Vector2 indicator;
        readonly Camera camera;
        readonly EyeView eye;
        readonly Action commit;
        readonly Button[] boots=new Button[3];
        int pointer=-1;
        VisualElement owner;
        Vector2 start;
        FirstAction action;
        BreakPlay play;
        FirstContact contact;
        BreakState state;

        public ReceiveControls(VisualElement root,VisualElement field,Camera camera,EyeView eye,Action commit)
        {
            this.root=root;
            this.camera=camera;
            this.field=field;
            this.eye=eye;
            this.commit=commit;
            panel=new VisualElement { name="ReceiveControls",pickingMode=PickingMode.Ignore };
            panel.StretchToParentSize();
            field.Add(panel);
            marker=new VisualElement { name="Landing",pickingMode=PickingMode.Ignore };
            panel.Add(marker);
            marker.generateVisualContent+=DrawDirection;
            presets=new VisualElement { name="TapOptions" };
            panel.Add(presets);
            Button direction=null,strength=null;
            direction=new Button(()=>{ bearing=(bearing+1)%4; direction.text=directions[bearing]; }) {text=directions[0]};
            strength=new Button(()=>{ weight=(weight+1)%3; strength.text=weights[weight]; }) {text=weights[0]};
            presets.Add(direction);
            presets.Add(strength);
            status=new Label { name="Intent",pickingMode=PickingMode.Ignore };
            panel.Add(status);
            cancelShot=new Label("CANCEL SHOT") { name="CancelShot", pickingMode=PickingMode.Ignore };
            panel.Add(cancelShot);
            sight=new VisualElement { name="ShotSight" };
            reticle=new VisualElement { name="ShotReticle",pickingMode=PickingMode.Ignore };
            sight.Add(reticle);
            panel.Add(sight);
            panel.Add(finish);
            BuildFinishing();
            feet=new VisualElement { name="Feet" };
            panel.Add(feet);
            foreach(var boot in new[]{Boot.Left,Boot.Auto,Boot.Right})
            {
                var b=new Button(()=>{
                    if (contact.Select(boot,state.ClockTicks,play.Remaining)) HighlightFoot();
                }) { name="Boot"+boot,text=boot==Boot.Auto ? "AUTO" : boot==Boot.Left ? "L" : "R" };
                boots[(int)boot]=b;
                feet.Add(b);
            }
            stick=new VisualElement { name="ReceiveStick" };
            knob=new VisualElement { name="ReceiveKnob",pickingMode=PickingMode.Ignore };
            panel.Add(stick); stick.Add(knob);
            void Steer(Vector2 pos)
            {
                var raw=(pos-stick.worldBound.center)/WingerGestures.Radius;
                var v=Vector2.ClampMagnitude(raw,1);
                steering=new Vector2(v.x,-v.y);
                knob.style.translate=new Translate(v.x*37,v.y*37);
                aim=WingerGestures.Aim(new Vector2(raw.x,-raw.y));
                PlaceAim(aim);
                if(pointer>=0) Preview(dragDelta);
            }
            stick.RegisterCallback<PointerDownEvent>(e=>{
                if(stickId>=0) return;
                stickId=e.pointerId; stick.CapturePointer(stickId);
                Steer(e.position); e.StopPropagation();
            });
            stick.RegisterCallback<PointerMoveEvent>(e=>{ if(stickId==e.pointerId) Steer(e.position); });
            stick.RegisterCallback<PointerUpEvent>(e=>ReleaseStick(e.pointerId));
            stick.RegisterCallback<PointerCancelEvent>(e=>ReleaseStick(e.pointerId));
            stick.RegisterCallback<PointerCaptureOutEvent>(e=>ReleaseStick(e.pointerId));
            var pad=Bind(FirstAction.Touch,"TouchPad","TOUCH");
            thumb=new VisualElement { name="TouchThumb",pickingMode=PickingMode.Ignore };
            pad.Add(thumb);
            panel.Add(new Label("FIRST TIME") { name="FirstTime",pickingMode=PickingMode.Ignore });
            Bind(FirstAction.Pass,"FirstPass","PASS");
            shoot=Bind(FirstAction.Shoot,"FirstShoot","SHOOT");
            Bind(FirstAction.Dribble,"Dribble","TOUCH");
            Bind(FirstAction.Shield,"Shield","SHIELD");
            Hide();
        }

        void BuildFinishing()
        {
            var row=new VisualElement { name="Methods" };
            finish.Add(row);
            for (int i=0;i<methods.Length;i++)
            {
                var kind=(ShotMethod)i;
                var button=new Button(()=> {
                    if (pointer>=0) return;
                    method=kind;
                    RefreshFinish();
                }) { name="Method"+kind, text=kind==ShotMethod.LowDriven ? "LOW" : kind.ToString().ToUpperInvariant() };
                methods[i]=button;
                row.Add(button);
            }
            var strength=new VisualElement { name="Strength" };
            finish.Add(strength);
            void Adjust(int delta)
            {
                if (pointer>=0) return;
                strengthPercent=Mathf.Clamp(strengthPercent+delta,25,100);
                RefreshFinish();
            }
            strength.Add(new Button(()=>Adjust(-5)) { name="LessPower",text="-" });
            strength.Add(strengthLabel);
            strength.Add(new Button(()=>Adjust(5)) { name="MorePower",text="+" });
            for(int i=1;i<=2;i++)
            {
                var vertical=new VisualElement { pickingMode=PickingMode.Ignore };
                vertical.AddToClassList("net-line");
                vertical.style.left=i*64;
                vertical.style.width=1;
                vertical.style.height=64;
                sight.Add(vertical);
                var horizontal=new VisualElement { pickingMode=PickingMode.Ignore };
                horizontal.AddToClassList("net-line");
                horizontal.style.top=i*21;
                horizontal.style.width=192;
                horizontal.style.height=1;
                sight.Add(horizontal);
            }
            void Pick(Vector2 pos)
            {
                var delta=pos-sight.worldBound.center;
                aim=new Point(Mathf.RoundToInt(850*Mathf.Clamp(delta.x/87,-1,1)),
                    Mathf.RoundToInt(1000*Mathf.Clamp(-delta.y/24,-1,1)));
                shotReady=true;
                PlaceAim(aim);
                status.text="Target set   /   Tap Shoot to strike";
            }
            sight.RegisterCallback<PointerDownEvent>(e=>{
                if (!wasChoosing || pointer>=0 || aiming>=0 || e.button!=0) return;
                aiming=e.pointerId;
                sight.CapturePointer(aiming);
                Pick(e.position);
                e.StopPropagation();
            });
            sight.RegisterCallback<PointerMoveEvent>(e=>{ if (aiming==e.pointerId) Pick(e.position); });
            sight.RegisterCallback<PointerUpEvent>(e=>{
                if (aiming!=e.pointerId) return;
                Pick(e.position);
                ReleaseAim();
            });
            sight.RegisterCallback<PointerCancelEvent>(e=>{ if (aiming==e.pointerId) ReleaseAim(); });
            sight.RegisterCallback<PointerCaptureOutEvent>(e=>{ if (aiming==e.pointerId) aiming=-1; });
            RefreshFinish();
        }

        void ReleaseAim()
        {
            int old=aiming;
            aiming=-1;
            if (old>=0 && sight.HasPointerCapture(old)) sight.ReleasePointer(old);
        }

        void RefreshFinish()
        {
            for(int i=0;i<methods.Length;i++) methods[i].EnableInClassList("selected",i==(int)method);
            strengthLabel.text="POWER   "+strengthPercent+"%";
        }

        void PlaceAim(Point target)
        {
            reticle.style.left=88+target.X*(87f/850);
            reticle.style.top=24-target.Y*.024f;
        }

        void HighlightFoot()
        {
            for(int i=0;i<3;i++) boots[i].EnableInClassList("selected",contact.Selected==(Boot)i);
        }

        void ShowAim()
        {
            panel.EnableInClassList("shot-ready",shotReady);
            finish.style.display=shotReady ? DisplayStyle.Flex : DisplayStyle.None;
            sight.style.display=shotReady ? DisplayStyle.Flex : DisplayStyle.None;
            PlaceAim(aim);
        }

        void ReleaseStick(int id)
        {
            if(id<0 || stickId!=id) return;
            stickId=-1;
            if(stick.HasPointerCapture(id)) stick.ReleasePointer(id);
        }

        public void Advance(float dt)
        {
            if(pointer<0 || contact==null || !contact.Active) return;
            held+=dt;
            if(action==FirstAction.Pass && held>=WingerGestures.HoldSeconds)
                status.text=$"Pass   {WingerGestures.PassPower(held)}%   /   Release";
            if(action!=FirstAction.Shoot || !shotReady || held<WingerGestures.HoldSeconds) return;
            strengthPercent=WingerGestures.Charge(held);
            RefreshFinish();
            shoot.text=strengthPercent+"%";
            if(held>1.000001) FinishGesture(dragDelta,true);
        }

        void FinishGesture(Vector2 delta,bool over=false)
        {
            if(action==FirstAction.Shoot && !shotReady && delta.magnitude<WingerGestures.Tap && wasChoosing)
            {
                Cancel();
                shotReady=true;
                ShowAim();
                status.text="Aim left stick   /   Hold Shoot to charge";
                return;
            }
            var v=Value(delta);
            bool abort=!over && Abort(delta);
            int power=action==FirstAction.Pass ? TapMode ? WingerGestures.PassPower(held) : WingerGestures.PassWeight(held,delta,steering) : over ? 101 : strengthPercent;
            bool accepted=!abort && contact.Release(pointer,v.X,v.Y,state.ClockTicks,method,power,delta.magnitude>WingerGestures.Push);
            Cancel();
            if(accepted)
            {
                if(action==FirstAction.Shoot) status.text=over ? "OVERHIT" : "SHOT QUEUED";
                commit();
            }
            else status.text=abort ? "Cancelled" : "Look at No. 8 or drag Pass";
        }

        Label Bind(FirstAction kind,string id,string text)
        {
            var pad=new Label(text) { name=id };
            pad.AddToClassList("action-pad");
            panel.Add(pad);
            pad.RegisterCallback<PointerDownEvent>(e=>{
                if (pointer>=0 || aiming>=0 || e.button!=0 || contact==null) return;
                if(shotReady && kind!=FirstAction.Shoot) return;
                held=0; dragDelta=default;
                var f=camera.transform.forward;
                var unit=new Vector2(f.x,f.z).normalized;
                var basis=new Point(Mathf.RoundToInt(unit.x*1000),Mathf.RoundToInt(unit.y*1000));
                if (!contact.Begin(e.pointerId,kind,basis,eye.ReturnTarget(state.ClockTicks))) return;
                pointer=e.pointerId;
                start=e.position;
                owner=pad;
                action=kind;
                pad.CapturePointer(pointer);
                pad.AddToClassList("pressed");
                if(kind==FirstAction.Shield)
                {
                    contact.Release(pointer,0,0,state.ClockTicks);
                    contact.HoldShield=true;
                    commit();
                }
                Preview(Vector2.zero);
                e.StopPropagation();
            });
            pad.RegisterCallback<PointerMoveEvent>(e=>{
                if (owner==pad && e.pointerId==pointer) Preview(dragDelta=(Vector2)e.position-start);
            });
            pad.RegisterCallback<PointerUpEvent>(e=>{
                if (owner!=pad || pointer!=e.pointerId) return;
                if(kind==FirstAction.Shield) { Cancel(); return; }
                FinishGesture((Vector2)e.position-start);
            });
            pad.RegisterCallback<PointerCancelEvent>(e=>{ if(owner==pad && pointer==e.pointerId) Cancel(); });
            pad.RegisterCallback<PointerCaptureOutEvent>(e=>{ if(owner==pad && pointer==e.pointerId) Cancel(); });
            return pad;
        }

        bool Abort(Vector2 delta) => action==FirstAction.Shoot ?
            !shotReady && cancelShot.worldBound.Contains(start+delta) : delta.magnitude>WingerGestures.Cancel;

        Point Value(Vector2 delta)
        {
            // Aim and effort are independent. A tap keeps the target selected on the goal.
            if (action==FirstAction.Shield) return default;
            if(!TapMode && (action==FirstAction.Touch || action==FirstAction.Dribble || action==FirstAction.Pass))
            {
                var vector=action==FirstAction.Pass && delta.magnitude>=WingerGestures.Tap ?
                    Vector2.ClampMagnitude(new Vector2(delta.x,-delta.y)/WingerGestures.Push,1) :
                    WingerGestures.Touch(new Vector2(delta.x,-delta.y),steering);
                return new Point(Mathf.RoundToInt(vector.x*1000),Mathf.RoundToInt(vector.y*1000));
            }
            if(action==FirstAction.Shoot && shotReady && (held>=WingerGestures.HoldSeconds || delta.magnitude<WingerGestures.Tap)) return aim;
            if (action==FirstAction.Dribble) return Input(delta);
            if (action==FirstAction.Shoot && (wasChoosing || !TapMode || delta.magnitude>=7))
            {
                if (delta.magnitude<7) return aim;
                return new Point(Mathf.Abs(delta.x)<6 ? 0 : Mathf.RoundToInt(Mathf.Clamp(delta.x/54,-1,1)*850),
                    Mathf.Abs(delta.y)<6 ? 0 : Mathf.RoundToInt(Mathf.Clamp(-delta.y/40,-1,1)*1000));
            }
            if (delta.magnitude>=7 || !TapMode) return Input(delta);
            int power=weight==0 ? 0 : weight==1 ? 320 : 750;
            if (action==FirstAction.Shoot) power=750;
            return bearing switch
            {
                1=>new Point(power,0), 2=>new Point(0,-power),
                3=>new Point(-power,0), _=>new Point(0,power)
            };
        }

        static Point Input(Vector2 delta)
        {
            if (delta.magnitude<7) return default;
            var v=Vector2.ClampMagnitude(delta/54,1);
            return new Point(Mathf.RoundToInt(v.x*1000),Mathf.RoundToInt(-v.y*1000));
        }

        void Preview(Vector2 delta)
        {
            cancelling=Abort(delta);
            if (action==FirstAction.Shoot)
            {
                cancelShot.style.display=shotReady ? DisplayStyle.None : DisplayStyle.Flex;
                sight.style.display=DisplayStyle.Flex;
                cancelShot.EnableInClassList("selected",cancelling);
            }
            if (cancelling)
            {
                marker.style.display=DisplayStyle.None;
                status.text="Release to cancel";
                return;
            }
            var v=Value(delta);
            if (action==FirstAction.Touch)
            {
                var shift=Vector2.ClampMagnitude(delta,34);
                thumb.style.translate=new Translate(shift.x,shift.y);
                preview=contact.Offset(v.X,v.Y);
                int distance=Meeting.Distance(default,preview);
                status.text=distance==0 ? "Cushion" : $"{(delta.magnitude>WingerGestures.Push ? "Push" : "Set up")}   {distance/1000f:0.0} m";
                PlaceMarker();
            }
            else if (action==FirstAction.Dribble) status.text=delta.magnitude<7 ? "Carry upfield" : "Release to carry in this direction";
            else if (action==FirstAction.Shield) status.text="Protect the ball from No. 4";
            else if (action==FirstAction.Pass) status.text=delta.magnitude<7 ? "Return to No. 8" : "Directional pass";
            else
            {
                PlaceAim(v);
                string height=v.Y>450 ? "High" : v.Y< -450 ? "Low" : "Mid";
                string side=v.X==0 ? "centre" : v.X<0 ? "left" : "right";
                status.text=$"{method}  {strengthPercent}%   /   {height} {side}";
            }
        }

        Point preview;
        void PlaceMarker()
        {
            var at=play.Lane.Target;
            var screen=camera.WorldToViewportPoint(new Vector3((at.X+preview.X)*.001f,0,(at.Y+preview.Y)*.001f));
            bool visible=screen.z>0 && screen.x>=0 && screen.x<=1 && screen.y>=0 && screen.y<=1;
            var size=field.contentRect.size;
            indicator=new Vector2(screen.x*size.x,(1-screen.y)*size.y);
            if (!visible || indicator.y>size.y-225 || indicator.y<120)
            {
                // Offscreen target: show the dragged bearing in a local compass near the player.
                var local=camera.transform.InverseTransformDirection(new Vector3(preview.X,0,preview.Y));
                var direction=new Vector2(local.x,-local.z).normalized;
                indicator=new Vector2(size.x*.5f,size.y*.56f)+direction*Mathf.Min(66,size.y*.10f);
            }
            marker.style.display=DisplayStyle.Flex;
            marker.MarkDirtyRepaint();
        }

        void DrawDirection(MeshGenerationContext context)
        {
            var pen=context.painter2D;
            var size=field.contentRect.size;
            pen.strokeColor=new Color32(255,207,65,255);
            pen.lineWidth=2.5f;
            var origin=new Vector2(size.x*.5f,size.y*.56f);
            if ((indicator-origin).sqrMagnitude>400)
            {
                pen.BeginPath();
                pen.MoveTo(origin);
                pen.LineTo(indicator+(origin-indicator).normalized*15);
                pen.Stroke();
            }
            pen.BeginPath();
            pen.Arc(indicator,14,0,360);
            pen.Stroke();
        }

        public void Cancel()
        {
            ReleaseStick(stickId);
            steering=Vector2.zero;
            knob.style.translate=new Translate(0,0);
            shotReady=false;
            ShowAim();
            shoot.text="SHOOT";
            if(contact!=null) contact.HoldShield=false;
            ReleaseAim();
            int old=pointer;
            pointer=-1;
            contact?.Cancel();
            sight.style.display=DisplayStyle.None;
            cancelShot.style.display=DisplayStyle.None;
            status.text="Tap to cushion   /   Drag to push";
            if (owner!=null)
            {
                owner.RemoveFromClassList("pressed");
                if (owner.HasPointerCapture(old)) owner.ReleasePointer(old);
                owner=null;
            }
            thumb.style.translate=new Translate(0,0);
            marker.style.display=DisplayStyle.None;
        }

        bool wasChoosing;
        public void Hide()
        {
            Cancel();
            wasChoosing=false;
            root.RemoveFromClassList("on-ball");
            root.RemoveFromClassList("choosing");
            root.RemoveFromClassList("receiving");
            panel.style.display=DisplayStyle.None;
            contact=null;
        }

        public void Show(BreakPlay current,BreakState snapshot,bool approaching,bool choosing)
        {
            play=current;
            state=snapshot;
            if (contact!=current.Contact)
            {
                Cancel();
                wasChoosing=false;
                contact=current.Contact;
                aim=default;
                if (!contact.FollowUp) { method=ShotMethod.Normal; strengthPercent=75; }
                RefreshFinish();
                root.EnableInClassList("on-ball",contact.FollowUp);
                root.AddToClassList("receiving");
                panel.style.display=DisplayStyle.Flex;
                HighlightFoot();
                status.text="Tap to cushion   /   Drag to push";
            }
            root.EnableInClassList("choosing",choosing);
            if (approaching)
            {
                wasChoosing=false;
                panel.style.display=DisplayStyle.None;
                return;
            }
            if (!contact.Active)
            {
                if(contact.HoldShield && pointer>=0) return;
                if (panel.style.display.value!=DisplayStyle.None) Cancel();
                panel.style.display=DisplayStyle.None;
                return;
            }
            panel.style.display=DisplayStyle.Flex;
            if (wasChoosing && !choosing && pointer<0 && contact.Action==FirstAction.None)
                status.text="Tap to cushion   /   Drag to push";
            if (choosing && pointer<0 && contact.Action==FirstAction.None && !wasChoosing)
                status.text=contact.FollowUp ? "Drag Touch to carry   /   Hold Shield to protect" :
                    "Tap Shoot to aim   /   Drag Touch to move";
            if(pointer<0) ShowAim();
            wasChoosing=choosing;
            presets.style.display=TapMode && !contact.FollowUp ? DisplayStyle.Flex : DisplayStyle.None;
            if (!cancelling && pointer>=0 && action==FirstAction.Touch) PlaceMarker();
            bool early=play.Remaining>=play.FootTicks;
            boots[1].SetEnabled(early);
            boots[2].SetEnabled(early);
            if (pointer<0 && contact.Action!=FirstAction.None)
                status.text=contact.Action==FirstAction.Touch ? "Touch queued" :
                    contact.Action==FirstAction.Pass ? "Return queued" : contact.AimX==0 ?
                        "SHOT QUEUED  /  CENTRE" : contact.AimX<0 ? "SHOT QUEUED  /  LEFT" : "SHOT QUEUED  /  RIGHT";
            else if (!early && !choosing && pointer<0) status.text="Too late to change foot";
        }
    }
}
