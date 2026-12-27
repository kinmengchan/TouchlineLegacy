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
        Label charge;
        int displayPower;
        VisualElement thumb,leftLook,rightLook;

        Button ActionPad(string name,string title,int right,int bottom,int size,Action press)
        {
            var b=Button(hud,name,title,press,"disc");
            b.style.width=b.style.height=size;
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
            var pad=Box(hud,"stick");
            pad.name="Stick";
            thumb=Box(pad,"knob");
            thumb.pickingMode=PickingMode.Ignore;
            void Move(Vector2 position)
            {
                Vector2 raw=(position-pad.worldBound.center)/44;
                var v=Vector2.ClampMagnitude(raw,1);
                thumb.style.left=38+44*v.x; thumb.style.top=38+44*v.y;
                direction=new Vector2(v.x,-v.y);
                if(aiming)
                {
                    // Independent axes. A diagonal no longer saturates both coordinates at the rim.
                    // Aim can travel past the frame, even after the visual knob stops.
                    var aim=raw*.94f;
                    shotX=Mathf.Clamp(Mathf.RoundToInt(850*aim.x),-1000,1000);
                    shotY=Mathf.Clamp(Mathf.RoundToInt(-1000*aim.y),-1000,1200);
                }
                else if(picking && v.sqrMagnitude>.04f)
                {
                    float best=float.NegativeInfinity;
                    for(int i=0;i<11;i++)
                    {
                        if(!game.CanTarget(i)) continue;
                        var a=game.squad[i];
                        var line=new Vector2(a.x-game.x,a.y-game.y)*game.Direction(0);
                        float score=Vector2.Dot(line.normalized,direction.normalized)
                            -.14f*Mathf.Abs(v.magnitude-Mathf.Clamp01(line.magnitude/35000));
                        if(score>best) { best=score; selected=i; }
                    }
                }
                else if(!game.pending)
                {
                    int d=eye.Active ? game.Direction(0) : 1;
                    game.steerX=(int)(direction.x*d*1000); game.steerY=(int)(direction.y*d*1000);
                }
            }
            pad.RegisterCallback<PointerDownEvent>(e=>{
                if(steer>=0 || !game.Manual || game.delegated) return;
                steer=e.pointerId; pad.CapturePointer(steer); Move(e.position);
            });
            pad.RegisterCallback<PointerMoveEvent>(e=>{ if(steer==e.pointerId) Move(e.position); });
            void Release(int id)
            {
                if(id!=steer) return;
                StopSteering();
                if(!game.pending) thumb.style.left=thumb.style.top=38;
                if(pad.HasPointerCapture(id)) pad.ReleasePointer(id);
            }
            pad.RegisterCallback<PointerUpEvent>(e=>Release(e.pointerId));
            pad.RegisterCallback<PointerCancelEvent>(e=>Release(e.pointerId));
            pad.RegisterCallback<PointerCaptureOutEvent>(e=>Release(e.pointerId));
        }

        void Prepare(MatchAction action)
        {
            intent=action;
            if(action==MatchAction.Shoot) { game.shotSelected=true; Save(); }
            aiming=action==MatchAction.Shoot || action==MatchAction.Head;
            picking=!aiming;
            selected=action==MatchAction.Cutback ? 9 : 8;
            if(picking && !game.CanTarget(selected))
                for(int i=0;i<11;i++) if(game.CanTarget(i)) { selected=i; break; }
            effort=75; shotX=shotY=0; method=ShotMethod.Normal;
            BuildControls(); Render();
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
                    int index=i;
                    var choice=Chip("Method"+i,names[i],8+(2-i%3)*68,161-i/3*41,()=>{
                        if(chargeId>=0) return;
                        method=(ShotMethod)index;
                        for(int j=0;j<names.Length;j++)
                            hud.Q<Button>("Method"+j).EnableInClassList("equipped",j==index);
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

        void ExitTouch(MatchAction action,Vector2 v)
        {
            if(v.sqrMagnitude<.01f) v=Vector2.up;
            int level=Mathf.RoundToInt(v.y*1000);
            // Zero level is reserved for legacy lane-only push commands.
            if(action==MatchAction.Push && level==0) level=1;
            if(game.Choose(action,Mathf.RoundToInt(v.x*1000),level)) Committed();
        }

        void TouchPad()
        {
            var pad=Text(hud,"TOUCH","touch-disc");
            pad.name="Carry";
            int finger=-1;
            Vector2 start=default;
            Vector2 Drag(Vector2 pos) => new Vector2(pos.x-start.x,start.y-pos.y);
            pad.RegisterCallback<PointerDownEvent>(e=>{
                if(finger>=0) return;
                finger=e.pointerId; start=e.position; pad.CapturePointer(finger);
            });
            pad.RegisterCallback<PointerMoveEvent>(e=>{
                if(finger!=e.pointerId) return;
                float pull=Drag(e.position).magnitude;
                pad.text=pull>122 ? "CANCEL" : pull>56 ? "PUSH" : "TOUCH";
            });
            void Cancel(int id)
            {
                if(finger!=id) return;
                finger=-1; pad.text="TOUCH";
                if(pad.HasPointerCapture(id)) pad.ReleasePointer(id);
            }
            pad.RegisterCallback<PointerUpEvent>(e=>{
                if(finger!=e.pointerId) return;
                Vector2 drag=Drag(e.position);
                Cancel(finger);
                if(drag.magnitude>122) return;
                var v=drag.magnitude>7 ? drag.normalized : direction;
                ExitTouch(drag.magnitude>56 ? MatchAction.Push : MatchAction.Carry,v);
            });
            pad.RegisterCallback<PointerCancelEvent>(e=>Cancel(e.pointerId));
            pad.RegisterCallback<PointerCaptureOutEvent>(e=>Cancel(e.pointerId));
        }

        void Decisions()
        {
            if(aiming || picking || game.defending || game.restart==Restart.None && !game.inAir) Steering();
            if(aiming || picking) { KickControls(); return; }
            void Action(MatchAction a,string text,int right,int bottom,int size=61)
            {
                ActionPad(a.ToString(),text,right,bottom,size,()=>{
                    if(a==MatchAction.Push || a==MatchAction.Feint)
                    {
                        ExitTouch(a,direction);
                    }
                    else if(game.defending)
                    {
                        var v=direction;
                        int d=game.Direction(0);
                        if(game.Choose(a))
                        {
                            Committed();
                            game.steerX=(int)(v.x*d*1000); game.steerY=(int)(v.y*d*1000);
                            defenceSteps=8;
                        }
                    }
                    else if(a==MatchAction.Shield || a==MatchAction.Cushion) Resolve(a);
                    else Prepare(a);
                });
            }
            if(game.defending)
            {
                Action(MatchAction.Contain,"JOCKEY",13,12,96);
                Action(MatchAction.Tackle,"Tackle",10,117);
                Action(MatchAction.Screen,"Screen",78,117);
                Action(MatchAction.Recover,"Recover",115,24);
                return;
            }
            if(game.restart==Restart.Penalty)
            {
                Action(MatchAction.Shoot,"SHOOT",12,12,100);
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
                Action(MatchAction.Push,"Push",146,117);
                Action(MatchAction.Feint,"Feint",214,117);
            }
            Action(MatchAction.Pass,"Pass",open ? 78 : 12,open ? 117 : 12,open ? 61 : 94);
            if(game.restart!=Restart.Indirect && game.restart!=Restart.Throw && game.restart!=Restart.Corner)
                Action(MatchAction.Shoot,"Shoot",open ? 10 : 111,open ? 117 : 26);
            var extras=Box(hud,"extras");
            void Extra(MatchAction a,string title) => Button(extras,a.ToString(),title,()=>Prepare(a),"option");
            Extra(MatchAction.Through,"Through");
            if(game.restart==Restart.Throw) return;
            if(open || game.restart==Restart.Corner || game.restart==Restart.FreeKick)
            {
                Extra(MatchAction.Low,"Low");
                Extra(MatchAction.Loft,"Loft");
            }
            Extra(MatchAction.Cutback,"Cutback");
            Extra(MatchAction.Clear,"Clear");
        }

        void PlayControls()
        {
            if(game.Manual && !game.delegated)
            {
                Steering();
                ActionPad("Signal","CALL",12,12,92,()=>game.Call());
                var sprint=Text(hud,"SPRINT","sprint");
                Hold(sprint,active=>{ if(game!=null) game.sprinting=active; });
            }
            Chip("Rate",speed+"x",8,123,()=>{
                speed=speed==1 ? 4 : speed==4 ? 12 : speed==12 ? 48 : 1;
                game.delegated=false; BuildControls();
            });
            if(game.Practice)
            {
                if(!reviewing) Chip("ResetPlay","Restart",76,123,()=>Start(FullMatch.Start(game.seed,game.scenario)));
            }
            else Chip("Simulate",game.delegated ? "Control" : "Simulate",76,123,()=>{
                game.delegated=!game.delegated; speed=game.delegated ? 240 : 12; BuildControls();
            });
        }

        void DrawPad()
        {
            if(leftLook!=null)
            {
                bool canLook=eye.Active && !broadcast && !game.DefensiveView && !game.celebrate;
                Show(leftLook,canLook); Show(rightLook,canLook);
            }
            Show(sight,aiming && !paused && eye.Active);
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
                    "Aim left stick   /   Hold to charge   /   Release";
            }
            if(picking) report.text=$"Aim at #{selected+1}    /    Hold to charge";
            if(aiming || picking)
            {
                if(displayPower!=effort)
                {
                    displayPower=effort;
                    charge.text=intent.ToString().ToUpperInvariant()+"\n"+effort+"%";
                    charge.MarkDirtyRepaint();
                }
            }
        }
    }
}
