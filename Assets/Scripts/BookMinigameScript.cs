using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BookMinigameScript : MonoBehaviour
{
    // Display Variables
    [SerializeField] private MinigameManager manager;
    [SerializeField] private Slider pageProgress;
    [SerializeField] private TMP_Text promptText;
    public TextMeshProUGUI timeDisplay;
    public TextMeshProUGUI pageDisplay;
    private bool timeIsRunning = false;

    // Page Flipping
    [SerializeField] private SpriteRenderer bookRenderer;
    [SerializeField] private Sprite normalBook;
    [SerializeField] private Sprite turnedBook;
    [SerializeField] private float flipSpeed;
    private Coroutine flipRoutine;

    [SerializeField] private int pagesNeeded = 12;
    [SerializeField] private float timeLimit = 3.5f;

    // Other Important Variables
    private int currentPages = 0;
    private float timeRemaining;
    private bool isRunning = false;

    private void OnEnable()
    {
        currentPages = 0;
        pageDisplay.text = currentPages.ToString();
        timeRemaining = timeLimit;
        isRunning = true;

        SetBookSprite(normalBook);

        if (pageProgress != null)
        {
            pageProgress.maxValue = pagesNeeded;
            pageProgress.value = 0;
        }
    }

    private void OnDisable()
    {
        if (flipRoutine != null)
        {
            StopCoroutine(flipRoutine);
            flipRoutine = null;
        }
        SetBookSprite(normalBook);
    }

    private void Update()
    {
        if (!isRunning) return;

        // Count down the timer
        timeRemaining -= Time.deltaTime;

        // Updates Display
        if (timeDisplay != null)
        {
            timeDisplay.text = Mathf.CeilToInt(Mathf.Max(0, timeRemaining)).ToString();
        }

        // Count Spacebar presses
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            currentPages++;
            if (pageProgress != null)
            {
                pageProgress.value = currentPages;
            }

            TriggerPageFlip();

            if (pageDisplay != null)
            {
                pageDisplay.text = Mathf.CeilToInt(Mathf.Max(0, currentPages)).ToString();
            }

            // Player flipped all the pages in time!
            if (currentPages >= pagesNeeded)
            {
                isRunning = false;
                manager.CompleteMinigame(true);
                return;
            }
        }

        // Ran out of time before finishing
        if (timeRemaining <= 0f)
        {
            isRunning = false;
            manager.CompleteMinigame(false);
        }
    }

    private void TriggerPageFlip()
    {
        if (flipRoutine != null)
        {
            StopCoroutine(flipRoutine);
        }
        flipRoutine = StartCoroutine(PageFlipRoutine());
    }

    private IEnumerator PageFlipRoutine()
    {
        SetBookSprite(turnedBook);

        yield return new WaitForSeconds(flipSpeed);

        SetBookSprite(normalBook);
        flipRoutine = null;
    }

    private void SetBookSprite(Sprite newSprite)
    {
        if (bookRenderer != null && newSprite != null)
        {
            bookRenderer.sprite = newSprite;
        }
    }
}
