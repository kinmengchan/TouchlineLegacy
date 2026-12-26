using System.IO;
using System.Linq;
using Touchline.Presentation;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;

// Embed the live fixture only in the build's scene copy, never edit the source scene.
public sealed class GlasswaterBuild : IProcessSceneWithReport
{
    public int callbackOrder => 0;

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report == null || scene.path != "Assets/_Project/Scenes/Match2D.unity") return;
        var screen = scene.GetRootGameObjects().Select(o => o.GetComponent<FoundationScreen>())
            .Single(component => component != null);
        screen.steering = File.ReadAllText("data/steering.v1.json");
        screen.glasswater = File.ReadAllText("data/glasswater.v1.json");
    }
}
