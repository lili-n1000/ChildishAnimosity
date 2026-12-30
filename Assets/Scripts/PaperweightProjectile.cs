using UnityEngine;

// Self-Note: Mostly copied from ScissorProjectile for easy reference back to what I did for Scissors
public class PaperweightProjectile : MonoBehaviour
{
    // Life/Speed of the Scissor
    [SerializeField] private float fallSpeed = 8f;
    [SerializeField] private float lifetime = 4f;

    // Fields for Fading-In Mechanism
    [SerializeField] private float fadeInDuration = 0.25f;
    [SerializeField] private float fadeOutDuration = 0.35f;
    private MinigameManager minigameManager;
    private SpriteRenderer spriteRenderer;
    private float elapsedTime = 0f;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            SetAlpha(0f);
        }
    }

    // Spawn the paperweight
    // Controls how fast and how long it exists
    public void Initialize(float speed, float customLifetime, MinigameManager manager)
    {
        fallSpeed = speed;
        lifetime = customLifetime;
        minigameManager = manager;
        elapsedTime = 0f;

        transform.rotation = Quaternion.identity;

        Destroy(gameObject, lifetime);
    }

    // Ensures that the projectile is moving at a steady rate that it was given
    private void Update()
    {
        elapsedTime += Time.deltaTime;
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        UpdateFade();
    }

    // Controls how the sprite slowly fades out when it meets its endpoint
    private void UpdateFade()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        float alpha = 1f;

        if (elapsedTime < fadeInDuration)
        {
            alpha = Mathf.Clamp01(elapsedTime / fadeInDuration);
        }
        else if (elapsedTime > lifetime - fadeOutDuration)
        {
            float timeRemaining = lifetime - elapsedTime;
            alpha = Mathf.Clamp01(timeRemaining / fadeOutDuration);
        }

        SetAlpha(alpha);
    }

    // Controls the opacity of the object
    private void SetAlpha(float alpha)
    {
        Color c = spriteRenderer.color;
        c.a = alpha;
        spriteRenderer.color = c;
    }

    // Controls when the player is hit by the paperweight's trigger collider to lose the turn
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Adin got bonked!");
            if (minigameManager != null)
            {
                minigameManager.CompleteMinigame(false);
            }
            Destroy(gameObject);
        }
    }
}
