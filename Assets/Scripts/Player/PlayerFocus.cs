using System;
using UnityEngine;

// The player's focus. A distraction that hits the player costs round time.
public class PlayerFocus : MonoBehaviour, IDistractable
{
    [SerializeField] private MessageChannel messages;

    [SerializeField, Tooltip("After a hit, the player cannot be distracted again for this long.")]
    private float recoverSeconds = 1.5f;

    private float readyTime;

    // Raised after every hit that cost time. The number is the seconds that were lost.
    public event Action<float> Distracted;

    public void LoseFocus(float seconds)
    {
        GameSession session = GameSession.Instance;
        if (session.IsPaused || session.IsFrozen || Time.time < readyTime)
        {
            return;
        }

        if (session.IsRace)
        {
            seconds = Mathf.Min(seconds, session.Race.MaxDistractionSeconds);
        }

        readyTime = Time.time + recoverSeconds;
        session.SpendTime(seconds);
        session.Stats.RecordDistraction(seconds);
        Distracted?.Invoke(seconds);

        if (messages != null)
        {
            messages.Raise("Distracted! You lost " + Mathf.RoundToInt(seconds) + " seconds.");
        }
    }
}
