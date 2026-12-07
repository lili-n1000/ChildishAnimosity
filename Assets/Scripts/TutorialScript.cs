using UnityEngine;

public class TutorialScript : MonoBehaviour
{
    [SerializeField] private Gameplay gameplay;

    // This button allows the player to go to the round when they are ready.
    public void proceed()
    {
        gameplay.CompleteTutorialAndStart();
    }
}
