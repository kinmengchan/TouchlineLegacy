using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class MatchScreen
    {
        readonly VisualElement hud=new() { name="MatchPad", pickingMode=PickingMode.Ignore };
        readonly Label sight=new() { name="GoalSight", pickingMode=PickingMode.Ignore };
        MatchAction intent;
        int selected,chargeId=-1,defenceSteps;
        double charging;
        bool ChargingShot => chargeId>=0 && aiming && intent==MatchAction.Shoot;
        Vector2 direction;
        Vector2 stickForward=Vector2.up;
        Vector2 ViewForward => eye.Active && eye.Shoulder==0 ? eye.PitchForward :
            eye.Active ? Vector2.up*game.Direction(0) : Vector2.up;
        static Vector2 PitchVector(Vector2 v,Vector2 forward) =>
            new Vector2(forward.y,-forward.x)*v.x+forward*v.y;
        void SteerWorld()
        {
            if(game.CanPrepareTouch && (game.receptionDrillV1 || game.kickQueuedV1 || quickFinger>=0 || passFinger>=0))
            { game.steerX=game.steerY=0; return; }
            var v=PitchVector(direction,stickForward);
            game.steerX=Mathf.RoundToInt(v.x*1000);
            game.steerY=Mathf.RoundToInt(v.y*1000);
        }
        Label charge;
        int displayPower;
        VisualElement thumb,leftLook,rightLook;

        static void PitchDiagram(MeshGenerationContext ctx,VisualElement tile,int index)
        {
            var p=ctx.painter2D;
            float w=tile.layout.width-6;
            void Line(float x,float y,float u,float v)
            {
                p.BeginPath(); p.MoveTo(new Vector2(x,y)); p.LineTo(new Vector2(u,v)); p.Stroke();
            }
            p.strokeColor=new Color32(121,233,233,88); p.lineWidth=1.5f;
            Line(0,8,w,8); Line(w*.25f,8,w*.25f,35); Line(w*.75f,8,w*.75f,35);
            Line(w*.25f,35,w*.75f,35); Line(w*.4f,8,w*.4f,18); Line(w*.6f,8,w*.6f,18); Line(w*.4f,18,w*.6f,18);
            bool defence=index==6 || index==14 || index==15;
            bool wing=index==4 || index==9 || index==10;
            float start=index switch {
                1=>.55f, 2=>.25f, 3=>.7f, 4=>.91f, 5=>.38f, 6=>.32f, 7=>.5f,
                8=>.34f, 9=>.94f, 10=>.05f, 11=>.5f, 12=>.5f, 13=>.58f,
                14=>.7f, 15=>.66f, 16=>.4f, 17=>.26f, _=>.8f
            };
            float end=index switch {
                2=>.73f, 4=>.4f, 6=>.56f, 7=>.58f, 9=>.55f, 10=>.28f, 11=>.76f,
                14=>.64f, 15=>.38f, 16=>.61f, 17=>.83f, _=>.44f
            };
            float sy=wing ? 18 : index==7 || index==12 ? 34 : 56;
            float ey=wing || defence || index==17 || index==16 ? 31 : 12;
            p.lineWidth=2;
            p.strokeColor=new Color32(231,255,63,255);
            Line(start*w,sy,end*w,ey);
            var aim=new Vector2((end-start)*w,ey-sy).normalized;
            var normal=new Vector2(-aim.y,aim.x);
            foreach(int side in new[]{-1,1})
            {
                var tip=new Vector2(end*w,ey)-aim*7+normal*4*side;
                Line(end*w,ey,tip.x,tip.y);
            }
            void Dot(float x,float y,Color color)
            {
                p.fillColor=color; p.BeginPath(); p.Arc(new Vector2(x*w,y),4,0,360); p.Fill();
            }
            Dot(start,sy,new Color32(231,255,63,255));
            Dot(.2f,42,Color.cyan); Dot(.77f,48,Color.cyan);
            Dot(.35f,27,new Color32(255,95,82,255)); Dot(.63f,24,new Color32(255,95,82,255));
        }

        static void ActionSymbol(MeshGenerationContext ctx,VisualElement button,string name)
        {
            var p=ctx.painter2D;
            float size=button.layout.width;
            var center=new Vector2(size*.5f-1,size*.34f-1);
            float scale=size>80 ? 1.45f : .88f;
            Vector2 At(float x,float y) => center+new Vector2(x,y)*scale;
            void Line(float x,float y,float u,float v)
            {
                p.BeginPath(); p.MoveTo(At(x,y)); p.LineTo(At(u,v)); p.Stroke();
            }
            p.lineWidth=size>80 ? 3 : 2;
            p.strokeColor=size>80 ? new Color32(10,39,53,255) : Color.white;
            if(name=="Shoot" || name=="Tackle")
            {
                p.BeginPath(); p.Arc(center,7*scale,0,360); p.Stroke();
                Line(-11,0,-4,0); Line(11,0,4,0); Line(0,-11,0,-4); Line(0,11,0,4);
            }
            else if(name=="Shield" || name=="Contain" || name=="Screen")
            {
                Line(-8,-7,8,-7); Line(-8,-7,-6,4); Line(8,-7,6,4);
                Line(-6,4,0,9); Line(6,4,0,9);
            }
            else if(name=="Carry" || name=="Head")
            {
                p.BeginPath(); p.Arc(center,9*scale,0,360); p.Stroke();
                for(int i=0;i<5;i++)
                {
                    float angle=i*2*Mathf.PI/5;
                    Line(Mathf.Sin(angle)*4,-Mathf.Cos(angle)*4,Mathf.Sin(angle)*9,-Mathf.Cos(angle)*9);
                }
                p.fillColor=p.strokeColor; p.BeginPath(); p.Arc(center,4*scale,0,360); p.Fill();
            }
            else
            {
                if(name=="Feint") { Line(-8,7,0,1); Line(0,1,-5,-3); Line(-5,-3,9,-7); }
                else { Line(-10,6,9,-7); Line(-10,0,-3,-5); }
                Line(9,-7,1,-8); Line(9,-7,7,1);
            }
        }

        Button ActionPad(string name,string title,int right,int bottom,int size,Action press)
        {
            var b=Button(hud,name,title,press,"disc");
            b.style.width=b.style.height=size;
            b.text=title.ToUpperInvariant();
            b.AddToClassList(size>80 ? "hero-action" : "quick-action");
            b.generateVisualContent+=ctx=>ActionSymbol(ctx,b,name);
            b.style.right=right; b.style.bottom=bottom;
            return b;
        }

        Button Chip(string name,string title,int right,int bottom,Action click)
        {
            var b=Button(hud,name,title,click,"chip");
            b.style.right=right; b.style.bottom=bottom;
            return b;
        }

        void Hold(VisualElement target,Action<bool> change)
        {
            int pointer=-1;
            target.RegisterCallback<PointerDownEvent>(e=>{
                if(pointer>=0) return;
                pointer=e.pointerId; target.CapturePointer(pointer); change(true);
            });
            void End(int id)
            {
                if(id!=pointer) return;
                pointer=-1; change(false);
                if(target.HasPointerCapture(id)) target.ReleasePointer(id);
            }
            target.RegisterCallback<PointerUpEvent>(e=>End(e.pointerId));
            target.RegisterCallback<PointerCancelEvent>(e=>End(e.pointerId));
            target.RegisterCallback<PointerCaptureOutEvent>(e=>End(e.pointerId));
        }

        void Steering()
        {
            if(thumb?.parent?.parent==hud) return;
            var pad=Box(hud,"stick");
            pad.name="Stick";
            stickForward=Vector2.up;
            pad.generateVisualContent+=ctx=>{
                var pen=ctx.painter2D;
                pen.lineWidth=2;
                for(int i=0;i<24;i++)
                {
                    float a=i*Mathf.PI/12;
                    var v=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                    pen.strokeColor=i%6==0 ? Color.white : new Color32(153,246,249,130);
                    pen.BeginPath(); pen.MoveTo(new Vector2(56,56)+v*(i%6==0 ? 40 : 47));
                    pen.LineTo(new Vector2(56,56)+v*51); pen.Stroke();
                }
            };
            thumb=Box(pad,"knob");
            thumb.pickingMode=PickingMode.Ignore;
            if(aiming)
            {
                var v=WingerGestures.AimStick(shotX,shotY);
                thumb.style.left=38+WingerGestures.Radius*v.x;
                thumb.style.top=38-WingerGestures.Radius*v.y;
            }
            void Move(Vector2 position)
            {
                Vector2 raw=(position-pad.worldBound.center)/WingerGestures.Radius;
                var v=Vector2.ClampMagnitude(raw,1);
                thumb.style.left=38+44*v.x; thumb.style.top=38+44*v.y;
                direction=new Vector2(v.x,-v.y);
                if(aiming)
                {
                    // Independent axes. A diagonal no longer saturates both coordinates at the rim.
                    // Aim can travel past the frame, even after the visual knob stops.
                    var aim=WingerGestures.Aim(new Vector2(raw.x,-raw.y));
                    shotX=aim.X; shotY=aim.Y;
                }
                else if(picking && v.sqrMagnitude>.04f)
                {
                    SelectRunner(PitchVector(direction,stickForward)*game.Direction(0));
                }
                else if(!game.pending)
                {
                    SteerWorld();
                }
            }
            pad.RegisterCallback<PointerDownEvent>(e=>{
                if(steer>=0 || !game.Manual || game.delegated) return;
                stickForward=ViewForward;
                steer=e.pointerId; pad.CapturePointer(steer); Move(e.position);
            });
            pad.RegisterCallback<PointerMoveEvent>(e=>{ if(steer==e.pointerId) Move(e.position); });
            void Release(int id)
            {
                if(id!=steer) return;
                StopSteering();
                if(!game.pending && !game.CanPrepareTouch)
                {
                    direction=Vector2.zero;
                    thumb.style.left=thumb.style.top=38;
                }
                if(pad.HasPointerCapture(id)) pad.ReleasePointer(id);
            }
            pad.RegisterCallback<PointerUpEvent>(e=>Release(e.pointerId));
            pad.RegisterCallback<PointerCancelEvent>(e=>Release(e.pointerId));
            pad.RegisterCallback<PointerCaptureOutEvent>(e=>Release(e.pointerId));
        }

        readonly int[] targetShirts=new int[11];
        int RunnerNumber(int index) => eye.HeroStyle.ShirtFor(game.squad[index].id);

        void SelectRunner(Vector2 direction)
        {
            float best=float.NegativeInfinity;
            for(int i=0;i<11;i++)
            {
                if(!game.CanTarget(i)) continue;
                var a=game.squad[i];
                var user=game.squad[FullMatch.User];
                var line=new Vector2(a.x-(game.CanPrepareTouch ? user.x : game.x),
                    a.y-(game.CanPrepareTouch ? user.y : game.y))*game.Direction(0);
                float score=Vector2.Dot(line.normalized,direction.normalized)
                    -.14f*Mathf.Abs(direction.magnitude-Mathf.Clamp01(line.magnitude/35000));
                if(score>best) { best=score; selected=i; }
            }
        }

        void RestoreKick()
        {
            aiming=picking=false;
            method=ShotMethod.Normal; effort=75; shotX=shotY=0;
            if(!game.pending || game.defending || game.owner!=FullMatch.User) return;
            var draft=game.kickDraft;
            if(game.shotSelected)
            {
                // Older saves only stored the irreversible choice to shoot.
                aiming=true; intent=MatchAction.Shoot;
                if(!draft.active || draft.action!=intent) return;
                if((uint)draft.style<=(uint)ShotMethod.LowDriven && game.AllowsShot(draft.style))
                    method=draft.style;
            }
            else if(draft.active && draft.action==MatchAction.Head && game.inAir)
            {
                aiming=true; intent=MatchAction.Head;
            }
            else
            {
                if(draft.active && game.CanTarget(draft.target) && game.restart!=Restart.Penalty &&
                    draft.action is MatchAction.Pass or MatchAction.Through or MatchAction.Low or
                        MatchAction.Loft or MatchAction.Lob or MatchAction.Driven or MatchAction.Early or MatchAction.Clear or MatchAction.Cutback)
                {
                    picking=true; intent=draft.action; selected=draft.target;
                }
                return;
            }
            shotX=Mathf.Clamp(draft.side,-1000,1000);
            shotY=Mathf.Clamp(draft.level,-1000,1200);
        }

        void Prepare(MatchAction action)
        {
            if(!game.pending || passFinger>=0) return;
            intent=action;
            if(action==MatchAction.Shoot) game.shotSelected=true;
            aiming=action==MatchAction.Shoot || action==MatchAction.Head;
            picking=!aiming;
            selected=action==MatchAction.Cutback ? game.CutbackRunner() : 8;
            if(selected<0) selected=9;
            if(picking && !game.CanTarget(selected))
                for(int i=0;i<11;i++) if(game.CanTarget(i)) { selected=i; break; }
            effort=75; shotX=shotY=0; method=ShotMethod.Normal;
            Save(); BuildControls(); Render();
        }

        void ReleaseKick()
        {
            if(aiming) Resolve(intent);
            else if(game.Deliver(selected,intent,effort)) Committed();
        }

        void ChargePad()
        {
            displayPower=-1;
            charge=Text(hud,"","charge");
            charge.name="Strike";
            charge.generateVisualContent+=ctx=>{
                var p=ctx.painter2D;
                if(chargeId<0) return;
                p.lineWidth=6; p.strokeColor=ChargingShot && effort>=85 ?
                    new Color32(255,77,64,255) : new Color32(255,204,66,255);
                p.BeginPath(); p.Arc(new Vector2(53,53),49,-90,-90+effort*3.6f); p.Stroke();
            };
            charge.RegisterCallback<PointerDownEvent>(e=>{
                if(chargeId>=0 || !game.pending || paused) return;
                chargeId=e.pointerId; charging=0; effort=1;
                charge.CapturePointer(chargeId);
            });
            void End(int id,bool commit)
            {
                if(id!=chargeId) return;
                chargeId=-1;
                if(charge.HasPointerCapture(id)) charge.ReleasePointer(id);
                if(commit || aiming && intent==MatchAction.Shoot) ReleaseKick();
                else effort=75;
            }
            charge.RegisterCallback<PointerUpEvent>(e=>End(e.pointerId,charge.worldBound.Contains(e.position)));
            charge.RegisterCallback<PointerCancelEvent>(e=>End(e.pointerId,false));
            charge.RegisterCallback<PointerCaptureOutEvent>(e=>End(e.pointerId,false));
        }

        void KickControls()
        {
            ChargePad();
            if(intent!=MatchAction.Shoot)
            {
                var back=Chip("Change","Back",0,144,Back);
                back.style.left=14; back.style.right=StyleKeyword.Auto;
            }
            if(aiming && intent==MatchAction.Shoot)
            {
                string[] names={"Normal","Power","Finesse","Trivela","Chip","Low drive"};
                for(int i=0;i<names.Length;i++)
                {
                    if(!game.AllowsShot((ShotMethod)i)) continue;
                    int index=i;
                    var choice=Chip("Method"+i,names[i],8+(2-i%3)*68,161-i/3*41,()=>{
                        if(chargeId>=0) return;
                        method=(ShotMethod)index;
                        for(int j=0;j<names.Length;j++)
                            hud.Q<Button>("Method"+j)?.EnableInClassList("equipped",j==index);
                        Render();
                    });
                    choice.EnableInClassList("equipped",(int)method==i);
                }
            }
            if(picking)
            {
                void Cycle(int step)
                {
                    for(int n=0;n<11;n++)
                    {
                        selected=(selected+11+step)%11;
                        if(game.CanTarget(selected)) break;
                    }
                    Render();
                }
                Chip("PrevTarget","‹ Prev",79,124,()=>Cycle(-1));
                Chip("NextTarget","Next ›",10,124,()=>Cycle(1));
            }
        }

        void ExitTouch(MatchAction action,Vector2 v,Vector2? basis=null)
        {
            if(!(game.pending || game.CanPrepareTouch) || passFinger>=0) return;
            if(v.sqrMagnitude<.01f && action!=MatchAction.Push) v=Vector2.up;
            var boot=Mathf.Abs(v.x)<.12f ? Boot.Auto : v.x<0 ? Boot.Left : Boot.Right;
            if(action==MatchAction.Push || action==MatchAction.Carry)
                v=PitchVector(v,basis??stickForward)*game.Direction(0);
            int level=Mathf.RoundToInt(v.y*1000);
            // Zero level is reserved for legacy lane-only push commands.
            if(action==MatchAction.Push && level==0) level=1;
            int side=Mathf.RoundToInt(v.x*1000);
            if(game.CanPrepareTouch)
            {
                if(game.PrepareTouch(action,side,level)) Save();
                return;
            }
            if(!game.Choose(action,side,level)) return;
            if(action==MatchAction.Carry) game.ballFoot=boot;
            Committed();
        }

        Label incomingTouch;
        void TouchPad(bool incoming=false)
        {
            var pad=Text(hud,"TOUCH","touch-disc");
            pad.name=incoming ? "ReceiveTouch" : "Carry";
            if(incoming) incomingTouch=pad;
            pad.AddToClassList("hero-action");
            pad.generateVisualContent+=ctx=>ActionSymbol(ctx,pad,"Carry");
            int finger=-1;
            Vector2 start=default,forward=default;
            Vector2 Drag(Vector2 pos) => new Vector2(pos.x-start.x,start.y-pos.y);
            pad.RegisterCallback<PointerDownEvent>(e=>{
                if(finger>=0 || !(incoming ? game.CanPrepareTouch : game.pending) || passFinger>=0) return;
                forward=ViewForward;
                pad.AddToClassList("held"); finger=e.pointerId; start=e.position; pad.CapturePointer(finger);
            });
            pad.RegisterCallback<PointerMoveEvent>(e=>{
                if(finger!=e.pointerId) return;
                float pull=Drag(e.position).magnitude;
                pad.text=pull>WingerGestures.Cancel ? "CANCEL" : pull>WingerGestures.Push ? "PUSH" :
                    pull>=WingerGestures.Tap ? "CARRY" : "TOUCH";
            });
            void Cancel(int id)
            {
                if(finger!=id) return;
                pad.RemoveFromClassList("held"); finger=-1; pad.text="TOUCH";
                if(pad.HasPointerCapture(id)) pad.ReleasePointer(id);
            }
            pad.RegisterCallback<PointerUpEvent>(e=>{
                if(finger!=e.pointerId) return;
                Vector2 drag=Drag(e.position);
                Cancel(finger);
                if(drag.magnitude>WingerGestures.Cancel) return;
                var v=WingerGestures.Touch(drag,direction);
                if(incoming && !game.CanPrepareTouch) return;
                if(v==Vector2.zero)
                {
                    if(!incoming) Resolve(MatchAction.Cushion);
                    else if(game.PrepareTouch(MatchAction.Cushion,0,0)) Save();
                    return;
                }
                bool push=drag.magnitude>WingerGestures.Push;
                if(push) v*=Mathf.Max(.02f,Mathf.InverseLerp(WingerGestures.Push,WingerGestures.Cancel,drag.magnitude));
                ExitTouch(push ? MatchAction.Push : MatchAction.Carry,v,direction.magnitude>.12f ? stickForward : forward);
            });
            pad.RegisterCallback<PointerCancelEvent>(e=>Cancel(e.pointerId));
            pad.RegisterCallback<PointerCaptureOutEvent>(e=>Cancel(e.pointerId));
        }

        bool useScan;
        int passFinger=-1,shieldFinger=-1;
        double passTime;
        Button passPad,activePassPad;
        MatchAction activeDelivery;
        Vector2 passOrigin,passDrag,passAxis,passForward;
        readonly VisualElement passGuide=new() {name="PassGuide",pickingMode=PickingMode.Ignore};
        void DrawPassGuide(MeshGenerationContext ctx)
        {
            if(game==null || selected<0) return;
            int ax=Mathf.RoundToInt(passAxis.x*1000),ay=Mathf.RoundToInt(passAxis.y*1000);
            var point=game.PassTarget(selected,padWeight,ax,ay,activeDelivery,
                useScan ? Meeting.At(eye.RunnerMemory(selected).Last,PassDrill.Reaction) : null);
            var origin=game.CanPrepareTouch ? Meeting.At(game.squad[FullMatch.User]) : game.Ball;
            var rect=passGuide.contentRect;
            if(rect.width<40 || rect.height<40) return;
            Vector3 Project(Point at)
            {
                if(eye.Active) return eye.PitchPoint(at);
                float height=Mathf.Max(1,rect.height-PitchControlsHeight);
                float scale=Mathf.Min(rect.width/72,height/108)*.001f;
                return new Vector3(.5f+at.X*scale/rect.width,1-(height*.5f-at.Y*scale)/rect.height,1);
            }
            var from=Project(origin);
            var to=Project(point);
            if(from.z<=0) return;
            var start=new Vector2(from.x*rect.width,(1-from.y)*rect.height);
            var delta=new Vector2((to.x-from.x)*rect.width,(from.y-to.y)*rect.height);
            if(to.z<0) delta=-delta;
            if(delta.sqrMagnitude<1) return;
            var dir=delta.normalized;
            float reach=to.z<0 ? rect.height+rect.width : delta.magnitude;
            if(dir.x!=0) reach=Mathf.Min(reach,((dir.x>0 ? rect.width-15 : 15)-start.x)/dir.x);
            if(dir.y!=0) reach=Mathf.Min(reach,((dir.y>0 ? rect.height-15 : 15)-start.y)/dir.y);
            if(reach<16) return;
            var tip=start+dir*reach;
            var wing=new Vector2(-dir.y,dir.x)*7;
            var pen=ctx.painter2D;
            void Arrow(Color color,float thickness)
            {
                pen.strokeColor=color; pen.lineWidth=thickness;
                pen.BeginPath(); pen.MoveTo(start+dir*9); pen.LineTo(tip);
                pen.MoveTo(tip-dir*12+wing); pen.LineTo(tip); pen.LineTo(tip-dir*12-wing); pen.Stroke();
            }
            Arrow(new Color32(3,24,43,195),6);
            Arrow(game.AimsAtFeet(selected,ax,ay) ? new Color32(48,255,233,255) : new Color32(236,255,60,255),3);
        }
        int padWeight;

        // Keep keyboard submit on the staged picker. Touch commits on release.
        void DirectPass(Button button,bool incoming=false,MatchAction delivery=MatchAction.Pass)
        {
            if(delivery==MatchAction.Pass) passPad=button;
            string label=button.text;
            button.RegisterCallback<PointerDownEvent>(e=>{
                e.StopImmediatePropagation();
                if(passFinger>=0 || shieldFinger>=0 || quickFinger>=0 || (incoming ? !game.CanPrepareTouch : !game.pending)) return;
                if(incoming) game.steerX=game.steerY=0;
                activePassPad=button; activeDelivery=delivery; passForward=ViewForward;
                passFinger=e.pointerId; passTime=0; passOrigin=e.position; passDrag=default;
                button.CapturePointer(passFinger);
                PreviewPass();
            },TrickleDown.TrickleDown);
            void Drag(Vector2 point)
            {
                passDrag=new Vector2(point.x-passOrigin.x,passOrigin.y-point.y);
                PreviewPass();
            }
            button.RegisterCallback<PointerMoveEvent>(e=>{
                if(passFinger==e.pointerId) Drag(e.position);
            });
            void End(int id,bool deliver)
            {
                if(passFinger!=id) return;
                passFinger=-1;
                if(button.HasPointerCapture(id)) button.ReleasePointer(id);
                button.text=label;
                if(!deliver || (incoming ? !game.CanPrepareTouch : !game.pending) || passDrag.magnitude>WingerGestures.Cancel || selected<0) return;
                int power=padWeight;
                int ax=Mathf.RoundToInt(passAxis.x*1000),ay=Mathf.RoundToInt(passAxis.y*1000);
                if(incoming)
                {
                    if(game.QueuePass(selected,power,ax,ay)) Save();
                    return;
                }
                if(useScan ? game.PassFromScan(selected,eye.RunnerMemory(selected),power,delivery) :
                    game.DeliverPad(selected,power,ax,ay,delivery)) Committed();
            }
            button.RegisterCallback<PointerUpEvent>(e=>{
                if(passFinger!=e.pointerId) return;
                e.StopImmediatePropagation();
                Drag(e.position); End(e.pointerId,true);
            },TrickleDown.TrickleDown);
            button.RegisterCallback<PointerCancelEvent>(e=>End(e.pointerId,false));
            button.RegisterCallback<PointerCaptureOutEvent>(e=>End(e.pointerId,false));
        }

        bool PreviewStick()
        {
            if(!game.pending || passPad?.parent!=hud || passFinger>=0 || shieldFinger>=0 ||
                direction.sqrMagnitude<=.0144f || eye.Shoulder!=0 || paused || aiming || picking ||
                steer<0 && eye.ScannedRunner(game)>=0) return false;
            passAxis=PitchVector(direction,stickForward);
            selected=-1;
            SelectRunner(passAxis*game.Direction(0));
            if(selected<0) return false;
            activeDelivery=MatchAction.Pass;
            useScan=false;
            padWeight=WingerGestures.PassWeight(0,Vector2.zero,passAxis);
            bool feet=game.AimsAtFeet(selected,Mathf.RoundToInt(passAxis.x*1000),Mathf.RoundToInt(passAxis.y*1000));
            passPad.text=feet ? $"PASS #{RunnerNumber(selected)}" : "PASS";
            report.text=(feet ? $"To #{RunnerNumber(selected)}" : "Into space")+
                $"   /   {padWeight}%   /   Hold PASS for power";
            return true;
        }

        void PreviewPass()
        {
            // Ignore right-thumb jitter when the left stick is actively aiming.
            bool dragging=passDrag.magnitude>=(steer>=0 && direction.sqrMagnitude>.0144f ? 18 : WingerGestures.Tap);
            var line=dragging ? Vector2.ClampMagnitude(passDrag/WingerGestures.Push,1) : direction;
            passAxis=Vector2.zero;
            selected=eye.ScannedRunner(game);
            int scanned=selected;
            // A released stick can leave its direction latched. A fresh scanned tap
            // takes priority, while a held stick or deliberate pass drag still overrides.
            if(line.sqrMagnitude>.0144f && (scanned<0 || steer>=0 || dragging))
            {
                selected=-1;
                var basis=dragging ? passForward : stickForward;
                passAxis=PitchVector(line,basis);
                SelectRunner(passAxis*game.Direction(0));
            }
            else if(selected<0)
            {
                int preferred=activeDelivery==MatchAction.Cutback ? game.CutbackRunner() : 8;
                if(activeDelivery!=MatchAction.Pass && game.CanTarget(preferred)) selected=preferred;
                int nearest=selected>=0 ? 0 : int.MaxValue;
                for(int i=0;i<11;i++)
                    if(game.CanTarget(i) && game.GapTo(i)<nearest) { selected=i; nearest=game.GapTo(i); }
            }
            useScan=selected>=0 && selected==scanned && passAxis==Vector2.zero;
            padWeight=WingerGestures.PassWeight(passTime,dragging ? passDrag : Vector2.zero,passAxis);
            activePassPad.text=passDrag.magnitude>WingerGestures.Cancel || selected<0 ? "CANCEL" :
                game.AimsAtFeet(selected,Mathf.RoundToInt(passAxis.x*1000),Mathf.RoundToInt(passAxis.y*1000)) ?
                    $"#{RunnerNumber(selected)}\n{padWeight}%" : $"SPACE\n{padWeight}%";
        }

        void ShieldPad(Button button)
        {
            button.RegisterCallback<PointerDownEvent>(e=>{
                e.StopImmediatePropagation();
                if(shieldFinger>=0 || passFinger>=0 || !game.Choose(MatchAction.Shield)) return;
                SteerWorld();
                shieldFinger=e.pointerId;
                button.CapturePointer(shieldFinger);
                button.text="HOLD";
                budget=0;
                Save();
            },TrickleDown.TrickleDown);
            void End(int id)
            {
                if(id!=shieldFinger) return;
                shieldFinger=-1;
                if(button.HasPointerCapture(id)) button.ReleasePointer(id);
                if(game.owner!=FullMatch.User || !game.shield) return;
                game.shield=false;
                game.carryUntil=game.tick+1;
                Committed();
            }
            button.RegisterCallback<PointerUpEvent>(e=>End(e.pointerId),TrickleDown.TrickleDown);
            button.RegisterCallback<PointerCancelEvent>(e=>End(e.pointerId));
            button.RegisterCallback<PointerCaptureOutEvent>(e=>End(e.pointerId));
        }

        void TechniquePad()
        {
            bool basic=game.Allows(Technique.Feint);
            string title=basic ? "FEINT ↑" : "SKILL ↑";
            var pad=ActionPad("Feint",title,147,120,54,()=>ExitTouch(basic ? MatchAction.Feint : MatchAction.Carry,direction));
            DribbleMove[] moves={DribbleMove.Cut,DribbleMove.Stepover,DribbleMove.StopGo};
            string[] names={"CUT","STEP OVER","STOP & GO"};
            var tabs=new Label[3];
            for(int i=0;i<tabs.Length;i++)
            {
                tabs[i]=Text(hud,names[i],"dribble-tab");
                tabs[i].style.right=139+(1-i)*74;
                tabs[i].pickingMode=PickingMode.Ignore;
                Show(tabs[i],false);
            }
            int finger=-1,selected=-1;
            bool dragged=false;
            Vector2 start=default;
            void Track(Vector2 position)
            {
                var delta=position-start;
                if(delta.magnitude>18) dragged=true;
                if(delta.magnitude<22 || delta.y>15 || delta.magnitude>153) selected=-1;
                else if(delta.y<=-38 && delta.y>=-94 && Mathf.Abs(delta.x)<111)
                    selected=delta.x< -37 ? 0 : delta.x>37 ? 2 : 1;
                for(int i=0;i<tabs.Length;i++) tabs[i].EnableInClassList("selected",selected==i);
                if(selected>=0 && !game.Allows((Technique)moves[selected])) selected=-1;
                pad.text=dragged && selected<0 ? "CANCEL" : title;
            }
            void Reset(int id)
            {
                if(id!=finger) return;
                finger=-1;
                if(pad.HasPointerCapture(id)) pad.ReleasePointer(id);
                foreach(var tab in tabs) Show(tab,false);
                pad.text=title;
            }
            pad.RegisterCallback<PointerDownEvent>(e=>{
                e.StopImmediatePropagation();
                if(finger>=0 || passFinger>=0 || !game.CanUseDribble) return;
                finger=e.pointerId; start=e.position; selected=-1; dragged=false;
                pad.CapturePointer(finger);
                for(int i=0;i<tabs.Length;i++) Show(tabs[i],game.Allows((Technique)moves[i]));
                Track(start);
            },TrickleDown.TrickleDown);
            pad.RegisterCallback<PointerMoveEvent>(e=>{
                if(e.pointerId==finger) Track(e.position);
            });
            pad.RegisterCallback<PointerUpEvent>(e=>{
                if(e.pointerId!=finger) return;
                e.StopImmediatePropagation();
                Track(e.position);
                Reset(e.pointerId);
                if(!game.CanUseDribble || passFinger>=0) return;
                if(!dragged) { ExitTouch(basic ? MatchAction.Feint : MatchAction.Carry,direction); return; }
                if(selected<0) return;
                var move=moves[selected];
                var v=direction.sqrMagnitude<.01f ? Vector2.up : direction;
                if(game.ChooseDribble(move,Mathf.RoundToInt(v.x*1000),Mathf.RoundToInt(v.y*1000))) Committed();
            },TrickleDown.TrickleDown);
            pad.RegisterCallback<PointerCancelEvent>(e=>Reset(e.pointerId));
            pad.RegisterCallback<PointerCaptureOutEvent>(e=>Reset(e.pointerId));
        }

        void Decisions()
        {
            Steering();
            if(aiming || picking) { KickControls(); return; }
            void Action(MatchAction a,string text,int right,int bottom,int size=61)
            {
                var pad=ActionPad(a.ToString(),text,right,bottom,size,()=>{
                    if(a==MatchAction.Push || a==MatchAction.Feint)
                    {
                        ExitTouch(a,direction);
                    }
                    else if(game.defending)
                    {
                        var v=direction;
                        int d=game.Direction(0);
                        var line=PitchVector(v,stickForward)*d;
                        bool slide=a==MatchAction.Slide;
                        if(slide ? game.Choose(a,Mathf.RoundToInt(line.x*1000),Mathf.RoundToInt(line.y*1000)) : game.Choose(a))
                        {
                            Committed();
                            game.steerX=(int)(v.x*d*1000); game.steerY=(int)(v.y*d*1000);
                            defenceSteps=8;
                        }
                    }
                    else if(a==MatchAction.Shield || a==MatchAction.Cushion) Resolve(a);
                    else Prepare(a);
                });
                if(a==MatchAction.Pass) DirectPass(pad);
                if(a==MatchAction.Shield) ShieldPad(pad);
            }
            if(game.defending)
            {
                Action(MatchAction.Contain,"JOCKEY",13,12,96);
                Action(MatchAction.Tackle,"Tackle",10,117);
                Action(MatchAction.Screen,"Screen",78,117);
                if(game.restart==Restart.None && !game.inAir)
                    Action(MatchAction.Slide,"SLIDE",147,120,54);
                Action(MatchAction.Recover,"Recover",115,24);
                return;
            }
            if(game.restart==Restart.Penalty)
            {
                Action(MatchAction.Shoot,"SHOOT",10,117);
                return;
            }
            if(game.inAir)
            {
                Action(MatchAction.Head,"HEADER",12,12,98);
                Action(MatchAction.Cushion,"Control",115,27);
                Action(MatchAction.Clear,"Clear",10,117);
                Action(MatchAction.Pass,"Pass",78,117);
                return;
            }
            bool open=game.restart==Restart.None;
            if(open)
            {
                TouchPad();
                Action(MatchAction.Shield,"Shield",115,25);
                if(game.CanUseDribble) TechniquePad();
                else if(game.Allows(Technique.Feint)) Action(MatchAction.Feint,"Feint",147,120,54);
            }
            Action(MatchAction.Pass,"Pass",77,116,62);
            if(game.restart!=Restart.Indirect && game.restart!=Restart.Throw && game.restart!=Restart.Corner)
                Action(MatchAction.Shoot,"Shoot",10,117);
            DeliveryControls();
        }

        void DeliveryControls()
        {
            Button Delivery(MatchAction action,string label,int column,int row)
            {
                var pad=Chip(action.ToString(),label,9+column*69,185+row*48,()=>Prepare(action));
                pad.style.height=44;
                DirectPass(pad,delivery:action);
                return pad;
            }
            Delivery(MatchAction.Through,"THROUGH",1,0);
            if(game.restart==Restart.Throw) return;
            if(game.CrossContext) Delivery(MatchAction.Loft,"CROSS",0,0);
            else Delivery(MatchAction.Lob,"LOB",0,0);

            var options=new[]{
                Delivery(MatchAction.Low,"LOW",2,1),
                Delivery(MatchAction.Driven,"DRIVEN",1,1),
                Delivery(MatchAction.Early,"EARLY",0,1),
                Delivery(MatchAction.Cutback,"CUTBACK",2,2),
                Delivery(MatchAction.Clear,"CLEAR",1,2),
                Delivery(game.CrossContext ? MatchAction.Lob : MatchAction.Loft,
                    game.CrossContext ? "LOB" : "FLOAT",0,2)
            };
            bool expanded=false;
            Button more=null;
            void Show(bool value)
            {
                expanded=value;
                more.text=value ? "CLOSE" : "MORE +";
                more.EnableInClassList("equipped",value);
                foreach(var pad in options) pad.style.display=value ? DisplayStyle.Flex : DisplayStyle.None;
            }
            more=Chip("Deliveries","MORE +",147,185,()=>{ if(passFinger<0) Show(!expanded); });
            more.style.height=44;
            Show(false);
        }

        Button callPad,quickPass,quickShot,ratePad,simulatePad;
        int quickFinger=-1;
        double quickTime;
        ShotMethod quickStyle;
        void QueueStrike()
        {
            var aim=WingerGestures.Aim(direction);
            int power=quickTime>1 ? FullMatch.MaxPower+1 : WingerGestures.PassPower(quickTime);
            if(game.QueueShot(aim.X,aim.Y,power,quickStyle)) Save();
            quickFinger=-1;
        }

        void FirstTimePads()
        {
            TouchPad(true);
            quickPass=ActionPad("ReceivePass","Pass",77,116,62,()=>{});
            DirectPass(quickPass,true);
            quickShot=ActionPad("ReceiveShot","Shoot",10,117,61,()=>{});
            Vector2 origin=default;
            quickShot.RegisterCallback<PointerDownEvent>(e=>{
                e.StopImmediatePropagation();
                if(!game.CanPrepareTouch || game.kickQueuedV1 || quickFinger>=0 || passFinger>=0) return;
                game.steerX=game.steerY=0;
                origin=e.position; quickFinger=e.pointerId; quickTime=0; quickStyle=ShotMethod.Normal;
                quickShot.CapturePointer(quickFinger);
            },TrickleDown.TrickleDown);
            quickShot.RegisterCallback<PointerMoveEvent>(e=>{
                if(e.pointerId!=quickFinger) return;
                Vector2 drag=(Vector2)e.position-origin;
                var style=drag.magnitude<18 ? ShotMethod.Normal : Mathf.Abs(drag.y)>Mathf.Abs(drag.x) ?
                    (drag.y<0 ? ShotMethod.Power : ShotMethod.LowDriven) :
                    (drag.x<0 ? ShotMethod.Finesse : ShotMethod.Trivela);
                quickStyle=game.AllowsShot(style) ? style : ShotMethod.Normal;
            });
            quickShot.RegisterCallback<PointerUpEvent>(e=>{
                if(e.pointerId!=quickFinger) return;
                e.StopImmediatePropagation();
                QueueStrike();
                if(quickShot.HasPointerCapture(e.pointerId)) quickShot.ReleasePointer(e.pointerId);
            },TrickleDown.TrickleDown);
            quickShot.RegisterCallback<PointerCaptureOutEvent>(e=>{ if(e.pointerId==quickFinger) quickFinger=-1; });
            quickShot.RegisterCallback<PointerCancelEvent>(e=>{ if(e.pointerId==quickFinger) quickFinger=-1; });
        }

        Label sprintPad;
        int lastReserve;
        void PlayControls()
        {
            if(!game.Manual && !game.Practice && revisit==null)
            {
                if(!game.delegated)
                {
                    var skip=Chip("SkipToResult","SKIP TO RESULT  ›",12,18,SkipToResult);
                    skip.style.width=162; skip.style.height=50;
                    skip.AddToClassList("equipped");
                }
                return;
            }
            if(game.Manual && !game.delegated)
            {
                Steering();
                if((!game.Practice || game.receptionDrillV1) && revisit==null) FirstTimePads();
                callPad=ActionPad("Signal","CALL",12,12,92,()=>game.Call());
                sprintPad=Text(hud,"SPRINT","sprint");
                sprintPad.name="Sprint";
                lastReserve=-1;
                Hold(sprintPad,active=>{ if(game!=null) game.sprinting=active; });
            }
            ratePad=Chip("Rate",speed+"x",8,123,()=>{
                speed=speed==1 ? 4 : speed==4 ? 12 : speed==12 ? 48 : 1;
                game.delegated=false; BuildControls();
            });
            if(game.Practice)
            {
                simulatePad=null;
                if(!reviewing && !game.Lesson)
                    simulatePad=Chip("ResetPlay","Restart",76,123,()=>Start(game.RetryDrill(game.seed)));
            }
            else if(revisit==null) simulatePad=Chip("Simulate",game.delegated ? "Control" : "Simulate",76,123,()=>{
                game.delegated=!game.delegated; speed=game.delegated ? 240 : 12; BuildControls();
            });
        }

        void DrawPad()
        {
            if(sprintPad?.parent==hud)
            {
                int reserve=game.Spent ? -3 : !game.CanSprint ? -2 : game.SprintPercent;
                if(lastReserve!=reserve)
                {
                    lastReserve=reserve;
                    sprintPad.text=reserve==-3 ? "TIRED" : reserve==-2 ? "REST" : $"SPRINT\n{reserve}%";
                    sprintPad.EnableInClassList("winded",reserve<0);
                }
            }
            if(incomingTouch!=null)
            {
                bool ready=game.CanPrepareTouch && !game.kickQueuedV1;
                Show(incomingTouch,ready); Show(quickPass,ready); Show(quickShot,ready);
                Show(ratePad,!game.CanPrepareTouch);
                if(simulatePad!=null) Show(simulatePad,!game.CanPrepareTouch);
                if(quickFinger>=0) { quickShot.text=WingerGestures.PassPower(quickTime)+"%"; report.text=quickStyle+"   /   Release before contact"; }
                else quickShot.text="SHOOT";
                if(passFinger>=0 && ready) PreviewPass();
            }
            if(leftLook!=null)
            {
                bool canLook=!broadcast && !game.celebrate && game.Manual &&
                    !game.delegated && (game.team==0 || game.DefensiveView) && !game.shot && game.restart==Restart.None;
                Show(leftLook,canLook); Show(rightLook,canLook);
            }
            Show(sight,aiming && !paused && eye.Active);
            if(shieldFinger>=0) report.text="SHIELD    /    Release to exit";
            if(paused || !game.pending) return;
            if(aiming)
            {
                eye.FrameGoal(game);
                Vector3 point=eye.GoalPoint(game.Direction(0),shotX,shotY,method);
                sight.style.left=point.x*field.contentRect.width-10;
                sight.style.top=(1-point.y)*field.contentRect.height-10;
                bool outside=Mathf.Abs(shotX)*4>=3550 || FullMatch.GoalHeight(shotY,method)>=2330;
                sight.EnableInClassList("outside",outside);
                report.text=ChargingShot && effort>=85 ? "RELEASE NOW    /    Over 100% misses" :
                    outside ? "Outside frame    /    Adjust aim" :
                    chargeId>=0 && effort>(game.restart==Restart.Penalty ? 95 : 80) && intent==MatchAction.Shoot ?
                    "High power    /    Less control" : chargeId>=0 ? "Release to strike    /    Power locks on release" :
                    intent==MatchAction.Shoot ? (game.ContactFoot==Boot.Left ? "Left foot" : "Right foot")+
                    "   /   Aim with stick   /   Hold to charge" : "Aim left stick   /   Hold to charge   /   Release";
            }
            if(passFinger<0 && passPad!=null && passPad.parent==hud)
            {
                int runner=eye.ScannedRunner(game);
                passPad.EnableInClassList("equipped",runner>=0);
                if(runner>=0 && !aiming && !picking && shieldFinger<0)
                    report.text=$"#{RunnerNumber(runner)}  {eye.ReadLane}   /   "+
                        (eye.ReadLane=="SCREENED" ? "Lane blocked" : "Tap PASS for a measured ball");
                passPad.text=runner<0 ? "PASS" : $"PASS #{RunnerNumber(runner)}";
            }
            if(passFinger>=0)
            {
                PreviewPass();
                report.text=(activeDelivery==MatchAction.Loft ? "FLOAT" : activeDelivery.ToString().ToUpperInvariant())+
                    (game.ContactFoot==Boot.Left ? "   /   Left foot" : "   /   Right foot")+
                    (useScan ? "   /   Scanned pass" : "   /   Flick or hold for power");
            }
            if(picking) report.text=$"Aim at #{RunnerNumber(selected)}    /    Hold to charge";
            if(aiming || picking)
            {
                int power=chargeId<0 ? 0 : effort;
                if(displayPower!=power)
                {
                    displayPower=power;
                    charge.text=intent.ToString().ToUpperInvariant()+"\n"+(power==0 ? "HOLD" : power+"%");
                    charge.MarkDirtyRepaint();
                }
            }
        }
    }
}
