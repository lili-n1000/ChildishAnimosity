using System;
using UnityEngine;

public class MinigameManager : MonoBehaviour
{
    [SerializeField] private GameObject scissorMG;
    [SerializeField] private GameObject bookMG;
    [SerializeField] private GameObject paperweightMG;

    // Self Note: Action
    // A variable that stores a reference to one/more methods that return void
    // Lets script aannounce when something is happening without needing
    // direct references to every script
    private Action<bool> onMinigameComplete;

    public void StartMinigame(WeaponUsage.ToolChoice rueWinningTool, Action<bool> callback)
    {
        onMinigameComplete = callback;
        HideAllPanels();

        GameObject selectedPanel = rueWinningTool switch
        {
            WeaponUsage.ToolChoice.Scissor => scissorMG,
            WeaponUsage.ToolChoice.Book => bookMG,
            WeaponUsage.ToolChoice.Paperweight => paperweightMG,
            _ => null
        };

        if (selectedPanel != null)
        {
            selectedPanel.SetActive(true);

            // Triggers the fade-in every time the minigame opens
            MinigameFadeIn fader = selectedPanel.GetComponentInChildren<MinigameFadeIn>(true);
            if (fader != null)
            {
                fader.PlayFadeIn();
            }
            else
            {
                Debug.LogWarning($"No SpriteGroupFadeIn found on {selectedPanel.name}!");
            }
        }
        else
        {
            // Fallback so unbuilt minigames don't freeze the turn
            Debug.LogWarning($"No minigame panel assigned for {rueWinningTool}.");
            CompleteMinigame(false);
        }
    }

    public void CompleteMinigame(bool playerSucceeded)
    {
        HideAllPanels();
        onMinigameComplete?.Invoke(playerSucceeded);
        onMinigameComplete = null;
    }

    // Ensures that all game panels are hidden from the get-go.
    private void HideAllPanels()
    {
        if (scissorMG != null)
        {
            scissorMG.SetActive(false);
        }
        if (bookMG != null)
        {
            bookMG.SetActive(false);
        }
        if (paperweightMG != null)
        {
            paperweightMG.SetActive(false);
        }
    }
}
