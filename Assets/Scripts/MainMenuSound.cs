using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Gameplay;

// Self-Note: The only button that needs a load buffer is the play button
// So that the sound can play effectively
public class MainMenuSound : MonoBehaviour
{
    public AudioSource sfxSource;
    public AudioClip clickClip;
    public string nextSceneName = "Gameplay";

    public void PlaySound(AudioClip sfx)
    {
        if (sfxSource != null && sfx != null)
        {
            sfxSource.PlayOneShot(sfx);
        }
    }
    public void OnPlayPressed()
    {
        StartCoroutine(PlaySoundAndLoad());
    }

    private IEnumerator PlaySoundAndLoad()
    {
        if (sfxSource != null && clickClip != null)
        {
            sfxSource.PlayOneShot(clickClip);
        }

        // Wait a short moment before switching
        yield return new WaitForSeconds(0.50f);
        SceneManager.LoadScene(nextSceneName);
    }
}
