using System.IO;
using System.Linq;
using Touchline.Presentation;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;

public sealed class WingerSmokeBuild : IProcessSceneWithReport
{
    public int callbackOrder => 0;

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        // Only modify the development player's in-memory scene copy. Never save the scene.
        if (report == null || (report.summary.options & BuildOptions.Development) == 0 ||
            scene.path != "Assets/_Project/Scenes/Bootstrap.unity") return;

        var bootstrap = scene.GetRootGameObjects().Single(o => o.GetComponent<Bootstrap>() != null);
        bootstrap.AddComponent<WingerSmoke>().fixture = File.ReadAllText("data/winger.json");
    }
}
