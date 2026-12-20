using UnityEngine;

// The job board in the city. Using it asks the UI to show the list of jobs.
public class JobBoardZone : Interactable
{
    [SerializeField] private JobBoardChannel jobBoardOpened;

    [SerializeField, Tooltip("The jobs on this board. Create more with Right click > Create > Next Interview > Job Offer.")]
    private JobOffer[] jobs;

    public override string Prompt => "Job board";

    private void Start()
    {
        Glow.Attach(gameObject, new Color(0.4f, 0.75f, 1f), 1.1f);
    }

    // The level decides which jobs are on the board.
    public void SetJobs(JobOffer[] levelJobs)
    {
        jobs = levelJobs;
    }

    public override void Interact()
    {
        jobBoardOpened.Raise(jobs);
    }
}
