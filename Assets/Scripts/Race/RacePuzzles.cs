using System;
using System.Collections.Generic;

// The questions of the race. Both players build the same list from the shared seed, so only the number of a puzzle
// has to be sent through the network, not its text.
public class RacePuzzles
{
    private readonly PuzzleDeck deck;
    private readonly Random random;
    private readonly int minDifficulty;
    private readonly int maxDifficulty;
    private readonly List<PuzzleQuestion> questions = new List<PuzzleQuestion>();

    public RacePuzzles(int seed, int minDifficulty, int maxDifficulty)
    {
        deck = new PuzzleDeck(seed);
        random = new Random(seed);
        this.minDifficulty = minDifficulty;
        this.maxDifficulty = maxDifficulty;
    }

    // id counts from 1. The questions are always drawn in order, so the same id gives the same question to everybody.
    public PuzzleQuestion Question(int id)
    {
        while (questions.Count < id)
        {
            questions.Add(deck.Draw(random.Next(minDifficulty, maxDifficulty + 1)));
        }

        return questions[id - 1];
    }
}
