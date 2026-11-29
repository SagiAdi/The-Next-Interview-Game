using UnityEngine;
using UnityEngine.UI;

// Shows the tutorial in the first level: a text hint on top, and a bouncing arrow above the thing
// the player should go to next. In the other levels it does nothing.
public class TutorialGuide : MonoBehaviour
{
    private const float RetargetSeconds = 0.4f;
    private const float ArrowHeight = 1.1f;
    private const float BounceSize = 0.25f;
    private const float BounceSpeed = 5f;

    [SerializeField] private JobBoardChannel jobBoardOpened;

    private readonly TutorialFlow flow = new TutorialFlow();
    private GameSession session;
    private Text hintText;
    private Transform arrow;
    private Transform target;
    private bool boardOpened;
    private float retargetTimer;

    private void Start()
    {
        session = GameSession.Instance;
        if (session.SelectedLevel == null || !session.SelectedLevel.tutorial)
        {
            enabled = false;
            return;
        }

        Canvas canvas = UIBuilder.CreateCanvas("Tutorial", 5);
        hintText = UIBuilder.CreateText(canvas.transform, "", 36, new Vector2(0, 370), new Vector2(1500, 110));
        hintText.color = new Color(1f, 0.85f, 0.3f);

        var arrowObject = new GameObject("Tutorial Arrow");
        var arrowRenderer = arrowObject.AddComponent<SpriteRenderer>();
        arrowRenderer.sprite = PlaceholderArt.ArrowDown;
        arrowRenderer.color = new Color(1f, 0.85f, 0.3f);
        arrowRenderer.sortingOrder = 10;
        arrow = arrowObject.transform;

        session.ProjectsChanged += OnFactsChanged;
        session.ConnectionsChanged += OnFactsChanged;
        jobBoardOpened.Raised += OnBoardOpened;
        flow.StepChanged += OnStepChanged;

        flow.Refresh(session.Projects, session.Connections, boardOpened);
        OnStepChanged(flow.Step);
    }

    private void OnDestroy()
    {
        if (session == null)
        {
            return;
        }

        session.ProjectsChanged -= OnFactsChanged;
        session.ConnectionsChanged -= OnFactsChanged;
        jobBoardOpened.Raised -= OnBoardOpened;
    }

    private void Update()
    {
        retargetTimer -= Time.unscaledDeltaTime;
        if (retargetTimer <= 0f)
        {
            retargetTimer = RetargetSeconds;
            target = FindTarget(flow.Step);
        }

        arrow.gameObject.SetActive(target != null);
        if (target != null)
        {
            float bounce = Mathf.Sin(Time.unscaledTime * BounceSpeed) * BounceSize;
            arrow.position = target.position + Vector3.up * (ArrowHeight + bounce);
        }
    }

    private void OnFactsChanged(int ignored)
    {
        flow.Refresh(session.Projects, session.Connections, boardOpened);
    }

    private void OnBoardOpened(JobOffer[] ignored)
    {
        boardOpened = true;
        flow.Refresh(session.Projects, session.Connections, boardOpened);
    }

    private void OnStepChanged(TutorialStep step)
    {
        hintText.text = TutorialFlow.Hint(step);
        retargetTimer = 0f;
    }

    // The nearest thing of the kind the current step needs, or null if there is none (yet).
    private Transform FindTarget(TutorialStep step)
    {
        Vector3 from = Camera.main.transform.position;
        switch (step)
        {
            case TutorialStep.SolvePuzzle:
                return Nearest(FindObjectsByType<PuzzleStation>(FindObjectsSortMode.None), from);
            case TutorialStep.MeetContact:
                return Nearest(FindObjectsByType<ContactNPC>(FindObjectsSortMode.None), from);
            case TutorialStep.UseJobBoard:
                return Nearest(FindObjectsByType<JobBoardZone>(FindObjectsSortMode.None), from);
            default:
                return null;
        }
    }

    private Transform Nearest(Component[] candidates, Vector3 from)
    {
        Transform best = null;
        float bestDistance = float.MaxValue;
        foreach (Component candidate in candidates)
        {
            float distance = (candidate.transform.position - from).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = candidate.transform;
            }
        }

        return best;
    }
}
