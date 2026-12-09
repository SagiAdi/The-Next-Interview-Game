using System;
using System.Collections.Generic;

// Deals questions from the bank. A question is not dealt again before all the other questions of the same
// difficulty were dealt, so a player does not meet the same question twice in a row.
// It is a plain class (no Unity objects) and takes a seed, so it can be tested and repeated exactly.
public class PuzzleDeck
{
    private readonly Random random;
    private readonly Queue<PuzzleTemplate>[] bags = new Queue<PuzzleTemplate>[PuzzleBank.MaxDifficulty + 1];

    public PuzzleDeck(int seed)
    {
        random = new Random(seed);
    }

    // difficulty is clamped to the range of the bank.
    public PuzzleQuestion Draw(int difficulty)
    {
        difficulty = Math.Max(PuzzleBank.MinDifficulty, Math.Min(PuzzleBank.MaxDifficulty, difficulty));
        if (bags[difficulty] == null || bags[difficulty].Count == 0)
        {
            bags[difficulty] = Refill(difficulty);
        }

        return Build(bags[difficulty].Dequeue());
    }

    private Queue<PuzzleTemplate> Refill(int difficulty)
    {
        List<PuzzleTemplate> templates = PuzzleBank.Of(difficulty);
        Shuffle(templates);
        return new Queue<PuzzleTemplate>(templates);
    }

    private PuzzleQuestion Build(PuzzleTemplate template)
    {
        var options = new List<string>(template.Wrong) { template.Correct };
        Shuffle(options);

        return new PuzzleQuestion
        {
            language = template.Language,
            difficulty = template.Difficulty,
            prompt = template.Prompt,
            code = template.Code,
            options = options.ToArray(),
            correctIndex = options.IndexOf(template.Correct),
        };
    }

    private void Shuffle<T>(IList<T> items)
    {
        for (int i = items.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }
}
