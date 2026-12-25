using System;
using System.IO;
using System.Linq;
using UnityEditor;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;
using UnityEngine;

public static class FoundationChecks
{
    public static string[] Scenes => EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();

    static void Require(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    public static void Compile()
    {
        Require(!EditorUtility.scriptCompilationFailed, "Script compilation failed");
        var loaded = UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies();
        foreach (string name in new[] { "Domain", "Simulation", "Gameplay", "Presentation", "Infrastructure", "Editor" })
        {
            var assembly = loaded.Single(a => a.GetName().Name == "Touchline." + name);
            if (name == "Domain" || name == "Simulation" || name == "Gameplay")
                Require(!assembly.GetReferencedAssemblies().Any(r => r.Name.StartsWith("UnityEngine") ||
                    r.Name.StartsWith("UnityEditor")), "Unity reference in " + name);
        }
        Debug.Log("Touchline compilation passed");
    }

    [MenuItem("Touchline/Validate project")]
    public static void Validate()
    {
        Compile();
        Require(File.ReadLines("ProjectSettings/ProjectVersion.txt").First() == "m_EditorVersion: " + Application.unityVersion,
            "Use the pinned Unity Editor");
        var required = new[] { "render-pipelines.universal", "inputsystem", "modules.uielements",
            "cinemachine", "timeline", "test-framework" };
        var installed = PackageInfo.GetAllRegisteredPackages().Select(p => p.name).ToArray();
        foreach (var package in required)
            Require(installed.Contains("com.unity." + package), "Unresolved package " + package);
        Require(PlayerSettings.defaultInterfaceOrientation == UIOrientation.Portrait, "Expected portrait orientation");
#if !ENABLE_INPUT_SYSTEM
        throw new InvalidOperationException("Enable the Unity Input System");
#endif
        var expected = new[] { "Bootstrap", "MainMenu", "Match2D", "InteractiveMoment3D", "CharacterCreator" }
            .Select(n => "Assets/_Project/Scenes/" + n + ".unity");
        Require(Scenes.SequenceEqual(expected), "Check enabled scene list and order");
        foreach (var scene in Scenes)
            Require(AssetDatabase.LoadAssetAtPath<SceneAsset>(scene) != null, "Missing scene " + scene);
        foreach (var scene in Scenes.Skip(1))
        {
            var dependencies = AssetDatabase.GetDependencies(scene);
            foreach (var asset in new[] { "Settings/MobilePanel.asset", "Settings/Runtime.tss",
                         "Presentation/UI/Foundation.uss", "Presentation/UI/FoundationScreen.cs" })
                Require(dependencies.Contains("Assets/_Project/" + asset), $"{scene} missing {asset}");
        }
        Debug.Log("Touchline validation passed");
    }
}
