using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

public class SceneFlowTests
{
    static IEnumerator WaitForScene(string name)
    {
        float deadline = Time.realtimeSinceStartup + 15;
        while (SceneManager.GetActiveScene().name != name && Time.realtimeSinceStartup < deadline)
            yield return null;
        Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(name));
        yield return null;
    }

    [UnityTest]
    public IEnumerator BootstrapAndMenuRoundTrip()
    {
        yield return SceneManager.LoadSceneAsync("Bootstrap");
        yield return WaitForScene("MainMenu");
        foreach (var destination in new[] { "Match2D", "InteractiveMoment3D", "MainMenu",
                     "CharacterCreator", "MainMenu", "InteractiveMoment3D", "Match2D", "MainMenu" })
        {
            var document = Object.FindAnyObjectByType<UIDocument>();
            var button = document.rootVisualElement.Q<Button>(destination);
            Assert.That(button, Is.Not.Null, destination);
            using (var submit = NavigationSubmitEvent.GetPooled())
            {
                submit.target = button;
                button.SendEvent(submit);
            }
            yield return WaitForScene(destination);
        }
    }

    [UnityTest]
    [Explicit("Run with the Capture command")]
    public IEnumerator CaptureMenu()
    {
        if (System.Environment.GetEnvironmentVariable("TOUCHLINE_CAPTURE") != "1")
            Assert.Ignore("Use scripts/unity.sh Capture with graphics enabled.");
        yield return SceneManager.LoadSceneAsync("MainMenu");
        var doc = Object.FindAnyObjectByType<UIDocument>();
        var panel = doc.panelSettings;
        var target = new RenderTexture(780, 1688, 24);
        var pixels = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        var previous = RenderTexture.active;
        try
        {
            panel.targetTexture = target;
            for (int i = 0; i < 12; i++) yield return null;
            RenderTexture.active = target;
            pixels.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            pixels.Apply();
            Assert.That(pixels.GetPixels32().Any(c => c.g > 220 && c.b < 160), Is.True,
                "Expected the lime accent in the rendered menu");
            File.WriteAllBytes("Logs/MainMenu.png", pixels.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active = previous;
            panel.targetTexture = null;
            target.Release();
            Object.Destroy(target);
            Object.Destroy(pixels);
        }
    }
}
