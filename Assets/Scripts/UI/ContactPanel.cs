using UnityEngine;
using UnityEngine.UI;

// The conversation with a contact. It shows who the person is, what the conversation costs and what it gives,
// and the player decides: accept (pay the seconds, get the bonus for every later interview) or walk away.
// It opens when a contact is raised on the contact channel. The level builder creates it and gives it the channel.
public class ContactPanel : MonoBehaviour
{
    private static readonly Color AcceptColor = new Color(0.15f, 0.62f, 0.32f);
    private static readonly Color DeclineColor = new Color(0.45f, 0.47f, 0.55f);

    private GameObject root;
    private Text nameText;
    private Text titleText;
    private Text lineText;
    private Text costText;
    private Text gainText;
    private Text statusText;
    private Button acceptButton;
    private ContactChannel channel;
    private ContactNPC current;

    // True while the panel is on the screen.
    public bool IsOpen => root != null && root.activeSelf;

    // The person the player is talking to, or null when the panel is closed.
    public ContactNPC Current => IsOpen ? current : null;

    private void Awake()
    {
        Canvas canvas = UIBuilder.CreateCanvas("Contact Panel", 10);
        Transform panel = UIBuilder.CreatePanel(
            canvas.transform, new Color(0f, 0f, 0f, 0.98f), new Vector2(1150, 720), Vector2.zero, "Contact");
        root = canvas.gameObject;
        PanelPop.Add(panel.gameObject);

        nameText = UIBuilder.CreateText(panel, "", 60, new Vector2(0, 285), new Vector2(1050, 90));
        titleText = UIBuilder.CreateText(panel, "", 38, new Vector2(0, 210), new Vector2(1050, 60));
        titleText.color = new Color(1f, 0.85f, 0.3f);
        lineText = UIBuilder.CreateText(panel, "", 34, new Vector2(0, 100), new Vector2(1000, 140));
        lineText.fontStyle = FontStyle.Italic;
        costText = UIBuilder.CreateText(panel, "", 42, new Vector2(0, -35), new Vector2(1000, 70));
        costText.color = new Color(1f, 0.55f, 0.5f);
        gainText = UIBuilder.CreateText(panel, "", 42, new Vector2(0, -105), new Vector2(1050, 70));
        gainText.color = new Color(0.55f, 1f, 0.65f);
        statusText = UIBuilder.CreateText(panel, "", 30, new Vector2(0, -175), new Vector2(1050, 50));
        statusText.color = new Color(0.8f, 0.82f, 0.9f);

        acceptButton = UIBuilder.CreateButton(panel, "Accept", new Vector2(-250, -275), new Vector2(420, 110), Accept);
        acceptButton.GetComponent<Image>().color = AcceptColor;
        Button decline = UIBuilder.CreateButton(panel, "Not now", new Vector2(250, -275), new Vector2(420, 110), Decline);
        decline.GetComponent<Image>().color = DeclineColor;
        root.SetActive(false);
    }

    private void OnDestroy()
    {
        if (channel != null)
        {
            channel.Raised -= Open;
        }
    }

    // Starts to listen to the contacts of the city.
    public void Listen(ContactChannel contactChannel)
    {
        channel = contactChannel;
        channel.Raised += Open;
    }

    private void Open(ContactNPC person)
    {
        if (person == null || person.Profile == null)
        {
            return;
        }

        current = person;
        GameSession session = GameSession.Instance;
        ContactProfile profile = person.Profile;
        float seconds = session.ContactSeconds(profile);
        int bonus = session.ContactBonus(profile);
        bool enoughTime = session.TimeLeft > seconds;

        nameText.text = profile.personName;
        titleText.text = profile.Title;
        lineText.text = "\"" + profile.line + "\"";
        costText.text = "Costs " + Mathf.CeilToInt(seconds) + " seconds of your round";
        gainText.text = "+" + bonus + " points in every interview from now on";
        statusText.text = enoughTime
            ? "You know " + session.Connections + " people (+" + session.ConnectionBonus + " points so far)"
            : "You do not have enough time left for this conversation.";
        acceptButton.interactable = enoughTime;

        session.SetPaused(true);
        root.SetActive(true);
    }

    // The click handler of the Accept button.
    public void Accept()
    {
        if (!IsOpen || current == null)
        {
            return;
        }

        ContactNPC person = current;
        Close();
        person.Accept();
    }

    // The click handler of the Not now button. The person stays where he is.
    public void Decline()
    {
        if (IsOpen)
        {
            Close();
        }
    }

    private void Close()
    {
        current = null;
        GameSession.Instance.SetPaused(false);
        root.SetActive(false);
    }
}
