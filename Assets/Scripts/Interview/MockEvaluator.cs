using System.Collections.Generic;
using UnityEngine;

// Offline evaluator, works without internet. The score has two halves:
//  - coverage: how many different key words of the question the answer uses,
//  - depth: how many different words of its own the answer has (words that are not in the question).
// Repeating words does not help: every word counts once, and an answer that says the same words again and again
// is cut down (variety). So an answer that only repeats the question scores at most 50.
// The questions are in English, so a Hebrew answer cannot use their key words: it is scored by its depth alone.
// The feedback says which of these parts is weak. It does not understand the answer, only the AI evaluator does.
public class MockEvaluator : IInterviewEvaluator
{
    private const float CoverageWeight = 0.5f;
    private const float DepthWeight = 0.5f;
    private const float OwnWordsForFullDepth = 25f;
    private const float EnoughVariety = 0.6f; // distinct words / all words; below this the score is reduced
    private const float GoodCoverage = 0.5f;
    private const float GoodDepth = 0.8f;
    private const int MinKeywordLength = 4;
    private const int MinHebrewWordLength = 3; // Hebrew is written without most vowels, so its words are shorter

    private static readonly char[] Separators = { ' ', ',', '.', '?', '!', '\n', '\r', '\t' };

    public void Review(MonoBehaviour runner, string question, string answer, System.Action<AnswerReview> onReviewed)
    {
        bool hebrew = HebrewText.IsHebrew(answer);
        HashSet<string> keywords = DistinctWords(question, MinKeywordLength);
        List<string> given = Words(answer, hebrew ? MinHebrewWordLength : MinKeywordLength);
        var givenDistinct = new HashSet<string>(given);

        int hits = 0;
        foreach (string word in keywords)
        {
            if (givenDistinct.Contains(word))
            {
                hits++;
            }
        }

        int ownWords = 0;
        foreach (string word in givenDistinct)
        {
            if (!keywords.Contains(word))
            {
                ownWords++;
            }
        }

        float coverage = keywords.Count == 0 ? 0f : (float)hits / keywords.Count;
        float depth = Mathf.Clamp01(ownWords / OwnWordsForFullDepth);
        float variety = given.Count == 0 ? 0f : Mathf.Clamp01((float)givenDistinct.Count / given.Count / EnoughVariety);
        float quality = hebrew ? depth : CoverageWeight * coverage + DepthWeight * depth;
        bool repeats = given.Count > 0 && variety < 1f;
        string feedback = Feedback(hebrew, hebrew || coverage >= GoodCoverage, depth, repeats);
        onReviewed(new AnswerReview(Mathf.RoundToInt(100f * quality * variety), feedback, false));
    }

    // The advice is about the weakest part of the answer.
    private static string Feedback(bool hebrew, bool answersTheQuestion, float depth, bool repeats)
    {
        if (repeats)
        {
            return hebrew ? "יש כאן הרבה חזרות. כדאי להוסיף פרטים חדשים." : "You repeat yourself. Add new details instead.";
        }

        if (!answersTheQuestion)
        {
            return "Answer the question itself: use its words, and then add your example.";
        }

        if (depth < GoodDepth)
        {
            return hebrew
                ? "כיוון טוב. כדאי להוסיף דוגמה: מה עשיתם ומה יצא מזה."
                : "Good direction. Add an example: what you did, and what came out of it.";
        }

        return hebrew ? "תשובה מלאה ומפורטת. בראיון אמיתי, עד דקה זה מספיק." : "A full answer with details. In a real interview, keep it under a minute.";
    }

    private static HashSet<string> DistinctWords(string text, int minLength)
    {
        return new HashSet<string>(Words(text, minLength));
    }

    private static List<string> Words(string text, int minLength)
    {
        var list = new List<string>();
        foreach (string word in text.ToLowerInvariant().Split(Separators, System.StringSplitOptions.RemoveEmptyEntries))
        {
            if (word.Length >= minLength)
            {
                list.Add(word);
            }
        }

        return list;
    }
}
