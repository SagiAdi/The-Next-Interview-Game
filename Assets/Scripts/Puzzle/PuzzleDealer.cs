using UnityEngine;

// Holds the deck of puzzle questions of the city, so all the puzzle stations draw from the same deck.
// A station that finds no dealer in the scene makes one, so every scene still works on its own.
public class PuzzleDealer : MonoBehaviour
{
    [SerializeField, Tooltip("0 = a different order of questions every time. Any other number = the same order every time.")]
    private int seed;

    private PuzzleDeck deck;

    // Draws the next question of this difficulty.
    public PuzzleQuestion Draw(int difficulty)
    {
        if (deck == null)
        {
            deck = new PuzzleDeck(seed != 0 ? seed : Random.Range(1, int.MaxValue));
        }

        return deck.Draw(difficulty);
    }

    // The station's way to get the dealer.
    public static PuzzleDealer Find()
    {
        var dealer = FindAnyObjectByType<PuzzleDealer>();
        return dealer != null ? dealer : new GameObject("Puzzle Dealer").AddComponent<PuzzleDealer>();
    }
}
