using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BookMinigameScript : MonoBehaviour
{
    [SerializeField] private MinigameManager manager;
    [SerializeField] private Slider pageProgress;
    [SerializeField] private TMP_Text promptText;
    public TextMeshProUGUI timeDisplay;
    public TextMeshProUGUI pageDisplay;
    private bool timeIsRunning = false;

    [SerializeField] private int pagesNeeded = 12;
    [SerializeField] private float timeLimit = 3.5f;

    private int currentPages = 0;
    private float timeRemaining;
    private bool isRunning = false;

    private void OnEnable()
    {
        currentPages = 0;
        pageDisplay.text = currentPages.ToString();
        timeRemaining = timeLimit;
        isRunning = true;

        if (pageProgress != null)
        {
            pageProgress.maxValue = pagesNeeded;
            pageProgress.value = 0;
        }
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
            if (pageProgress != null) pageProgress.value = currentPages;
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
}
