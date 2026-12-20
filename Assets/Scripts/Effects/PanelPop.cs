using UnityEngine;

// Makes a window grow in and fade in when it is shown, instead of appearing at once.
// It plays again every time the window is shown. It uses the real time, because the game is paused while a window is open. It never blocks a click.
[RequireComponent(typeof(CanvasGroup))]
public class PanelPop : MonoBehaviour
{
    private const float Seconds = 0.22f;

    private CanvasGroup group;
    private float age;
    private bool done;

    public static void Add(GameObject window)
    {
        if (window.GetComponent<PanelPop>() == null)
        {
            window.AddComponent<PanelPop>();
        }
    }

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        age = 0f;
        done = false;
        Apply(0f);
    }

    private void Update()
    {
        if (done)
        {
            return;
        }

        age += Time.unscaledDeltaTime;
        Apply(Mathf.Clamp01(age / Seconds));
        done = age >= Seconds;
    }

    private void Apply(float t)
    {
        // Ease out with a small overshoot.
        float c1 = 1.4f;
        float back = 1f + (c1 + 1f) * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
        group.alpha = Mathf.Clamp01(t * 1.6f);
        transform.localScale = Vector3.one * Mathf.Lerp(0.9f, 1f, back);
    }
}
