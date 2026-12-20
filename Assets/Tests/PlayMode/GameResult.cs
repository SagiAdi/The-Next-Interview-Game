public enum Outcome
{
    // The bot reached the salary goal (the Win scene was loaded).
    Won,

    // The round clock ran out (the Game Over scene was loaded).
    TimeUp,

    // The test stopped the run before the game ended.
    Stopped,
}

// Everything one run of a bot tells us. It is filled only from game events and scene changes.
public class GameResult
{
    public string Level;
    public string BotName;
    public int Seed;
    public Outcome Outcome = Outcome.Stopped;

    // Seconds of the round clock that were used (the clock is paused in panels and in the interview).
    public float RoundSecondsUsed;

    public int PuzzlesRight;
    public int PuzzlesWrong;
    // The project points the bot had at the end (the points of interviews were used up).
    public int ProjectPoints;

    // All the points the bot earned with puzzles, also those that interviews used up.
    public int PointsEarned;

    // How many contacts the player talked to (and said yes to).
    public int Contacts;

    // The total salary of the jobs the player got, and how many jobs that were.
    public int SalaryTotal;
    public int JobsGot;

    public int DistractionHits;
    public float SecondsLostToDistractions;

    public int Interviews;
    public int FinalScore;
    public int RequiredScore;

    // What the bot was doing at the end of the run (for failure messages).
    public string Note;

    // The bot's position and goal every 15 seconds of game time.
    public readonly System.Collections.Generic.List<string> Trace = new System.Collections.Generic.List<string>();

    public bool Won => Outcome == Outcome.Won;

    public int PuzzlesTried => PuzzlesRight + PuzzlesWrong;

    public static string CsvHeader =>
        "level,bot,seed,outcome,roundSecondsUsed,puzzlesRight,puzzlesWrong,pointsEarned,contacts,distractionHits," +
        "secondsLostToDistractions,interviews,jobsGot,salaryTotal,finalScore,requiredScore";

    public string CsvRow =>
        string.Join(",", Level, BotName, Seed, Outcome, RoundSecondsUsed.ToString("F1", System.Globalization.CultureInfo.InvariantCulture),
                    PuzzlesRight, PuzzlesWrong, PointsEarned, Contacts, DistractionHits,
                    SecondsLostToDistractions.ToString("F1", System.Globalization.CultureInfo.InvariantCulture),
                    Interviews, JobsGot, SalaryTotal, FinalScore, RequiredScore);
}
