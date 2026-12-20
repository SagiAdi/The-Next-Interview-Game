using System.Collections.Generic;
using UnityEngine;

// The sophisticated bot. Like a good player it:
//  - knows most of the puzzle answers (Knowledge, 0.8 by default),
//  - keeps away from the distractions (it steers away from every distraction that is close),
//  - plans: it works for the cheapest group of jobs that reaches the salary goal, and only for jobs it can pass,
//  - looks for people in the city when its interview score is too low for the job it works for, and says yes only to
//    conversations that are worth their seconds,
//  - gives a full interview answer.
public class CarefulBot : Bot
{
    private const float DangerDistance = 2.5f;
    private const float AvoidStrength = 1.5f;

    // A conversation is a good deal when it gives at least this many interview points for every second it costs.
    private const float GoodDeal = 0.45f;

    // It does not start a conversation that leaves less than this many seconds of the round.
    private const float TimeToKeep = 30f;

    public CarefulBot(int seed) : base(seed)
    {
        Knowledge = 0.8f;
        AnswerQuality = 1f;
    }

    public override string Name => "careful";

    // How many points the bot expects to get from the interview itself (without the bonus of the people it met).
    // A careful player does not trust himself with a perfect score.
    public int SelfRatedScore { get; set; } = 90;

    // The most bonus points that the bot is willing to look for. A job that asks for more than this is out of reach for it.
    public int MaxBonusToChase { get; set; } = 12;

    // Set to false for a bot that never looks for people (for a test that compares the two kinds of players).
    public bool MeetsPeople { get; set; } = true;

    protected override JobOffer TargetJob()
    {
        GameSession session = GameSession.Instance;
        List<JobOffer> left = session.JobsLeft();

        // The jobs the bot can pass: its own score and the bonus it can still collect are enough.
        var passable = new List<JobOffer>();
        foreach (JobOffer job in left)
        {
            if (session.RequiredScore(job) <= SelfRatedScore + (MeetsPeople ? MaxBonusToChase : 0))
            {
                passable.Add(job);
            }
        }

        List<JobOffer> group = SalaryPlan.CheapestGroup(passable, session.RequiredProjects, session.SalaryStillNeeded)
                               ?? SalaryPlan.CheapestGroup(left, session.RequiredProjects, session.SalaryStillNeeded);
        if (group == null)
        {
            return null;
        }

        // The cheapest job of the group first: the bot can pay for it earliest.
        JobOffer next = group[0];
        foreach (JobOffer job in group)
        {
            if (session.RequiredProjects(job) < session.RequiredProjects(next))
            {
                next = job;
            }
        }

        return next;
    }

    protected override Interactable ChooseGoal()
    {
        JobOffer job = TargetJob();
        if (job == null)
        {
            return null;
        }

        if (!HasEnoughProjects(job))
        {
            return Nearest(PlayerPosition, Available<PuzzleStation>());
        }

        if (NeedsMoreBonus(job))
        {
            ContactNPC contact = Nearest(PlayerPosition, VisibleContacts());
            if (contact != null)
            {
                return contact;
            }

            WantsToSearch = true;
            return null;
        }

        JobBoardZone[] boards = FindAll<JobBoardZone>();
        return boards.Length > 0 ? boards[0] : null;
    }

    private bool NeedsMoreBonus(JobOffer job)
    {
        GameSession session = GameSession.Instance;
        return MeetsPeople
               && SelfRatedScore + session.ConnectionBonus < session.RequiredScore(job)
               && session.TimeLeft > TimeToKeep
               && HasUnseenSpots(); // when nobody is left to find, the bot tries the interview with what it has
    }

    protected override bool WantsContact(ContactProfile profile)
    {
        GameSession session = GameSession.Instance;
        float seconds = session.ContactSeconds(profile);
        if (!MeetsPeople || session.TimeLeft < seconds + TimeToKeep)
        {
            return false;
        }

        // Only a good deal is worth the seconds.
        float perSecond = session.ContactBonus(profile) / Mathf.Max(1f, seconds);
        return perSecond >= GoodDeal;
    }

    protected override Vector2 Steer(Vector2 wanted)
    {
        // Dodge sideways, but never push against the way we want to go (that could freeze the bot in one place).
        Vector2 result = wanted;
        foreach (Distraction distraction in FindAll<Distraction>())
        {
            Vector2 away = PlayerPosition - (Vector2)distraction.transform.position;
            float distance = away.magnitude;
            if (distance < DangerDistance && distance > 0.01f)
            {
                Vector2 push = away / distance * ((DangerDistance - distance) / DangerDistance) * AvoidStrength;
                float against = Vector2.Dot(push, wanted);
                if (against < 0f)
                {
                    push -= against * wanted;
                }

                result += push;
            }
        }

        return result;
    }
}
