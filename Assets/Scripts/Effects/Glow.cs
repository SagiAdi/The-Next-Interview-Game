using UnityEngine;

// A soft pulsing light on the floor under something the player can use (a puzzle, a person, the job board),
// so it can be noticed from far away on a big map.
public class Glow : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Transform target;
    private Color color;
    private float radius;
    private float phase;

    public static void Attach(GameObject target, Color color, float radius)
    {
        if (target.GetComponentInChildren<Glow>() != null)
        {
            return;
        }

        var go = new GameObject("Glow");
        go.transform.SetParent(target.transform, false);
        var glow = go.AddComponent<Glow>();
        glow.spriteRenderer = go.AddComponent<SpriteRenderer>();
        glow.spriteRenderer.sprite = PlaceholderArt.Circle;
        glow.spriteRenderer.sortingOrder = -1;
        glow.target = target.transform;
        glow.color = color;
        glow.radius = radius;
        glow.phase = Random.value * 6.28f;
    }

    private void Update()
    {
        float wave = 0.5f + 0.5f * Mathf.Sin(Time.time * 2.4f + phase);
        float scale = radius * 2f * Mathf.Lerp(0.88f, 1.08f, wave);

        // The glow keeps its own size, whatever the size of the object it belongs to.
        Vector3 parentScale = target.lossyScale;
        transform.localScale = new Vector3(scale / Mathf.Max(0.01f, parentScale.x), scale / Mathf.Max(0.01f, parentScale.y), 1f);
        transform.rotation = Quaternion.identity;
        spriteRenderer.color = new Color(color.r, color.g, color.b, Mathf.Lerp(0.14f, 0.3f, wave));
    }
}
