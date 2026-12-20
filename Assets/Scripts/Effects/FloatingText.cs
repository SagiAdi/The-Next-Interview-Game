using UnityEngine;

// A short text that rises over something in the world ("+3 projects", "-5 s") and fades away.
// It waits while the game is paused, so a text made by a puzzle answer is seen after the panel closes.
public class FloatingText : MonoBehaviour
{
    private const float Seconds = 1.3f;
    private const float RiseDistance = 1.3f;

    private static Font font;

    private TextMesh main;
    private TextMesh shadow;
    private Color color;
    private Vector3 start;
    private float age;

    private static Font DefaultFont
    {
        get
        {
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            return font;
        }
    }

    public static FloatingText Spawn(Vector3 position, string text, Color color, float size = 1f)
    {
        var go = new GameObject("Floating Text");
        go.transform.position = position;
        var floating = go.AddComponent<FloatingText>();
        floating.start = position;
        floating.color = color;
        floating.shadow = floating.MakeText(go.transform, "Shadow", text, new Color(0.05f, 0.05f, 0.1f, 0.9f), new Vector3(0.04f, -0.04f, 0f), 200, size);
        floating.main = floating.MakeText(go.transform, "Text", text, color, Vector3.zero, 201, size);
        return floating;
    }

    private TextMesh MakeText(Transform parent, string objectName, string text, Color textColor, Vector3 offset, int order, float size)
    {
        var child = new GameObject(objectName);
        child.transform.SetParent(parent, false);
        child.transform.localPosition = offset;
        var mesh = child.AddComponent<TextMesh>();
        mesh.font = DefaultFont;
        mesh.text = text;
        mesh.fontSize = 64;
        mesh.characterSize = 0.055f * size;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.fontStyle = FontStyle.Bold;
        mesh.color = textColor;
        var meshRenderer = child.GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = DefaultFont.material;
        meshRenderer.sortingOrder = order;
        return mesh;
    }

    private void Update()
    {
        GameSession session = GameSession.Instance;
        if (session != null && session.IsPaused)
        {
            return;
        }

        age += Time.deltaTime;
        float t = Mathf.Clamp01(age / Seconds);
        float rise = 1f - (1f - t) * (1f - t); // fast first, slow at the end
        transform.position = start + Vector3.up * (rise * RiseDistance);

        // A small pop at the start, a fade at the end.
        float pop = t < 0.15f ? Mathf.Lerp(0.6f, 1.15f, t / 0.15f) : Mathf.Lerp(1.15f, 1f, Mathf.Clamp01((t - 0.15f) / 0.2f));
        transform.localScale = Vector3.one * pop;
        float alpha = t < 0.6f ? 1f : 1f - (t - 0.6f) / 0.4f;
        main.color = new Color(color.r, color.g, color.b, alpha);
        shadow.color = new Color(0.05f, 0.05f, 0.1f, 0.9f * alpha);

        if (age >= Seconds)
        {
            Destroy(gameObject);
        }
    }
}
