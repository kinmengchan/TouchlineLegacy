using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class FoundationScreen : MonoBehaviour
    {
        [SerializeField] StyleSheet styles;
        VisualElement page;
        bool loading;

        void OnEnable()
        {
            loading = false;
            var root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            root.styleSheets.Add(styles);
            root.AddToClassList("screen");
            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.style.flexGrow = 1;
            scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.contentContainer.style.flexGrow = 1;
            root.Add(scroll);
            page = new VisualElement();
            page.AddToClassList("page");
            scroll.Add(page);
            root.RegisterCallback<GeometryChangedEvent>(_ => FitSafeArea(root));
            scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(e =>
                page.style.minHeight = e.newRect.height);
            FitSafeArea(root);

            string scene = gameObject.scene.name;
            bool home = scene == "MainMenu";
            Text(home ? "TL    /    DEVELOPMENT PREVIEW" : "TL    /    SCENE PREVIEW", "eyebrow");
            switch (scene)
            {
                case "MainMenu": Title("TOUCHLINE", "LEGACY"); break;
                case "Match2D": Title("MATCH", "2D"); break;
                case "InteractiveMoment3D": Title("INTERACTIVE", "MOMENT 3D"); break;
                case "CharacterCreator": Title("CHARACTER", "CREATOR"); break;
            }
            var field = new VisualElement();
            field.AddToClassList("field");
            field.generateVisualContent += DrawField;
            page.Add(field);
            if (home)
            {
                Text("EXPLORE SCENES", "caption");
                Link("Match 2D", "Match2D", true);
                Link("Interactive moment 3D", "InteractiveMoment3D");
                Link("Character creator", "CharacterCreator");
            }
            else
            {
                Text("Placeholder scene", "caption");
                if (scene == "Match2D") Link("View 3D scene", "InteractiveMoment3D", true);
                if (scene == "InteractiveMoment3D") Link("View 2D scene", "Match2D", true);
                Link("Back to main menu", "MainMenu", scene == "CharacterCreator");
            }
        }

        static void FitSafeArea(VisualElement root)
        {
            Rect safe = Screen.safeArea;
            if (root.panel == null || safe.width <= 0) return;
            var start = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(safe.x, Screen.height - safe.yMax));
            var end = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(Screen.width - safe.xMax, safe.y));
            root.style.paddingLeft = start.x;
            root.style.paddingTop = start.y;
            root.style.paddingRight = end.x;
            root.style.paddingBottom = end.y;
        }

        void Text(string text, string category)
        {
            var label = new Label(text);
            label.AddToClassList(category);
            page.Add(label);
        }

        void Title(string first, string second)
        {
            Text(first, "headline");
            Text(second, "accent");
        }

        void Link(string label, string destination, bool primary = false)
        {
            var button = new Button(() =>
            {
                if (loading) return;
                loading = true;
                SceneManager.LoadSceneAsync(destination);
            }) { name = destination, text = label };
            button.AddToClassList(primary ? "primary" : "secondary");
            button.Add(new Label(">") { pickingMode = PickingMode.Ignore });
            page.Add(button);
        }

        // Decorative pitch markings only. No match state or random stream is consumed.
        static void DrawField(MeshGenerationContext context)
        {
            var p = context.painter2D;
            float w = context.visualElement.contentRect.width;
            float h = context.visualElement.contentRect.height;
            Vector2 At(float x, float y) => new Vector2(w*x, h*y);
            void Line(Vector2 a, Vector2 b)
            {
                p.BeginPath(); p.MoveTo(a); p.LineTo(b); p.Stroke();
            }
            void Circle(Vector2 center, float radius, bool solid)
            {
                p.BeginPath(); p.Arc(center, radius, 0, 360);
                if (solid) p.Fill(); else p.Stroke();
            }
            p.lineWidth = 1.5f;
            p.strokeColor = new Color32(75, 150, 124, 255);
            Line(At(.5f, 0), At(.5f, 1));
            Circle(At(.5f,.5f), 42, false);
            foreach (float edge in new[] { 0f, 1f })
            {
                float x = edge == 0 ? .15f : .85f;
                Line(At(edge,.2f), At(x,.2f));
                Line(At(x,.2f), At(x,.8f));
                Line(At(x,.8f), At(edge,.8f));
            }
            p.strokeColor = p.fillColor = new Color32(204, 251, 110, 255);
            p.lineWidth = 2.5f;
            var a = At(.22f,.72f);
            var b = At(.74f,.25f);
            Circle(a, 8, true);
            for (int i = 1; i < 12; i++)
                Line(Vector2.Lerp(a,b,i/12f), Vector2.Lerp(a,b,(i+.55f)/12));
            Line(b,b+new Vector2(-15,-2));
            Line(b,b+new Vector2(-6,14));
            p.fillColor = new Color32(255, 167, 112, 255);
            Circle(At(.35f,.32f), 7, true);
            Circle(At(.68f,.68f), 7, true);
        }
    }
}
