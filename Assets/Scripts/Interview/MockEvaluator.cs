using System.Collections.Generic;
using UnityEngine;

// Offline evaluator, works without internet. The score has two halves:
//  - coverage: how many different key words of the question the answer uses,
//  - depth: how many different words of its own the answer has (words that are not in the question).
// Repeating words does not help: every word counts once, and an answer that says the same words again and again
// is cut down (variety). So an answer that only repeats the question scores at most 50.
public class MockEvaluator : IInterviewEvaluator
{
    private const float CoverageWeight = 0.5f;
    private const float DepthWeight = 0.5f;
    private const float OwnWordsForFullDepth = 25f;
    private const float EnoughVariety = 0.6f; // distinct words / all words; below this the score is reduced
    private const int MinKeywordLength = 4;

    public void Score(MonoBehaviour runner, string question, string answer, System.Action<int> onScored)
    {
        HashSet<string> keywords = DistinctWords(question);
        List<string> given = Words(answer);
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
        onScored(Mathf.RoundToInt(100f * (CoverageWeight * coverage + DepthWeight * depth) * variety));
    }

    private static HashSet<string> DistinctWords(string text)
    {
        return new HashSet<string>(Words(text));
    }

    private static List<string> Words(string text)
    {
        var list = new List<string>();
        char[] separators = { ' ', ',', '.', '?', '!', '\n', '\r', '\t' };
        foreach (string word in text.ToLowerInvariant().Split(separators, System.StringSplitOptions.RemoveEmptyEntries))
        {
            if (word.Length >= MinKeywordLength)
            {
                list.Add(word);
            }
        }

        return list;
    }
}
