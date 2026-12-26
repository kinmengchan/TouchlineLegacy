using System;
using Touchline.Gameplay;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    // Capture each pointer independently, including drags outside the original pad.
    internal sealed class RunControls
    {
        readonly VisualElement knob;
        readonly VisualElement[] targets = new VisualElement[3];
        readonly int[] pointers = { -1, -1, -1 };
        readonly Label call;
        Vector2 origin;
        WingerRun run;
        float feedbackUntil;

        public RunControls(VisualElement row, Action pause)
        {
            var stick = new VisualElement { name = "Steer" };
            var baseRing = new VisualElement { name = "Pad", pickingMode = PickingMode.Ignore };
            knob = new VisualElement { name = "Knob", pickingMode = PickingMode.Ignore };
            baseRing.Add(knob);
            stick.Add(baseRing);
            row.Add(stick);
            row.Add(new Button(pause) { name = "Pause", text = "II" });
            call = new Label("CALL") { name = "Call" };
            var sprint = new Label("SPRINT") { name = "Sprint" };
            row.Add(call);
            row.Add(sprint);
            Bind(stick,RunControl.Steer);
            Bind(sprint,RunControl.Sprint);
            Bind(call,RunControl.Call);
        }

        public void Reset(WingerRun next)
        {
            Cancel();
            run = next;
            feedbackUntil = 0;
            call.text = "CALL";
        }

        void Bind(VisualElement target, RunControl control)
        {
            int slot = (int)control;
            targets[slot] = target;
            target.RegisterCallback<PointerDownEvent>(e =>
            {
                if (e.button != 0 || !run.Input(e.pointerId,control,RunPhase.Down)) return;
                pointers[slot] = e.pointerId;
                target.CapturePointer(e.pointerId);
                target.AddToClassList("held");
                if (control == RunControl.Steer) origin = e.position;
                if (control == RunControl.Call)
                {
                    call.text = "CALLED";
                    feedbackUntil = Time.unscaledTime + .65f;
                }
                e.StopPropagation();
            });
            if (control == RunControl.Steer)
                target.RegisterCallback<PointerMoveEvent>(e =>
                {
                    if (e.pointerId != pointers[slot]) return;
                    var delta = Vector2.ClampMagnitude((Vector2)e.position-origin,34);
                    knob.style.translate = new Translate(delta.x,delta.y);
                    run.Input(e.pointerId,control,RunPhase.Move,
                        Mathf.RoundToInt(delta.x*1000/34),Mathf.RoundToInt(-delta.y*1000/34));
                });
            target.RegisterCallback<PointerUpEvent>(e => End(control,e.pointerId,RunPhase.Up));
            target.RegisterCallback<PointerCancelEvent>(e => End(control,e.pointerId,RunPhase.Cancel));
            target.RegisterCallback<PointerCaptureOutEvent>(e => End(control,e.pointerId,RunPhase.Cancel));
        }

        void End(RunControl control, int pointer, RunPhase phase)
        {
            int slot = (int)control;
            if (pointer < 0 || pointers[slot] != pointer) return;
            pointers[slot] = -1;
            run.Input(pointer,control,phase);
            var target = targets[slot];
            target.RemoveFromClassList("held");
            if (control == RunControl.Steer) knob.style.translate = new Translate(0,0);
            if (target.HasPointerCapture(pointer)) target.ReleasePointer(pointer);
        }

        public void Cancel()
        {
            for (int i=0;i<pointers.Length;i++) End((RunControl)i,pointers[i],RunPhase.Cancel);
        }

        public void Refresh()
        {
            if (call.text != "CALL" && Time.unscaledTime >= feedbackUntil && !run.Held(RunControl.Call))
                call.text = "CALL";
        }
    }
}
