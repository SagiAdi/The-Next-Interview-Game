using UnityEngine;

// The sophisticated bot. Like a good player it:
//  - knows most of the puzzle answers (Knowledge, 0.8 by default),
//  - keeps away from the distractions (it steers away from every distraction that is close),
//  - meets contacts after it has its projects, right before the interview, because a connection only lasts a while,
//  - gives a full interview answer.
public class CarefulBot : Bot
{
    private const float DangerDistance = 2.5f;
    private const float AvoidStrength = 1.5f;

    public CarefulBot(int seed) : base(seed)
    {
        Knowledge = 0.8f;
        AnswerQuality = 1f;
    }

    public override string Name => "careful";

    // How many contacts the bot tries to meet before the interview.
    public int WantedContacts { get; set; } = 3;

    protected override Interactable ChooseGoal()
    {
        JobOffer job = NextJob();
        if (job == null)
        {
            return null;
        }

        GameSession session = GameSession.Instance;
        if (!HasEnoughProjects(job))
        {
            return Nearest(PlayerPosition, Available<PuzzleStation>());
        }

        if (session.Connections < WantedContacts)
        {
            ContactNPC contact = Nearest(PlayerPosition, Available<ContactNPC>());
            if (contact != null)
            {
                return contact;
            }
        }

        JobBoardZone[] boards = FindAll<JobBoardZone>();
        return boards.Length > 0 ? boards[0] : null;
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
