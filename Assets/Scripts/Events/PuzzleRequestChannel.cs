using System;
using UnityEngine;

// A request to show a puzzle. "Answered" is called once, when the player picks an answer:
// true for the right answer, false for a wrong one. There is no second try.
public class PuzzleRequest
{
    public PuzzleRequest(PuzzleQuestion question, Action<bool> answered)
    {
        Question = question;
        Answered = answered;
    }

    public PuzzleQuestion Question { get; }

    public int Difficulty => Question.difficulty;

    public Action<bool> Answered { get; }
}

// Raised by a PuzzleStation in the world. The puzzle panel (UI) listens.
[CreateAssetMenu(menuName = "Next Interview/Events/Puzzle Request Channel")]
public class PuzzleRequestChannel : EventChannel<PuzzleRequest>
{
}
