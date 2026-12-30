using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

// This class controls how the scissor spawns in.
public class ScissorSpawner : MonoBehaviour
{
    [SerializeField] private MinigameManager minigameManager;
    [SerializeField] private GameObject scissorPrefab;

    [SerializeField] private SpriteRenderer playBoxRenderer;
    [SerializeField] private float spawnOffset = 1.5f;
    // Distance outside the box edge to spawn

    private Vector2 GetBoxMin() => playBoxRenderer != null ? (Vector2)playBoxRenderer.bounds.min : new Vector2(-3f, -3f);
    private Vector2 GetBoxMax() => playBoxRenderer != null ? (Vector2)playBoxRenderer.bounds.max : new Vector2(3f, 3f);

    [SerializeField] private float surviveDuration = 5f;
    [SerializeField] private float spawnInterval = 0.7f;
    [SerializeField] private float scissorSpeed = 7f;

    private Coroutine minigameRoutine;

    // Makes sure the game functions
    private void OnEnable()
    {
        minigameRoutine = StartCoroutine(RunScissorMinigame());
    }

    private void OnDisable()
    {
        if (minigameRoutine != null)
        {
            StopCoroutine(minigameRoutine);
        }

        // Clean up any leftover scissors still on screen when the minigame closes
        // Previously, there was a stray left beforehand, so let's not do that again.
        foreach (ScissorProjectile activeScissor in FindObjectsByType<ScissorProjectile>())
        {
            Destroy(activeScissor.gameObject);
        }
    }

    // Makes sure the scissor minigame is running as it should.
    // Time starts at 0. 
    private IEnumerator RunScissorMinigame()
    {
        // Wait for the box to fade in.
        yield return new WaitForSeconds(1.5f);

        float elapsed = 0f;
        float spawnTimer = 0f;

        while (elapsed < surviveDuration)
        {
            elapsed += Time.deltaTime;
            spawnTimer += Time.deltaTime;

            if (spawnTimer >= spawnInterval)
            {
                spawnTimer = 0f;
                SpawnSingleSlice();
            }

            yield return null;
        }

        // Player survived the full duration!
        if (minigameManager != null)
        {
            minigameManager.CompleteMinigame(true);
        }
    }

    // For spawning in slices
    private void SpawnSingleSlice()
    {
        if (scissorPrefab == null) return;

        Vector2 min = GetBoxMin();
        Vector2 max = GetBoxMax();
        Vector2 boxCenter = (min + max) * 0.5f;

        // The radius from the center of the box to the farthest corner, plus your spawn margin
        float spawnRadius = Vector2.Distance(boxCenter, max) + spawnOffset;

        // This picks any random angle around the outside of the box (0 to 360 degrees)
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 outwardDir = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle));

        // This spawns outside the box and slice straight across toward the opposite side
        Vector2 spawnPos = boxCenter + outwardDir * spawnRadius;
        Vector2 sliceDirection = -outwardDir;

        // The total distance to cross the entire box and exit the other side
        float totalTravelDistance = spawnRadius * 2f;
        float exactLifetime = totalTravelDistance / scissorSpeed;

        GameObject obj = Instantiate(scissorPrefab, spawnPos, Quaternion.identity);
        if (obj.TryGetComponent(out ScissorProjectile hazard))
        {
            hazard.Initialize(sliceDirection, scissorSpeed, exactLifetime, minigameManager);
        }
    }
}

