using System;
using UnityEditor;
using UnityEditor.Build.Reporting;

#if UNITY_ANDROID
using Tools = UnityEditor.Android.AndroidExternalToolsSettings;
#endif

public static class MobileBuild
{
    public static void Run()
    {
        FoundationChecks.Validate();
        var target = EditorUserBuildSettings.activeBuildTarget;
        if (target != BuildTarget.Android && target != BuildTarget.iOS)
            throw new InvalidOperationException("Specify -buildTarget Android or iOS.");
#if UNITY_ANDROID
        string sdk = Environment.GetEnvironmentVariable("TOUCHLINE_ANDROID_SDK");
        if (!string.IsNullOrEmpty(sdk))
        {
            // Use an existing Android Studio installation for this build only.
            string oldSdk = Tools.sdkRootPath;
            string oldNdk = Tools.ndkRootPath;
            try
            {
                Tools.sdkRootPath = sdk;
                Tools.ndkRootPath = System.IO.Path.Combine(sdk, "ndk", "27.2.12479018");
                Build(target);
            }
            finally
            {
                Tools.ndkRootPath = RestorePath(oldNdk);
                Tools.sdkRootPath = RestorePath(oldSdk);
            }
            return;
        }
#endif
        Build(target);
    }

    // Empty selects Unity-managed tools, including when the module is missing.
    static string RestorePath(string path) =>
        System.IO.Directory.Exists(path) && !path.Contains("/PlaybackEngines/AndroidPlayer/")
            ? path : string.Empty;

    static void Build(BuildTarget target)
    {
        var path = target == BuildTarget.Android ? "Builds/Android/MatchdayLegend.apk" : "Builds/iOS";
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = FoundationChecks.Scenes,
            target = target,
            locationPathName = path,
            options = BuildOptions.Development
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception($"Build failed with {report.summary.totalErrors} errors.");
    }
}
