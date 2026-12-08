using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// This can be reused for any hurt animation/sprite changes.

public class HurtFlashIcon : MonoBehaviour
{
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite hurtSprite;
    [SerializeField] private float flashDuration = 0.20f;
    [SerializeField] private float shakeIntensity = 0.05f;

    private Image uiImage;
    private SpriteRenderer spriteRenderer;
    private Coroutine flashRoutine;
    private Vector3 oriPos;

    private void Awake()
    {
        oriPos = transform.localPosition;
        uiImage = GetComponent<Image>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Automatically grab the starting sprite if normalSprite wasn't dragged in
        if (normalSprite == null)
        {
            if (uiImage != null) normalSprite = uiImage.sprite;
            else if (spriteRenderer != null) normalSprite = spriteRenderer.sprite;
        }
    }

    public void PermaHurt()
    {
        SetSprite(hurtSprite);
    }

    public void SetNormal()
    {
        SetSprite(normalSprite);
    }

    // Call this public method whenever the condition happens
    public void TriggerHurtIcon()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        SetSprite(hurtSprite);

        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;

            // Randomly offset around the starting position each frame
            float offsetX = Random.Range(-shakeIntensity, shakeIntensity);
            float offsetY = Random.Range(-shakeIntensity, shakeIntensity);
            transform.localPosition = oriPos + new Vector3(offsetX, offsetY, 0f);

            yield return null;
        }

        // Snap cleanly back to the exact starting position and normal sprite
        transform.localPosition = oriPos;
        SetSprite(normalSprite);
        flashRoutine = null;
    }

    private void SetSprite(Sprite newSprite)
    {
        if (newSprite == null) return;

        if (uiImage != null)
        {
            uiImage.sprite = newSprite;
        }
        else if (spriteRenderer != null)
        {
            spriteRenderer.sprite = newSprite;
        }
    }
}
