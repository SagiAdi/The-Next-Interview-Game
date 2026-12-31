using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Menu: Tools > Next Interview > Build Exhibition (Windows, AI interviewer)
// Builds the game for the computer of the exhibition into the folder Builds/Exhibition (next to Assets).
// In this version an AI model reviews the interview answers. The key is in a text file next to the game (see AiSettings).
// Do not upload this folder anywhere after a key was pasted into the file.
public static class ExhibitionBuild
{
    private const string OutputFolder = "Builds/Exhibition";
    private const string GameFile = OutputFolder + "/TheNextInterview.exe";
    private const string KeyFile = OutputFolder + "/" + AiSettings.FileName;
    private const string GuideFile = OutputFolder + "/README.txt";

    [MenuItem("Tools/Next Interview/Build Exhibition (Windows, AI interviewer)")]
    public static void Build()
    {
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        Directory.CreateDirectory(OutputFolder);

        var options = new BuildPlayerOptions();
        options.scenes = WebBuild.EnabledScenes();
        options.locationPathName = GameFile;
        options.targetGroup = BuildTargetGroup.Standalone;
        options.target = BuildTarget.StandaloneWindows64;
        options.options = BuildOptions.None;

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            WriteTextFiles();
        }

        Debug.Log("Exhibition build: " + report.summary.result + ". Folder: " + OutputFolder);
    }

    private static void WriteTextFiles()
    {
        // A key that is already there stays, so a new build does not ask for it again.
        if (!File.Exists(KeyFile))
        {
            File.WriteAllText(KeyFile, "# Paste the Gemini key in the next line, save, and start the game.\r\n", Encoding.UTF8);
        }

        File.WriteAllText(GuideFile, Guide.Replace("\n", "\r\n"), Encoding.UTF8);
    }

    private const string Guide =
        "הראיון הבא - גרסת התערוכה\n\n" +
        "פעם אחת, לפני התערוכה:\n" +
        "1. נכנסים לכתובת aistudio.google.com/apikey עם חשבון גוגל ויוצרים מפתח.\n" +
        "2. פותחים את הקובץ ai-key.txt, מדביקים את המפתח בשורה חדשה ושומרים.\n\n" +
        "בתערוכה:\n" +
        "1. מחברים את המחשב לאינטרנט.\n" +
        "2. לוחצים פעמיים על TheNextInterview.exe.\n" +
        "3. בתחתית התפריט צריך להיות כתוב בירוק: AI interviewer: ready\n" +
        "4. אם כתוב משהו אחר, שם גם כתובה הסיבה. אפשר לשחק גם ככה, עם הציון הרגיל.\n" +
        "יציאה מהמשחק: Alt+F4.\n\n" +
        "חשוב: מי שיש לו את המפתח יכול להשתמש בו. לא מעלים את התיקייה הזאת ל-itch או ל-GitHub ולא שולחים אותה.\n" +
        "אחרי התערוכה אפשר למחוק את המפתח באותה כתובת.\n";
}
