using UnityEngine;

// The simple bot. It has one rule: walk to the nearest puzzle and answer it; when it has the projects for the cheapest job,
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

    // The cheapest job that is left, whatever it pays.
    protected override JobOffer TargetJob()
    {
        GameSession session = GameSession.Instance;
        JobOffer cheapest = null;
        foreach (JobOffer job in session.JobsLeft())
        {
            if (cheapest == null || session.RequiredProjects(job) < session.RequiredProjects(cheapest))
            {
                cheapest = job;
            }
        }

        return cheapest;
    }

    protected override Interactable ChooseGoal()
    {
        JobOffer job = TargetJob();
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
