using UnityEngine;
using TMPro;
using System;

// This is the timer class.
// This class serves the purpose to make the function of the timer
// on the left-hand side decrease in time, and reset if need be. 
public class Timer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public TextMeshProUGUI timeDisplay;
    public float timer = 5f;
    public event Action OnTimerFinished;
    private bool timeIsRunning = false;
    private float timeRemaining;

    public void StartCountdown(float customDuration = -1f)
    {
        timeRemaining = customDuration > 0f ? customDuration : timer;
        timeIsRunning = true;
    }

    public void StopCountdown()
    {
        timeIsRunning = false;

        if (timeDisplay != null)
        {
            timeDisplay.text = "--";
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if (!timeIsRunning)
        {
            return;
        }

        timeRemaining -= Time.deltaTime;

        if (timeDisplay != null)
        {
            timeDisplay.text = Mathf.CeilToInt(Mathf.Max(0, timeRemaining)).ToString();
        }

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timeIsRunning = false;
            OnTimerFinished?.Invoke();
        }
    }

 
}
