using Fusion;
using UnityEngine;

// Where a player is right now. The rival sees it.
public enum RacePlace
{
    City,
    Panel,
    Interview,
}

// One player of the race. Every player has the authority over his own object: he writes his position and his numbers,
// and the NetworkTransform moves the copy of the object on the screen of the rival.
[RequireComponent(typeof(NetworkTransform), typeof(SpriteRenderer), typeof(SpriteAnimator))]
public class RacePlayer : NetworkBehaviour
{
    private const float LabelHeight = 0.85f;
    private const int LabelFontSize = 48;
    private const float LabelCharacterSize = 0.06f;
    private const float MinDeltaTime = 0.0001f; // never divide by zero

    [Networked] public NetworkString<_32> Nickname { get; private set; }

    [Networked] public int Projects { get; private set; }

    [Networked] public RacePlace Place { get; private set; }

    public PlayerRef Owner => Object.StateAuthority;

    private RaceMatch match;
    private PlayerMover body;
    private SpriteRenderer spriteRenderer;
    private SpriteAnimator animator;
    private TextMesh label;
    private Vector3 lastPosition;

    // Instead of Start: the object is connected to the network now.
    public override void Spawned()
    {
        Runner.MakeDontDestroyOnLoad(gameObject);
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<SpriteAnimator>();
        match = Runner.GetComponentInParent<RaceMatch>();
        if (HasStateAuthority)
        {
            Nickname = match.LocalName;
        }
        else
        {
            CreateLabel();
        }

        lastPosition = transform.position;
        match.Register(this);
    }

    // Instead of FixedUpdate: copy the local character (moved by the normal single player code) into the network object.
    public override void FixedUpdateNetwork()
    {
        if (!HasStateAuthority)
        {
            return;
        }

        if (body == null)
        {
            body = FindAnyObjectByType<PlayerMover>();
        }

        GameSession session = GameSession.Instance;
        Projects = session.Projects;
        if (body == null)
        {
            Place = RacePlace.Interview;
            return;
        }

        Place = session.IsPaused ? RacePlace.Panel : RacePlace.City;
        transform.position = body.transform.position;
    }

    // Instead of Update: show the rival. The own character is already in the scene, so the own copy stays hidden.
    public override void Render()
    {
        bool visible = !HasStateAuthority && match.InCity && Place != RacePlace.Interview;
        spriteRenderer.enabled = visible;
        if (label == null)
        {
            return;
        }

        label.gameObject.SetActive(visible);
        label.text = Nickname.ToString();

        Vector3 velocity = (transform.position - lastPosition) / Mathf.Max(Time.deltaTime, MinDeltaTime);
        lastPosition = transform.position;
        animator.Drive(velocity);
    }

    private void CreateLabel()
    {
        var go = new GameObject("Name");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = Vector3.up * LabelHeight;
        label = go.AddComponent<TextMesh>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = LabelFontSize;
        label.characterSize = LabelCharacterSize;
        label.anchor = TextAnchor.LowerCenter;
        label.color = spriteRenderer.color;
        var meshRenderer = go.GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = label.font.material;
        meshRenderer.sortingOrder = spriteRenderer.sortingOrder + 1;
    }
}
