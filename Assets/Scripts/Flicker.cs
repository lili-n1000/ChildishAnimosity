using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Flicker : MonoBehaviour
{
    [SerializeField] private float flickerInterval = 0.1f;
    [SerializeField] private bool playOnEnable = true;

    private SpriteRenderer spriteRenderer;
    private Image uiImage;
    private Coroutine flickerRoutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        uiImage = GetComponent<Image>();
    }

    private void OnEnable()
    {
        if (playOnEnable)
        {
            StartFlickerLoop();
        }
    }

    private void OnDisable()
    {
        StopFlicker();
    }

    // Call this to start flickering endlessly
    public void StartFlickerLoop()
    {
        if (flickerRoutine != null)
        {
            StopCoroutine(flickerRoutine);
        }
        flickerRoutine = StartCoroutine(FlickerLoopRoutine());
    }

    // Call this when you want the looping flicker to stop
    public void StopFlicker()
    {
        if (flickerRoutine != null)
        {
            StopCoroutine(flickerRoutine);
            flickerRoutine = null;
        }
        SetVisible(true); // Always restores full visibility when stopped
    }

    private IEnumerator FlickerLoopRoutine()
    {
        bool isVisible = true;

        while (true)
        {
            isVisible = !isVisible;
            SetVisible(isVisible);

            yield return new WaitForSeconds(flickerInterval);
        }
    }

    private void SetVisible(bool visible)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = visible;
        }
        else if (uiImage != null)
        {
            Color c = uiImage.color;
            c.a = visible ? 1f : 0f;
            uiImage.color = c;
        }
    }
}

