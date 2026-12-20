using UnityEngine;

// The look of the player's actions: dust under the feet while walking, and a flash, a shake of the camera
// and a "-N s" text when a distraction hits. The game logic does not need this component.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerEffects : MonoBehaviour
{
    private static readonly Color DustColor = new Color(0.78f, 0.8f, 0.9f, 0.32f);
    private static readonly Color HitColor = new Color(1f, 0.4f, 0.4f);

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private PlayerFocus focus;
    private CameraFollow cameraFollow;
    private float dustTimer;
    private float flash;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        focus = GetComponent<PlayerFocus>();
    }

    private void OnEnable()
    {
        if (focus != null)
        {
            focus.Distracted += OnDistracted;
        }
    }

    private void OnDisable()
    {
        if (focus != null)
        {
            focus.Distracted -= OnDistracted;
        }
    }

    private void OnDistracted(float seconds)
    {
        FloatingText.Spawn(transform.position + Vector3.up * 0.7f, "-" + Mathf.RoundToInt(seconds) + " s", HitColor, 1.2f);
        Puff.Burst(transform.position, HitColor, 8, 3.2f);
        flash = 1f;

        if (cameraFollow == null)
        {
            cameraFollow = FindAnyObjectByType<CameraFollow>();
        }

        if (cameraFollow != null)
        {
            cameraFollow.Shake(Mathf.Clamp(0.08f + seconds * 0.025f, 0.1f, 0.4f), 0.3f);
        }
    }

    private void Update()
    {
        if (body.linearVelocity.sqrMagnitude > 0.6f)
        {
            dustTimer += Time.deltaTime;
            if (dustTimer >= 0.2f)
            {
                dustTimer = 0f;
                Vector2 behind = -body.linearVelocity.normalized * 0.12f;
                Puff.Spawn(transform.position + new Vector3(behind.x, -0.38f + behind.y, 0f), DustColor, 0.14f, 0.34f, 0.45f, behind * 2f);
            }
        }
        else
        {
            dustTimer = 0.15f;
        }

        if (flash > 0f && spriteRenderer != null)
        {
            flash = Mathf.Max(0f, flash - Time.deltaTime * 3f);
            spriteRenderer.color = Color.Lerp(Color.white, HitColor, flash);
        }
    }
}
