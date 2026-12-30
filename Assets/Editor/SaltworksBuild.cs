using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class SaltworksBuild
{
    [MenuItem("Build/Windows x64 Fullscreen")]
    public static void Windows()
    {
        PlayerSettings.companyName = "Saltworks";
        PlayerSettings.productName = "Saltworks 07";
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultIsNativeResolution = true;
        PlayerSettings.allowFullscreenSwitch = true;
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Build/Windows");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new [] { "Assets/Saltworks.unity" },
            locationPathName = "Build/Windows/Saltworks.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        });
        Debug.Log("Saltworks Windows build " + report.summary.result + " / " + report.summary.totalSize + " bytes");
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Player build failed, see build log.");
    }
}
