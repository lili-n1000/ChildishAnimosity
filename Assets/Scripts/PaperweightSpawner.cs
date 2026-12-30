using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

// Code reused from scissor spawner.
public class PaperweightSpawner : MonoBehaviour
{
    [SerializeField] private MinigameManager minigameManager;
    [SerializeField] private GameObject paperweightPrefab;

    [SerializeField] private SpriteRenderer playBoxRenderer;
    [SerializeField] private RectTransform playBoxRect;
    [SerializeField] private float spawnOffset = 1.0f;
    // Distance outside the box edge to spawn

    [SerializeField] private float initialSpawnDelay = 0.35f;
    [SerializeField] private float surviveDuration = 5f;
    [SerializeField] private float spawnInterval = 0.6f;
    [SerializeField] private float fallSpeed = 8f;

    private Coroutine minigameRoutine;

    private void GetBoxBounds(out Vector2 min, out Vector2 max)
    {
        if (playBoxRenderer != null)
        {
            min = playBoxRenderer.bounds.min;
            max = playBoxRenderer.bounds.max;
            return;
        }

        if (playBoxRect != null)
        {
            Vector3[] corners = new Vector3[4];
            playBoxRect.GetWorldCorners(corners);
            min = corners[0];
            max = corners[2];
            return;
        }

        min = new Vector2(-3f, -3f);
        max = new Vector2(3f, 3f);
    }


    // Makes sure the game functions
    private void OnEnable()
    {
        minigameRoutine = StartCoroutine(RunPaperweightMinigame());
    }

    private void OnDisable()
    {
        if (minigameRoutine != null)
        {
            StopCoroutine(minigameRoutine);
        }

        // Clean up any leftover paperweights still on screen when the minigame closes
        foreach (PaperweightProjectile activeWeight in FindObjectsByType<PaperweightProjectile>())
        {
            Destroy(activeWeight.gameObject);
        }
    }

    // Makes sure the scissor minigame is running as it should.
    // Time starts at 0. 
    private IEnumerator RunPaperweightMinigame()
    {
        // Wait for the box to fade in.
        yield return new WaitForSeconds(initialSpawnDelay);

        float elapsed = 0f;
        float spawnTimer = 0f;

        while (elapsed < surviveDuration)
        {
            elapsed += Time.deltaTime;
            spawnTimer += Time.deltaTime;

            if (spawnTimer >= spawnInterval)
            {
                spawnTimer = 0f;
                SpawnSinglePaperweight();
            }

            yield return null;
        }

        // Player survived the full duration!
        if (minigameManager != null)
        {
            minigameManager.CompleteMinigame(true);
        }
    }

    // For spawning in paperweights
    private void SpawnSinglePaperweight()
    {
        if (paperweightPrefab == null)
        {
            return;
        }

        GetBoxBounds(out Vector2 min, out Vector2 max);

        float spawnX = Random.Range(min.x, max.x);
        float spawnY = max.y + spawnOffset;
        float bottomY = min.y - spawnOffset;

        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0f);

        float totalFallDistance = spawnY - bottomY;
        float exactLifetime = totalFallDistance / fallSpeed;


        GameObject obj = Instantiate(paperweightPrefab, spawnPos, Quaternion.identity);
        if (obj.TryGetComponent(out PaperweightProjectile hazard))
        {
            hazard.Initialize(fallSpeed, exactLifetime, minigameManager);
        }
    }
}
