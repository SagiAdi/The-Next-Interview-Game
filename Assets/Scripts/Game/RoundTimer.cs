using UnityEngine;

// Advances the round clock while the city scene is running.
public class RoundTimer : MonoBehaviour
{
    private void Update()
    {
        // In a race the clock is shared: see RaceCity.
        GameSession session = GameSession.Instance;
        if (!session.IsRace)
        {
            session.SpendTime(Time.deltaTime);
        }
    }
}
