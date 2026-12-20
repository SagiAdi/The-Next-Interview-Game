using UnityEngine;

// Keeps count of the puzzles of a level that has a limited supply. Every puzzle can be answered once, so the supply
// decides how many projects can be earned at all.
// It tells the GameSession how many puzzles are left (the HUD shows it), and it ends the round when no puzzle is left
// and the projects the player has cannot pay for jobs that reach the salary goal, because waiting for the clock would
// only waste the player's time.
public class PuzzleSupply : MonoBehaviour
{
    private Spawner spawner;
    private GameSession session;
    private bool ended;

    // supply = how many puzzles the level has in total. 0 = no limit.
    public void Watch(Spawner puzzleSpawner, int supply)
    {
        spawner = puzzleSpawner;
        session = GameSession.Instance;
        spawner.MaxTotal = supply;
        spawner.TotalSpawned = session.PuzzlesUsed; // the puzzles that stood in the room when the player left come back
        enabled = supply > 0;
        if (supply <= 0)
        {
            session.SetPuzzlesLeft(-1);
        }
    }

    private void Update()
    {
        int left = spawner.MaxTotal - spawner.TotalSpawned + spawner.Alive;
        session.SetPuzzlesLeft(left);

        if (left > 0 || ended || session.CanReachGoalWithProjects())
        {
            return;
        }

        ended = true;
        session.ResultTitle = "No puzzles left";
        session.ResultText = "Every puzzle is gone, and the projects you have cannot pay for jobs that reach the salary goal. Next time answer more of them right.";
        Scenes.Load(Scenes.GameOver);
    }
}
