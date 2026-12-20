using UnityEngine;

// A soft round puff (dust under the feet, sparks when something is picked up). It grows, drifts and fades.
public class Puff : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color color;
    private Vector3 velocity;
    private float startSize;
    private float endSize;
    private float lifetime;
    private float age;

    public static Puff Spawn(Vector3 position, Color color, float startSize, float endSize, float lifetime, Vector2 velocity)
    {
        var go = new GameObject("Puff");
        go.transform.position = position;
        var spriteRenderer = go.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = PlaceholderArt.Circle;
        spriteRenderer.color = color;
        spriteRenderer.sortingOrder = -1;
        var puff = go.AddComponent<Puff>();
        puff.spriteRenderer = spriteRenderer;
        puff.color = color;
        puff.velocity = velocity;
        puff.startSize = startSize;
        puff.endSize = endSize;
        puff.lifetime = lifetime;
        go.transform.localScale = Vector3.one * startSize;
        return puff;
    }

    // A ring of sparks that fly out from a point.
    public static void Burst(Vector3 position, Color color, int count, float speed)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (i + Random.value * 0.6f) / count * Mathf.PI * 2f;
            var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Spawn(position, color, 0.22f, 0.04f, 0.55f, direction * speed * Random.Range(0.7f, 1.2f)).spriteRenderer.sortingOrder = 150;
        }
    }

    private void Update()
    {
        age += Time.deltaTime;
        float t = Mathf.Clamp01(age / lifetime);
        transform.position += velocity * Time.deltaTime;
        velocity *= 1f - 2.5f * Time.deltaTime;
        transform.localScale = Vector3.one * Mathf.Lerp(startSize, endSize, t);
        spriteRenderer.color = new Color(color.r, color.g, color.b, color.a * (1f - t));
        if (age >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
