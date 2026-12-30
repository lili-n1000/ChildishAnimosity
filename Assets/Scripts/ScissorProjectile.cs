using UnityEngine;

// This is a class that controls the scissor projectile's movement and speed
// as well as how long it lasts on the screen
// it also controls the triggers for a win and lose case.

public class ScissorProjectile : MonoBehaviour
{
    // Life/Speed of the Scissor
    [SerializeField] private float sliceSpeed = 8f;
    [SerializeField] private float lifetime = 4f;

    // Fields for Fading-In Mechanism
    [SerializeField] private float fadeInDuration = 0.25f;
    [SerializeField] private float fadeOutDuration = 0.35f;
    [SerializeField] private float rotationOffset = -90f;

    private Vector2 moveDirection = Vector2.right;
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

    // Spawn the Scissor in the correct direction
    // Controls how fast and how long it exists
    public void Initialize(Vector2 direction, float speed, float customLifetime, MinigameManager manager)
    {
        moveDirection = direction.normalized;
        sliceSpeed = speed;
        lifetime = customLifetime;
        minigameManager = manager;
        elapsedTime = 0f;

        // Rotate the scissor sprite to face the direction it is slicing
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg + rotationOffset;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Destroy(gameObject, lifetime);
    }

    // Ensures that the projectile is moving at a steady rate that it was given
    private void Update()
    {
        elapsedTime += Time.deltaTime;
        transform.position += (Vector3)moveDirection * sliceSpeed * Time.deltaTime;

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

    // Controls when the player is hit by the scissor's trigger collider to lose the turn
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Adin got sliced!");
            if (minigameManager != null)
            {
                minigameManager.CompleteMinigame(false);
            }
            Destroy(gameObject);
        }
    }
}
