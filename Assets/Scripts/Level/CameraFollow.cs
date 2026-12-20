using UnityEngine;

// The camera of the city. A small map fits on the screen, so the camera stands still in the middle of it.
// A big map does not: then the camera is zoomed in to a fixed size and follows the player, and it never shows
// anything outside the map. What the player cannot see on the screen, he has to walk to.
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    // Half of the height that the camera shows on a big map, in world units (one square is one unit).
    public const float BigMapHalfHeight = 6.5f;

    // A bot looks at the same part of the map as a person on a 16:9 screen.
    public static readonly Vector2 ReferenceHalfView = new Vector2(BigMapHalfHeight * 16f / 9f, BigMapHalfHeight);

    [SerializeField, Tooltip("How long the camera takes to catch up with the player, in seconds.")]
    private float smoothTime = 0.12f;

    private Camera view;
    private Transform target;
    private Vector2 mapMin;
    private Vector2 mapMax;
    private Vector3 velocity;
    private Vector2 shakeOffset;
    private float shakeAmount;
    private float shakeLeft;

    // The part of the map that the camera shows right now.
    public Rect VisibleArea
    {
        get
        {
            float halfHeight = view.orthographicSize;
            float halfWidth = halfHeight * view.aspect;
            Vector3 center = transform.position;
            return new Rect(center.x - halfWidth, center.y - halfHeight, halfWidth * 2f, halfHeight * 2f);
        }
    }

    public void Configure(Transform follow, LevelLayout layout)
    {
        view = GetComponent<Camera>();
        target = follow;
        mapMax = new Vector2(layout.Width / 2f, layout.Height / 2f);
        mapMin = -mapMax;

        float forHeight = layout.Height / 2f + 0.5f;
        float forWidth = layout.Width / 2f / view.aspect + 0.5f;
        view.orthographicSize = Mathf.Min(Mathf.Max(forHeight, forWidth), BigMapHalfHeight);

        transform.position = new Vector3(Goal().x, Goal().y, transform.position.z);
        velocity = Vector3.zero;
    }

    // A short shake of the screen, for example when a distraction hits the player.
    public void Shake(float amount, float seconds)
    {
        shakeAmount = Mathf.Max(shakeAmount, amount);
        shakeLeft = Mathf.Max(shakeLeft, seconds);
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector2 goal = Goal();
        Vector3 smoothed = Vector3.SmoothDamp(transform.position - (Vector3)shakeOffset, new Vector3(goal.x, goal.y, transform.position.z),
                                              ref velocity, smoothTime);

        shakeOffset = Vector2.zero;
        if (shakeLeft > 0f)
        {
            shakeLeft -= Time.unscaledDeltaTime;
            shakeOffset = Random.insideUnitCircle * shakeAmount * Mathf.Clamp01(shakeLeft * 4f);
        }
        else
        {
            shakeAmount = 0f;
        }

        transform.position = smoothed + (Vector3)shakeOffset;
    }

    // Where the camera wants to be: on the player, but not so far that it shows the outside of the map.
    private Vector2 Goal()
    {
        float halfHeight = view.orthographicSize;
        float halfWidth = halfHeight * view.aspect;
        Vector2 focus = target.position;
        return new Vector2(
            ClampAxis(focus.x, mapMin.x + halfWidth, mapMax.x - halfWidth),
            ClampAxis(focus.y, mapMin.y + halfHeight, mapMax.y - halfHeight));
    }

    // When the map is smaller than the screen on this side, the camera stays in the middle.
    private static float ClampAxis(float value, float low, float high)
    {
        return low > high ? (low + high) / 2f : Mathf.Clamp(value, low, high);
    }
}
