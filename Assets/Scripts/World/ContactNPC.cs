using UnityEngine;

// A person in the city. Talking to him opens the contact panel, where the player decides: the conversation costs
// round time and, if the player says yes, gives bonus points for every interview that comes after it.
public class ContactNPC : Interactable
{
    [SerializeField] private MessageChannel messages;

    private ContactChannel talks;
    private SpriteAnimator animator;
    private Transform playerTransform;

    // Who this person is. Set by the ContactPlacer when the level is built.
    public ContactProfile Profile { get; private set; }

    public override string Prompt => Profile == null ? "Talk" : "Talk to " + Profile.personName;

    public void Setup(ContactProfile profile, ContactChannel channel)
    {
        Profile = profile;
        talks = channel;
        name = "Contact " + profile.personName;
        Glow.Attach(gameObject, new Color(0.35f, 0.9f, 1f), 0.75f);
    }

    private void Awake()
    {
        animator = GetComponent<SpriteAnimator>();
    }

    // A person looks at the player when the player is near.
    private void Update()
    {
        if (animator == null)
        {
            return;
        }

        if (playerTransform == null)
        {
            var mover = FindAnyObjectByType<PlayerMover>();
            playerTransform = mover != null ? mover.transform : null;
            if (playerTransform == null)
            {
                return;
            }
        }

        Vector2 toPlayer = playerTransform.position - transform.position;
        if (toPlayer.sqrMagnitude < 25f)
        {
            animator.Face(toPlayer);
        }
    }

    public override void Interact()
    {
        if (Profile != null && talks != null)
        {
            talks.Raise(this);
        }
    }

    // The player said yes: the conversation is paid for, and the person is gone from the street.
    public void Accept()
    {
        GameSession session = GameSession.Instance;
        if (!session.AddContact(Profile))
        {
            return;
        }

        if (messages != null)
        {
            messages.Raise(Profile.personName + ": " + Profile.line);
        }

        // The person says goodbye with a few sparks and the numbers of the deal.
        Puff.Burst(transform.position + Vector3.up * 0.3f, new Color(0.35f, 0.9f, 1f), 10, 3f);
        FloatingText.Spawn(transform.position + Vector3.up * 0.8f, "+" + session.ContactBonus(Profile) + " pts", new Color(0.55f, 1f, 0.9f), 1.2f);
        if (playerTransform != null)
        {
            FloatingText.Spawn(playerTransform.position + Vector3.up * 0.6f, "-" + Mathf.CeilToInt(session.ContactSeconds(Profile)) + " s", new Color(1f, 0.8f, 0.35f));
        }

        Destroy(gameObject);
    }
}
