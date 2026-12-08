using UnityEngine;
using System.Collections;

public class MinigameFadeIn : MonoBehaviour
{
    // How long it will take for the minigame window to fade-in
    [SerializeField] private float fadeDuration = 0.25f;

    private SpriteRenderer[] childSprites;
    private Coroutine fadeRoutine;

    public void PlayFadeIn()
    {
        childSprites = GetComponentsInChildren<SpriteRenderer>(true);
        SetAllAlphas(0f);

        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }
        fadeRoutine = StartCoroutine(FadeInRoutine());
    }

    private IEnumerator FadeInRoutine()
    {
        // Wait 1 frame so Unity draws the sprites at alpha 0 first
        yield return null;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            SetAllAlphas(Mathf.Clamp01(elapsed / fadeDuration));
            yield return null;
        }

        SetAllAlphas(1f);
        fadeRoutine = null;
    }

    private void SetAllAlphas(float alpha)
    {
        if (childSprites == null) return;

        foreach (SpriteRenderer sr in childSprites)
        {
            if (sr != null)
            {
                Color c = sr.color;
                c.a = alpha;
                sr.color = c;
            }
        }
    }
}
