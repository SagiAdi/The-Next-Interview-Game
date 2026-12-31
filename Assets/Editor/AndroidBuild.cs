using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Menu: Tools > Next Interview > Build Android APK
// Builds one apk file for phones into the folder Builds/Android (next to Assets). Upload that file to itch.io.
// Needs the module "Android Build Support" of this Unity version (Unity Hub > Installs > Add modules).
public static class AndroidBuild
{
    private const string OutputFile = "Builds/Android/TheNextInterview.apk";
    private const string IconPath = "Assets/Art/Icon/AppIcon.png";
    private const string AdaptiveIconPath = "Assets/Art/Icon/AppIconAdaptive.png";

    [MenuItem("Tools/Next Interview/Build Android APK")]
    public static void Build()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
        {
            Debug.LogError("Android Build Support is not installed. Unity Hub > Installs > Add modules > Android Build Support.");
            return;
        }

        SetIcons();
        EditorUserBuildSettings.buildAppBundle = false; // an apk that can be installed directly, not a file for the Play store
        Directory.CreateDirectory(Path.GetDirectoryName(OutputFile));

        var options = new BuildPlayerOptions();
        options.scenes = WebBuild.EnabledScenes();
        options.locationPathName = OutputFile;
        options.targetGroup = BuildTargetGroup.Android;
        options.target = BuildTarget.Android;
        options.options = BuildOptions.None;

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("Android build: " + report.summary.result + ". File: " + OutputFile);
    }

    // A new Android phone cuts the icon to its own shape (circle, square...) and shows only the middle of the picture.
    // Such an icon has two layers, and its picture has a wide edge around the player. An older phone shows the plain icon.
    private static void SetIcons()
    {
        var plain = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
        var adaptive = AssetDatabase.LoadAssetAtPath<Texture2D>(AdaptiveIconPath);

        foreach (PlatformIconKind kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
        {
            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            foreach (PlatformIcon icon in icons)
            {
                bool layered = icon.minLayerCount > 1;
                for (int layer = 0; layer < icon.minLayerCount; layer++)
                {
                    icon.SetTexture(layered ? adaptive : plain, layer);
                }
            }

            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
        }
    }
}
