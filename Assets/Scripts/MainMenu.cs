using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// This is the class the manage the main menu.
// The main menu allows the player to adjust settings, play the game, or quit.
public class MainMenu : MonoBehaviour
{
    private GameObject settingsMenu;
    private GameObject mainMenu;

    private void Awake()
    {
        // Finds both active AND inactive scene objects by exact name—no Inspector slots needed!
        foreach (GameObject obj in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            // Skip Project prefabs; only grab live objects in the active scene
            if (!obj.scene.IsValid()) continue;

            if (obj.name == "SettingsMenu") settingsMenu = obj;
            else if (obj.name == "MainMenuScreen") mainMenu = obj;
        }
    }

    // For the play button
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // Opens the setting option for volume adjustment
    public void OpenSettings()
    {
        if (settingsMenu != null)
        {
            settingsMenu.SetActive(true);
        }
        if (mainMenu != null)
        {
            mainMenu.SetActive(false);
        }
    }

    // For the exit button
    public void ExitGame()
    {
        Debug.Log("Exiting the Game...");
        Application.Quit();
    }

}
