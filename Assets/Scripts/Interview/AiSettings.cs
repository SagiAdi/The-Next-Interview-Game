using System.IO;
using System.Text;
using UnityEngine;

// The settings of the AI interviewer. They are in a text file next to the game (in the Editor: next to Assets),
// and never inside the game or in git, so the key stays only on the computer of the exhibition.
//   first line:             the key of the Gemini API
//   model=... (optional):   another model
//   a line that starts with # is a remark
// The web and the phone versions never look for the file, so they always use the offline evaluator.
public class AiSettings
{
    public const string FileName = "ai-key.txt";
    public const string DefaultModel = "gemini-3.5-flash-lite";

    private const string ModelPrefix = "model=";
    private const int MinKeyLength = 20;

    // The automatic tests set this, so they never use the internet, also on a computer that has a key file.
    public static bool IgnoreFile { get; set; }

    public AiSettings(string key, string model)
    {
        Key = key;
        Model = model;
    }

    public string Key { get; }

    public string Model { get; }

    // False when the file is there but nobody has pasted a key into it yet.
    public bool HasKey => Key.Length >= MinKeyLength;

    // Null when there is no file: this copy of the game has no AI interviewer.
    public static AiSettings Load()
    {
#if UNITY_STANDALONE || UNITY_EDITOR
        try
        {
            string path = Path.Combine(Application.dataPath, "..", FileName);
            return !IgnoreFile && File.Exists(path) ? Parse(File.ReadAllText(path)) : null;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Could not read " + FileName + ": " + e.Message);
        }
#endif
        return null;
    }

    public static AiSettings Parse(string text)
    {
        string key = "";
        string model = DefaultModel;
        foreach (string raw in text.Split('\n'))
        {
            string line = raw.Trim().TrimStart('\uFEFF').Trim();
            if (line.Length == 0 || line[0] == '#')
            {
                continue;
            }

            if (line.StartsWith(ModelPrefix, System.StringComparison.OrdinalIgnoreCase))
            {
                string name = Clean(line.Substring(ModelPrefix.Length));
                model = name.Length > 0 ? name : DefaultModel;
            }
            else if (key.Length == 0)
            {
                key = Clean(line);
            }
        }

        return new AiSettings(key, model);
    }

    // Copying from a web page can add quotes, spaces and invisible marks. A key and a model name never have them.
    private static string Clean(string text)
    {
        var clean = new StringBuilder();
        foreach (char c in text)
        {
            bool letterOrDigit = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9');
            if (letterOrDigit || c == '-' || c == '_' || c == '.')
            {
                clean.Append(c);
            }
        }

        return clean.ToString();
    }
}
