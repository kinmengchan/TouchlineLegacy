using System.Collections;
using System.IO;
using NUnit.Framework;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

public class PitchTests
{
    [UnityTest, Explicit("Use scripts/unity.sh PitchCapture with graphics")]
    public IEnumerator CapturePitch()
    {
        yield return SceneManager.LoadSceneAsync("Match2D");
        var doc = Object.FindAnyObjectByType<UIDocument>();
        var panel = doc.panelSettings;
        var root = doc.rootVisualElement;
        var field = root.Q("Pitch");
        var fixture = JsonUtility.FromJson<GlasswaterFixture>(File.ReadAllText("data/glasswater.v1.json"));
        Assert.IsTrue(Camera.main.orthographic);
        var original = panel.targetTexture;
        var previous = RenderTexture.active;
        int fps = Application.targetFrameRate;
        bool mirrored = false;
        foreach (var size in new[] { new Vector2Int(780,1688), new Vector2Int(320,568) })
        {
            var target = new RenderTexture(size.x,size.y,24);
            var pixels = new Texture2D(size.x,size.y,TextureFormat.RGB24,false);
            try
            {
                panel.targetTexture = target;
                for (int i=0;i<8;i++) yield return null;
                if (size.x == 780)
                {
                    RenderTexture.active = target;
                    pixels.ReadPixels(new Rect(0,0,size.x,size.y),0,0);
                    pixels.Apply();
                    File.WriteAllBytes("Logs/Brief.png",pixels.EncodeToPNG());
                    RenderTexture.active = previous;
                    Submit("Ready");
                }
                foreach (int rate in new[] {30,60})
                {
                    Application.targetFrameRate = rate;
                    foreach (var variant in fixture.variants)
                    {
                        Submit(variant.name);
                        for (int side=0;side<2;side++)
                        {
                            if (mirrored != (side==1)) { Submit("Flank"); mirrored = !mirrored; }
                            for (int i=0;i<4;i++) yield return null;
                            var state = fixture.Load(variant.name,mirrored).State;
                            RenderTexture.active = target;
                            pixels.ReadPixels(new Rect(0,0,size.x,size.y),0,0);
                            pixels.Apply();
                            RenderTexture.active = previous;
                            string id = $"Pitch-{variant.name}-{side}-{rate}-{size.x}";
                            File.WriteAllBytes("Logs/"+id+".png",pixels.EncodeToPNG());
                            float scale = Mathf.Min(field.layout.width/76, field.layout.height/68);
                            float halfway = Mathf.Max(56*scale,field.layout.height/2);
                            float ratio = size.x/root.worldBound.width;
                            void WhiteLine(float x, float y)
                            {
                                var origin = field.worldBound;
                                int px = Mathf.FloorToInt((origin.center.x+x*scale)*ratio);
                                int py = size.y-1-Mathf.FloorToInt((origin.yMin+halfway-y*scale)*ratio);
                                Assert.That(px,Is.InRange(1,size.x-2));
                                Assert.That(py,Is.InRange(1,size.y-2));
                                bool marked = false;
                                for (int dx=-1; dx<=1; dx++)
                                    for (int dy=-1; dy<=1; dy++)
                                    {
                                        Color sample = pixels.GetPixel(px+dx,py+dy);
                                        marked |= sample.r>.55f && sample.g>.55f && sample.b>.55f;
                                    }
                                Assert.IsTrue(marked, $"{id} missing pitch line at ({x},{y})");
                            }
                            WhiteLine(-34,18);
                            WhiteLine(34,18);
                            WhiteLine(0,9.15f);
                            WhiteLine(0,-9.15f);
                            WhiteLine(12,0);
                            WhiteLine(14,52);
                            if (field.layout.height-halfway >= 55*scale)
                            {
                                WhiteLine(14,-52);
                                WhiteLine(0,-54.5f);
                            }
                            void Position(string name, int x, int y, float labelOffset = 0)
                            {
                                var marker = field.Q(name);
                                var pos = marker.layout.center;
                                Assert.That(pos.x, Is.EqualTo(field.layout.width/2+x*.001f*scale).Within(1),id+name);
                                Assert.That(pos.y, Is.EqualTo(halfway-y*.001f*scale+labelOffset).Within(1),id+name);
                                Assert.IsTrue(field.worldBound.Contains(marker.worldBound.center),id+name);
                            }
                            foreach (var actor in new[] {state.Winger,state.Carrier,state.Defender,state.Keeper})
                            {
                                Position("Shirt"+actor.id,actor.x,actor.y,actor.id == state.BallOwner ? 17 : 0);
                                Assert.AreEqual(actor.id.ToString(),field.Q<Label>("Shirt"+actor.id).text);
                            }
                            Position("Ball",state.Ball.X,state.Ball.Y);
                            Assert.IsFalse(field.Q("Ball").worldBound.Overlaps(field.Q("Shirt8").worldBound));
                            Assert.IsFalse(field.Q("Shirt7").worldBound.Overlaps(field.Q("Shirt4").worldBound));
                            Assert.LessOrEqual(field.Q("Shirt4").layout.width,field.layout.width*.06f);
                            var owner = field.Q("Shirt8").worldBound.center - Vector2.up*17;
                            var ownerRing = pixels.GetPixel(Mathf.RoundToInt((owner.x-(Mathf.Clamp(2*scale,10,11)-1.75f))*size.x/root.worldBound.width),
                                size.y-1-Mathf.RoundToInt(owner.y*size.x/root.worldBound.width));
                            Assert.Greater(ownerRing.b,.5f,id+" carrier at headless location");
                            Assert.AreEqual("87:12",root.Q<Label>(className:"clock").text);
                            Assert.AreEqual("1  -  1",root.Q<Label>(className:"score").text);
                            Assert.Less(field.Q("Shirt1").layout.y,field.Q("Shirt7").layout.y);
                            var c = field.Q("Shirt7").worldBound.center;
                            var ring = pixels.GetPixel(Mathf.RoundToInt((c.x+Mathf.Clamp(2*scale,10,11)+2.75f)*ratio),
                                size.y-1-Mathf.RoundToInt(c.y*ratio));
                            Assert.Greater(ring.g,.45f,id+" winger highlight");
                        }
                    }
                }
            }
            finally
            {
                Application.targetFrameRate = fps;
                panel.targetTexture = original;
                RenderTexture.active = previous;
                target.Release();
                Object.Destroy(target);
                Object.Destroy(pixels);
            }
        }

        void Submit(string name)
        {
            using var evt = NavigationSubmitEvent.GetPooled();
            var button = root.Q<Button>(name);
            evt.target = button;
            button.SendEvent(evt);
        }
    }
}
