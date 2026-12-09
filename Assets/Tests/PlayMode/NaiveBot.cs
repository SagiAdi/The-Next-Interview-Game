using UnityEngine;

// The simple bot. It has one rule: walk to the nearest puzzle and answer it; when it has enough projects,
// go to the job board. It never meets contacts, it does not look out for distractions,
// it does not know the answers (it guesses) and it gives a short interview answer.
public class NaiveBot : Bot
{
    public NaiveBot(int seed) : base(seed)
    {
        Knowledge = 0f;
        AnswerQuality = 0.34f;
    }

    public override string Name => "naive";

    protected override Interactable ChooseGoal()
    {
        JobOffer job = NextJob();
        if (job == null)
        {
            return null;
        }

        if (HasEnoughProjects(job))
        {
            JobBoardZone[] boards = FindAll<JobBoardZone>();
            return boards.Length > 0 ? boards[0] : null;
        }

        return Nearest(PlayerPosition, Available<PuzzleStation>());
    }
}
