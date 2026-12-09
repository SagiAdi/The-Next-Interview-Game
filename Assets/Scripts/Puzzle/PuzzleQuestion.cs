// One multiple-choice programming question, ready to show: the options are already shuffled.
public struct PuzzleQuestion
{
    // "Python" or "Java".
    public string language;

    // 1 = easy, 3 = hard.
    public int difficulty;

    // The question itself, for example "What does this print?".
    public string prompt;

    // A short piece of code, or an empty string when the question has none.
    public string code;

    public string[] options;
    public int correctIndex;

    public string CorrectAnswer => options[correctIndex];
}
