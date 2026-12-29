using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

public class CityViewTests
{
    [UnityTest, Explicit("Use scripts/unity.sh CityCapture with graphics")]
    public IEnumerator CaptureCity()
    {
#if UNITY_EDITOR
        // Attach the final render surface before UI Toolkit creates its glyph atlas.
        var panel = UnityEditor.AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/_Project/Settings/MobilePanel.asset");
        var before = panel.targetTexture;
        var active = RenderTexture.active;
        var target = new RenderTexture(780,1688,24);
        var pixels = new Texture2D(780,1688,TextureFormat.RGB24,false);
        const string key="Touchline.AfterHours.Preview.v1";
        string prior=PlayerPrefs.GetString(key);
        PlayerPrefs.DeleteKey(key);
        int step=0;
        try
        {
            target.Create();
            panel.targetTexture = target;
            yield return SceneManager.LoadSceneAsync("MainMenu");
            var doc = Object.FindAnyObjectByType<UIDocument>();
            var root = doc.rootVisualElement;
            for (int i=0;i<10;i++) yield return null;
            using(var open=NavigationSubmitEvent.GetPooled())
            {
                var gallery=root.Q<Button>("SceneGallery");
                open.target=gallery; gallery.SendEvent(open);
            }
            foreach (string name in new[]{"CityStories","FollowEvent","Directory","NextNight","FollowEvent","ExitCity","Settings"})
            {
                Assert.IsNull(root.Q<Button>("Meet-mei"));
                Assert.IsNull(root.Q<Button>("Football"));
                var button = root.Q<Button>(name);
                Assert.NotNull(button,name);
                using (var submit = NavigationSubmitEvent.GetPooled())
                {
                    submit.target = button;
                    button.SendEvent(submit);
                }
                yield return new WaitForSecondsRealtime(.4f);
                RenderTexture.active = target;
                pixels.ReadPixels(new Rect(0,0,780,1688),0,0);
                pixels.Apply();
                File.WriteAllBytes("Logs/City-"+(++step)+"-"+name+".png",pixels.EncodeToPNG());
                RenderTexture.active = active;
                if (name == "CityStories" || name == "NextNight")
                {
                    Rect title = root.Q<Label>(className:"city-title").worldBound;
                    float scale = target.width / root.worldBound.width;
                    int lit = 0;
                    for (int x=(int)(title.xMin*scale); x<title.xMax*scale; x++)
                    for (int y=(int)(title.yMin*scale); y<title.yMax*scale; y++)
                    {
                        Color c = pixels.GetPixel(x,target.height-1-y);
                        if (c.r > .85f && c.g > .85f && c.b > .8f) lit++;
                    }
                    Assert.Greater(lit,2200,"After Hours title failed to render");
                }
            }
            Assert.NotNull(root.Q<Button>("Effects"));
            Assert.NotNull(root.Q<Button>("Music"));
            foreach (var clip in new[]{"Tap","Open","Call","Glasswater"})
                Assert.Greater(Resources.Load<AudioClip>("Audio/"+clip).length,0);
        }
        finally
        {
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            PlayerPrefs.Save();
            panel.targetTexture = before;
            RenderTexture.active = active;
            target.Release();
            Object.Destroy(target);
            Object.Destroy(pixels);
        }
#else
        yield break;
#endif
    }
}
