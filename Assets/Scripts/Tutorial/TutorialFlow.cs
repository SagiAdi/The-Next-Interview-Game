using System;

// The steps of the tutorial, in order.
public enum TutorialStep
{
    SolvePuzzle,
    MeetContact,
    UseJobBoard,
    Done,
}

// The state machine of the tutorial. It only decides which step is next, from the facts it is given,
// so it can be tested without a scene. The guide that shows the arrows is TutorialGuide.
public class TutorialFlow
{
    public TutorialStep Step { get; private set; } = TutorialStep.SolvePuzzle;

    // Raised every time the step changes, with the new step.
    public event Action<TutorialStep> StepChanged;

    // Gives the flow the current facts. It moves on as long as the current step is finished,
    // so a player who talks to a contact before solving a puzzle does not get stuck.
    public void Refresh(int projects, int connections, bool jobBoardOpened)
    {
        while (IsFinished(Step, projects, connections, jobBoardOpened))
        {
            Step = (TutorialStep)((int)Step + 1);
            StepChanged?.Invoke(Step);
        }
    }

    public static string Hint(TutorialStep step)
    {
        switch (step)
        {
            case TutorialStep.SolvePuzzle:
                return "Step 1 of 3: walk through the door and " + Controls.PressInteract + " at a yellow puzzle. Solving it gives you a project. You get one try per puzzle, so read carefully.";
            case TutorialStep.MeetContact:
                return "Step 2 of 3: find a person and " + Controls.PressInteract + ". If you accept, the talk costs a few seconds but gives you bonus points in every interview.";
            case TutorialStep.UseJobBoard:
                return "Step 3 of 3: go to the blue job board in the interview room and " + Controls.PressInteract + " to apply for a job.";
            default:
                return "";
        }
    }

    private static bool IsFinished(TutorialStep step, int projects, int connections, bool jobBoardOpened)
    {
        switch (step)
        {
            case TutorialStep.SolvePuzzle:
                return projects >= 1;
            case TutorialStep.MeetContact:
                return connections >= 1;
            case TutorialStep.UseJobBoard:
                return jobBoardOpened;
            default:
                return false;
        }
    }
}
