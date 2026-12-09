using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Writes the results of the runs to BalanceReports/<name>.csv (next to the Assets folder), one row per run.
public static class BalanceReport
{
    public static string Write(string name, IEnumerable<GameResult> results)
    {
        var lines = new List<string> { GameResult.CsvHeader };
        foreach (GameResult result in results)
        {
            lines.Add(result.CsvRow);
        }

        return WriteLines(name, lines);
    }

    public static string WriteLines(string name, IEnumerable<string> lines)
    {
        string folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "BalanceReports");
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, name + ".csv");
        File.WriteAllLines(path, lines);
        return path;
    }
}
