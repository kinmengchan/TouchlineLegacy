using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    // Decorative coordinates are relative to the top-aligned 864 x 1821 illustration.
    internal sealed class MatchdayEffects
    {
        readonly VisualElement lights = new() { name = "StadiumLights", pickingMode = PickingMode.Ignore };
        readonly VisualElement kickoff;
        readonly VisualElement home;
        readonly IVisualElementScheduledItem timer;
        float time;

        public MatchdayEffects(VisualElement stage, VisualElement home, VisualElement kickoff)
        {
            this.home = home;
            this.kickoff = kickoff;
            lights.StretchToParentSize();
            lights.generateVisualContent += DrawStadium;
            stage.Insert(0, lights);
            timer = lights.schedule.Execute(Tick).Every(33);
        }

        public void SetMotion(bool enabled)
        {
            lights.style.display = enabled ? DisplayStyle.Flex : DisplayStyle.None;
            lights.parent.EnableInClassList("still", !enabled);
            if (enabled) timer.Resume();
            else timer.Pause();
            kickoff.MarkDirtyRepaint();
        }

        void Tick()
        {
            time = Time.unscaledTime;
            lights.MarkDirtyRepaint();
            if (home.style.display.value == DisplayStyle.Flex)
                kickoff.MarkDirtyRepaint();
        }

        void DrawStadium(MeshGenerationContext ctx)
        {
            var p = ctx.painter2D;
            float w = lights.contentRect.width, h = w * 1821 / 864;
            // Stagger gentle glints along the stands, away from the player's face.
            for (int i = 0; i < 9; i++)
            {
                float t = Mathf.Repeat(time * .22f + i * .618f, 1);
                if (t > .28f) continue;
                float strength = Mathf.Sin(t * Mathf.PI / .28f);
                float x = i < 5 ? .035f + i * .041f : .79f + (i-5) * .055f;
                float y = i < 5 ? .456f + .041f*Mathf.Sin(Mathf.PI*x) : .501f;
                var center = new Vector2(w*x, h*(y + .013f*(i%2)));
                for (int j = 3; j > 0; j--)
                {
                    p.fillColor = new Color(.5f, .94f, 1, strength*.25f/j);
                    p.BeginPath(); p.Arc(center, strength*j*5, 0, 360); p.Fill();
                }
                p.strokeColor = new Color(1, 1, 1, strength);
                p.lineWidth = 1.6f;
                Line(p, center, Vector2.right * strength * 10);
                Line(p, center, Vector2.up * strength * 6);
            }

            // Short, windblown foil strips at the edges of the pitch.
            for (int i = 0; i < 18; i++)
            {
                float age = Mathf.Repeat(time*(.12f+.018f*(i%4)) + i*.38197f, 1);
                float phase = i*13 + time*2;
                float x = .05f + (i%5)*.045f + .04f*Mathf.Sin(phase) + age*.1f;
                if (i%2 == 0) x = 1-x;
                var center = new Vector2(w*x, h*(.75f - age*.42f));
                Color tint = i%3 == 0 ? Color.white : i%3 == 1 ? new Color(1,.86f,.13f) : new Color(0,1,.94f);
                tint.a = .9f*Mathf.Sin(age*Mathf.PI);
                p.strokeColor = tint;
                p.lineWidth = 1.2f + i%3;
                Line(p, center, new Vector2(3 + i%4, -2 + Mathf.Sin(phase)*3));
            }
        }

        static void Line(Painter2D p, Vector2 center, Vector2 radius)
        {
            p.BeginPath(); p.MoveTo(center-radius); p.LineTo(center+radius); p.Stroke();
        }

        public void Shine(Painter2D p, float width, float height)
        {
            if (!timer.isActive) return;
            float pulse = .5f + .5f*Mathf.Sin(time*3);
            for (int i = 1; i <= 3; i++)
            {
                p.lineWidth = 3*i;
                p.strokeColor = new Color(.86f, 1, .04f, (.06f+.12f*pulse)/i);
                p.BeginPath();
                p.MoveTo(new Vector2(height/2, 1)); p.LineTo(new Vector2(width-2, 1));
                p.LineTo(new Vector2(width-height/2, height-1)); p.LineTo(new Vector2(2, height-1));
                p.ClosePath(); p.Stroke();
            }
            float t = Mathf.Repeat(time, 3.6f);
            if (t > 1) return;
            float edge = Mathf.Lerp(height/2, width-2, t);
            Band(edge, 36, .5f);
            Band(edge-44, 7, .8f);

            void Band(float right, float size, float opacity)
            {
                float left = Mathf.Max(height/2, right-size);
                if (right <= left) return;
                float shift = height/2-2;
                p.fillColor = new Color(1,1,1,opacity);
                p.BeginPath(); p.MoveTo(new Vector2(left,1)); p.LineTo(new Vector2(right,1));
                p.LineTo(new Vector2(right-shift,height-1)); p.LineTo(new Vector2(left-shift,height-1));
                p.ClosePath(); p.Fill();
            }
        }
    }
}
