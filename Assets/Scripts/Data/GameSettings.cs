using UnityEngine;

// The numbers that tune one round. The asset lives in Assets/Resources/GameSettings.asset.
[CreateAssetMenu(menuName = "Next Interview/Game Settings")]
public class GameSettings : ScriptableObject
{
    [Tooltip("Length of one round, in seconds. A level can have its own length.")]
    public float roundSeconds = 300f;
}
