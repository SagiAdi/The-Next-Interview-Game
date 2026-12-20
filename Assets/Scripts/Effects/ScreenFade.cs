using UnityEngine;
using UnityEngine.SceneManagement;

// Every scene starts from black and fades in. The fade is on top of the picture only: it never blocks a click,
// and it does not delay the scene, so the game is already running while it fades.
public static class ScreenFade
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Start()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Create();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Create();
    }

    private static void Create()
    {
        var go = new GameObject("Screen Fade");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;

        var imageObject = new GameObject("Black", typeof(RectTransform));
        imageObject.transform.SetParent(go.transform, false);
        var image = imageObject.AddComponent<UnityEngine.UI.Image>();
        image.color = Color.black;
        image.raycastTarget = false;
        var rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        go.AddComponent<ScreenFadeIn>().Image = image;
    }
}

// The part of the fade that runs every frame. It removes itself when the picture is clear.
public class ScreenFadeIn : MonoBehaviour
{
    private const float Seconds = 0.45f;

    public UnityEngine.UI.Image Image;
    private float age;

    private void Update()
    {
        age += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(age / Seconds);
        Image.color = new Color(0f, 0f, 0f, 1f - t * t);
        if (age >= Seconds)
        {
            Destroy(gameObject);
        }
    }
}
