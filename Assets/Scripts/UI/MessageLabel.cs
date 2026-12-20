using UnityEngine;
using UnityEngine.UI;

// Shows the short messages that the game raises on the message channel, for a few seconds each.
public class MessageLabel : MonoBehaviour
{
    [SerializeField] private MessageChannel messages;
    [SerializeField] private float visibleSeconds = 4f;

    private Text label;
    private float hideTime;

    private void Awake()
    {
        Canvas canvas = UIBuilder.CreateCanvas("Messages", 0);
        label = UIBuilder.CreateText(canvas.transform, "", 36, new Vector2(0, -400), new Vector2(1500, 60));
        var shadow = label.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
        shadow.effectDistance = new Vector2(2f, -2f);
    }

    private void OnEnable()
    {
        messages.Raised += Show;
    }

    private void OnDisable()
    {
        messages.Raised -= Show;
    }

    private void Start()
    {
        // A message left by the previous scene, for example "Rejected by ...".
        GameSession session = GameSession.Instance;
        if (!string.IsNullOrEmpty(session.PendingMessage))
        {
            Show(session.PendingMessage);
            session.PendingMessage = "";
        }
    }

    private void Update()
    {
        if (label.text.Length == 0)
        {
            return;
        }

        if (Time.time >= hideTime)
        {
            label.text = "";
            return;
        }

        // A message pops in and fades out in its last half second.
        float age = visibleSeconds - (hideTime - Time.time);
        float remaining = hideTime - Time.time;
        label.color = new Color(1f, 1f, 1f, Mathf.Clamp01(remaining / 0.5f));
        label.transform.localScale = Vector3.one * Mathf.Lerp(1.12f, 1f, Mathf.Clamp01(age / 0.2f));
    }

    private void Show(string message)
    {
        label.text = message;
        hideTime = Time.time + visibleSeconds;
    }
}
