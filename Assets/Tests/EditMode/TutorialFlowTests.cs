using NUnit.Framework;

public class TutorialFlowTests
{
    [Test]
    public void Starts_with_the_puzzle()
    {
        Assert.AreEqual(TutorialStep.SolvePuzzle, new TutorialFlow().Step);
    }

    [Test]
    public void Goes_through_the_steps_in_order()
    {
        var flow = new TutorialFlow();

        flow.Refresh(0, 0, false);
        Assert.AreEqual(TutorialStep.SolvePuzzle, flow.Step);

        flow.Refresh(1, 0, false);
        Assert.AreEqual(TutorialStep.MeetContact, flow.Step);

        flow.Refresh(1, 1, false);
        Assert.AreEqual(TutorialStep.UseJobBoard, flow.Step);

        flow.Refresh(1, 1, true);
        Assert.AreEqual(TutorialStep.Done, flow.Step);
    }

    [Test]
    public void A_contact_before_the_puzzle_does_not_skip_the_puzzle()
    {
        var flow = new TutorialFlow();

        flow.Refresh(0, 1, false);

        Assert.AreEqual(TutorialStep.SolvePuzzle, flow.Step);
    }

    [Test]
    public void Finished_steps_are_skipped_when_the_puzzle_comes_last()
    {
        var flow = new TutorialFlow();

        flow.Refresh(0, 1, false);
        flow.Refresh(1, 1, false);

        Assert.AreEqual(TutorialStep.UseJobBoard, flow.Step);
    }

    [Test]
    public void Raises_an_event_for_every_new_step()
    {
        var flow = new TutorialFlow();
        int changes = 0;
        flow.StepChanged += _ => changes++;

        flow.Refresh(1, 1, true);

        Assert.AreEqual(3, changes);
        Assert.AreEqual(TutorialStep.Done, flow.Step);
    }

    [Test]
    public void Does_not_move_past_done()
    {
        var flow = new TutorialFlow();
        flow.Refresh(1, 1, true);

        flow.Refresh(5, 5, true);

        Assert.AreEqual(TutorialStep.Done, flow.Step);
    }

    [Test]
    public void Every_active_step_has_a_hint()
    {
        Assert.IsNotEmpty(TutorialFlow.Hint(TutorialStep.SolvePuzzle));
        Assert.IsNotEmpty(TutorialFlow.Hint(TutorialStep.MeetContact));
        Assert.IsNotEmpty(TutorialFlow.Hint(TutorialStep.UseJobBoard));
        Assert.IsEmpty(TutorialFlow.Hint(TutorialStep.Done));
    }
}
