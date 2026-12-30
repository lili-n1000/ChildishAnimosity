using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;
using System.Runtime.CompilerServices;

// This class is for the main gameplay loop. It will call from other classes to make the game function as intended.
public class Gameplay : MonoBehaviour
{
    // -----------------------------------
    // VARIABLES
    // -----------------------------------

    // This will keep track of rounds as well as max rounds.
    public int rounds = 1;
    public int maxRounds = 9;

    // Health of Rue or Player
    public float playerHealth = 3f;
    public float maxPlayerHealth = 3f;
    public float rueHealth = 3f;
    public float maxRueHealth = 3f;
    public float initialTime;
    public float baseTime = 5f;

    // Object Stuff
    public GameObject scissor, book, paperweight;
    public GameObject dealObject;
    public GameObject rueObject;

    // References with SerializeField
    // Self-Note: The Serialized Fields makes it easier to make a direct reference to so that you can 
    // slide scripts/objects there without worrying for it to initialize wrong.
    [SerializeField] private InputActionReference chooseObject;
    [SerializeField] private GameObject gameOver;
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject victory;
    [SerializeField] private Canvas mainGameUI;
    [SerializeField] private WeaponUsage weapon;
    [SerializeField] private RueScript rueEnemy;
    [SerializeField] private MinigameManager minigame;

    // Timer Management Things!
    [SerializeField] private Timer countdownTimer;
    [SerializeField] private float turnBreakDuration = 0.5f;
    private bool canPlay = false;

    // Displays
    [SerializeField] private TMP_Text rueHealthDisplay;
    [SerializeField] private TMP_Text adinHealthDisplay;
    [SerializeField] private TMP_Text timeDisplay;
    [SerializeField] private TMP_Text roundDisplay;
    [SerializeField] private GameObject deadAdin;
    [SerializeField] private HurtFlashIcon adinHurt;
    [SerializeField] private HurtFlashIcon rueHurt;
    [SerializeField] private GameObject tieFlash;
    [SerializeField] private GameObject timesUpFlash;

    // Rue Signals
    // For Scissor, it is a whole new sprite for her main one. Doesn't operate like the other two.
    [SerializeField] private SpriteRenderer rueSpriteRenderer;
    [SerializeField] private Sprite defaultRue;
    [SerializeField] private Sprite scissorRue;
    [SerializeField] private Sprite rueAttacks;
    private float rueWindUp = 0.5f;
    private float rueShuffle = 0.75f;
    // Other Signals
    [SerializeField] private GameObject rueBookSign;
    [SerializeField] private GameObject ruePaperweightSign;

    // Final Victory Condition/Screens
    [SerializeField] private GameObject finalVictoryScreen;

    // Private Boolean Conditions
    private bool isGameOver = false;
    private bool isVictory = false;
    private bool underFiftyPlayer= false;
    private bool underFiftyRue = false;

    // -----------------------------------
    // SOUND MANAGEMENT
    // -----------------------------------

    [System.Serializable]
    public struct SoundEffect
    {
        public AudioClip clip;
        [Range(0f, 1f)] public float volume;
    }

    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private SoundEffect pickItem;
    [SerializeField] private SoundEffect hitRueSound;
    [SerializeField] private SoundEffect finalHitOnRueSound;
    [SerializeField] private SoundEffect tieSound;
    [SerializeField] private SoundEffect hitAdinSound;
    [SerializeField] private SoundEffect adinHasPerished;
    [SerializeField] private SoundEffect timesUp;
    [SerializeField] private SoundEffect attackBlockSuccess;
    [SerializeField] private SoundEffect rueCry;
    [SerializeField] private SoundEffect finalVictoryChime;

    private void PlaySound(SoundEffect sfx)
    {
        if (sfxSource != null && sfx.clip != null)
        {
            sfxSource.PlayOneShot(sfx.clip, sfx.volume);
        }
    }

    // -----------------------------------
    // GAME MANAGEMENT STUFF TO DO DOWN HERE
    // -----------------------------------

    // The very start.
    void Start()
    {
        Time.timeScale = 1f;
        weapon = GameObject.FindGameObjectWithTag("Player").GetComponent<WeaponUsage>();
        rueEnemy = GameObject.FindGameObjectWithTag("Rue").GetComponent<RueScript>();
        mainGameUI.gameObject.SetActive(true);
        finalVictoryScreen.SetActive(false);
        deadAdin.SetActive(false);
        adinHurt.SetNormal();
        Debug.Log("Choose your object.");
        isGameOver = false;
        canPlay = false;
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!canPlay) return;
    }

    // OnEnable and OnDisable is important that if you press a button, the action will
    // not occur twice when you press on it again.
    private void OnEnable()
    {
        chooseObject.action.started += ObjectChosen;
        countdownTimer.OnTimerFinished += HandleTimeUp;

    }

    private void OnDisable()
    {
        chooseObject.action.started -= ObjectChosen;
        countdownTimer.OnTimerFinished -= HandleTimeUp;
    }

    // This is to track if the player has finished reading instructions.
    public void CompleteTutorialAndStart()
    {
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(false);
        }

        //Ensure that keyboard keys doesn't re-click itself
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        StartTurn();
    }

    // This manages the start of the turn. 
    private void StartTurn()
    {
        rueObject = rueEnemy.rueRandomTool();
        ShowRueSign(rueObject);
        if (isGameOver || isVictory)
        {
            return;
        }

        canPlay = true;
        countdownTimer.StartCountdown(initialTime);
    }

    // Rue Signal Management Zone
    
    // This shows the signals of Rue's objects.
    private void ShowRueSign(GameObject choice)
    {
        HideRueSigns();
        if (choice == null)
        {
            return;
        }

        string toolName = choice.name.ToLower();

        if (toolName.Contains("scissor"))
        {
            if (rueSpriteRenderer != null && scissorRue != null)
            {
                rueSpriteRenderer.sprite = scissorRue;
            }
        }
        else if (toolName.Contains("book") && rueBookSign != null)
        {
            rueBookSign.SetActive(true);
        }
        else if (toolName.Contains("paperweight") && ruePaperweightSign != null)
        {
            ruePaperweightSign.SetActive(true);
        }
    }

    // Hides away the signals
    public void HideRueSigns()
    {
        if (rueSpriteRenderer != null && defaultRue != null)
        {
            rueSpriteRenderer.sprite = defaultRue;
        }
        if (rueBookSign != null)
        {
            rueBookSign.SetActive(false);
        }
        if (ruePaperweightSign != null)
        {
            ruePaperweightSign.SetActive(false);
        }
    }

    private void HandleTimeUp()
    {
        if (!canPlay || isGameOver || isVictory) return;

        // This is so the player can't press a key late. 
        canPlay = false; 
        if (timesUpFlash != null)
        {
            timesUpFlash.SetActive(true);
        }
        Debug.Log("Time is up! Picking a random sign...");
        PlaySound(timesUp);
        GameObject[] options = { scissor, book, paperweight };
        dealObject = options[Random.Range(0, options.Length)];

        StartCoroutine(TimesUpRoutine());
    }

    // This is to control the variables that if a certain object 
    // is passed through, then an action happens.
    private void ObjectChosen(InputAction.CallbackContext obj)
    {

        if (!canPlay || isGameOver || isVictory)
        {
            return;
        }

        string pressedKey = obj.control.name.ToLower();

        if (pressedKey == "a")
        {
            dealObject = scissor;
            Debug.Log("Scissor, It Is.");
        }
        else if (pressedKey == "s")
        {
            dealObject = book;
            Debug.Log("Book, It Is.");
        }
        else if (pressedKey == "d")
        {
            dealObject = paperweight;
            Debug.Log("Paperweight, It Is.");
        }
        else
        {
            return;
        }
        canPlay = false;
        PlaySound(pickItem);
        ResolveTurn();
    }

    // -----------------------------------
    // TURN MANAGEMENT
    // -----------------------------------

    private void ResolveTurn()
    {

        // The item will turn red upon selection!
        // Checking pair ups now.
        weapon.HighlightTool(dealObject);
        weapon.checkTools(dealObject, rueObject);

        // This will keep track if the player or Rue loses HP.
        if (WeaponUsage.winLosePlayer == true)
        {
            PlaySound(hitRueSound);
            if (rueHurt != null)
            {
                rueHurt.TriggerHurtIcon();
            }
            rueHealth -= 1;
            rueHealthDisplay.text = rueHealth.ToString();
            Debug.Log("Rue Health = " + rueHealth);

            CheckEndOfTurnState();
        }
        else if (WeaponUsage.winLoseRue == true) 
        {
            Debug.Log($"Rue attacked with {weapon.rueTool}! Defend yourself!");
            if (rueSpriteRenderer != null && rueAttacks != null)
            {
                rueSpriteRenderer.sprite = rueAttacks;
            }

            countdownTimer.StopCountdown();
            StartCoroutine(RueAttackRoutine());
        }
        else
        {
            PlaySound(tieSound);
            if (tieFlash != null)
            {
                tieFlash.SetActive(true);
            }
            Debug.Log("It's a tie!");
            StartCoroutine(TurnBreakRoutine());
        }
    }

    // -----------------------------------
    // MINIGAME MANAGEMENT
    // -----------------------------------

    private void HandleMinigameResult(bool savedHealth)
    {
        if (savedHealth)
        {
            PlaySound(attackBlockSuccess);
            Debug.Log("Successfully Blocked!");
            StartCoroutine(TurnBreakRoutine());
        }
        else
        {
            PlaySound(hitAdinSound);
            if (adinHurt != null)
            {
                adinHurt.TriggerHurtIcon();
            }
            playerHealth -= 1;
            adinHealthDisplay.text = playerHealth.ToString();
            Debug.Log("Player Health = " + playerHealth);

            CheckEndOfTurnState();
        }
    }

    private void CheckEndOfTurnState()
    {
        // If HPs are under 50%, danger prompt appears
        if (playerHealth <= maxPlayerHealth / 2 && underFiftyPlayer != true)
        {
            Debug.Log("DANGER: PLAYER IS UNDER 50%");
            underFiftyPlayer = true;
        }
        else if (rueHealth <= maxRueHealth / 2 && underFiftyRue != true)
        {
            Debug.Log("ALERT: RUE MAY DIE!");
            underFiftyRue = true;
        }

        // Prompts for healths going to 0.
        if (playerHealth <= 0)
        {
            Debug.Log("Player has lost! Game Over!");
            isGameOver = true;
            canPlay = false;
            if (deadAdin != null)
            {
                deadAdin.SetActive(true);
            }
            if (bgmSource != null)
            {
                bgmSource.Stop(); // Stops the looping music completely
            }
            PlaySound(adinHasPerished);
            StartCoroutine(GameOverRoutine());
        }
        else if (rueHealth <= 0)
        {
            if (rounds + 1 >= maxRounds)
            {
                Debug.Log("Final Round Won!");
                if (bgmSource != null)
                {
                    bgmSource.Stop();
                }
                isVictory = true;
                PlaySound(rueCry);
                StartCoroutine(FinalVictoryRoutine());
            }
            else
            {
                Debug.Log("Rue has lost! Next Round!");
                PlaySound(finalHitOnRueSound);
                StartCoroutine(VictoryRoutine());
                isVictory = true;
            }

        }
        else
        {
            StartCoroutine(TurnBreakRoutine());
        }
    }

    // -----------------------------------
    // TIME BREAK MANAGEMENT
    // -----------------------------------
    // This area manages very minor breaks from when you either:
    // win a round, lose, or are proceeding to the next turn.

    // This will have the round wait for a moment before continuing.
    // Good for giving time for sprites to react.

    // Self-Note: Coroutines are very helpful for adding breaks between rounds
    // and giving the player a little lee-way room to recover before going to the next round.
    private IEnumerator TurnBreakRoutine()
    {
        yield return new WaitForSeconds(0.5f);
        if (tieFlash != null)
        {
            tieFlash.SetActive(false);
        }
        // Ensures that the object is back to normal color... Heh.
        weapon.ResetToolVisual();
        StartTurn();
    }

    private IEnumerator RueAttackRoutine()
    {
        yield return new WaitForSeconds(rueWindUp);

        if (rueSpriteRenderer != null && defaultRue != null)
        {
            rueSpriteRenderer.sprite = defaultRue;
        }

        if (minigame != null)
        {
            minigame.StartMinigame(weapon.rueTool, HandleMinigameResult);
        }
        else
        {
            HandleMinigameResult(false);
        }

    }

    private IEnumerator GameOverRoutine()
    {
        yield return new WaitForSeconds(2.5f);

        if (deadAdin != null)
        {
            deadAdin.SetActive(false);
        }
        weapon.ResetToolVisual();
        gameOver.SetActive(true);
        mainGameUI.gameObject.SetActive(false);
    }

    private IEnumerator VictoryRoutine()
    {
        yield return new WaitForSeconds(turnBreakDuration);
        roundDisplay.text = "ROUND " + (rounds + 1);
        victory.SetActive(true);
        Time.timeScale = 0f; // Safe to freeze time AFTER the pause finishes
    }

    private IEnumerator FinalVictoryRoutine()
    {
        yield return new WaitForSeconds(1.5f);
        if (!isVictory) yield break;

        PlaySound(finalVictoryChime);
        weapon.ResetToolVisual();
        finalVictoryScreen.SetActive(true);
        mainGameUI.gameObject.SetActive(false);
        Time.timeScale = 0f;
    }
    
    private IEnumerator TimesUpRoutine()
    {
        yield return new WaitForSeconds(0.25f);

        if (timesUpFlash != null)
        {
            timesUpFlash.SetActive(false);
        }

        ResolveTurn();
    }

    // This method is for if Rue has lost all her health.
    // This initializes the next round.
    public void nextRound()
    {
        if (!isVictory)
        {
            return;
        }
        // Ensures that all Corountines are killed
        StopAllCoroutines();
        victory.SetActive(false);
        isVictory = false;
        Time.timeScale = 1f;

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        // Time Decrease when it gets to rounds 4, and 7. 
        // Basically, every three rounds, the time to pick your object is going to be smaller.
        // So act quickly.
        if (rounds == 1 || rounds == 2 || rounds == 3)
        {
            initialTime = baseTime;
        }
        else if (rounds == 4 || rounds == 5 || rounds == 6)
        {
            initialTime = Mathf.Max(1f, baseTime - 2f);
        }
        else if (rounds == 7 || rounds == 8 || rounds == 9)
        {
            initialTime = Mathf.Max(1f, baseTime - 3f);
        }

        rounds += 1;
        Debug.Log("Round " + rounds + " out of " + maxRounds + "!");


        // Health Updates
        // Every three rounds, health returns back to the start.
        if (rounds == 1 || rounds == 2 || rounds == 3)
        {
            rueHealth = 3 + 2 * rounds;
            playerHealth = 3 + rounds;
        }
        else if (rounds % 3 == 1)
        {
            rueHealth = 3;
            playerHealth = 3;
        }
        else if (rounds % 3 == 2)
        {
            rueHealth = 3 + 2;
            playerHealth = 3 + 1;
        }
        else if (rounds % 3 == 0)
        {
            rueHealth = 3 + 4;
            playerHealth = 3 + 2;
        }

        rueHealthDisplay.text = rueHealth.ToString();
        adinHealthDisplay.text = playerHealth.ToString();

        // Max Health Updates
        // Every three rounds, health returns back to the start.
        if (rounds == 1 || rounds == 2 || rounds == 3)
        {
            maxRueHealth = 3 + 2 * rounds;
            maxPlayerHealth = 3 + rounds;
        }
        else if (rounds % 3 == 1)
        {
            maxRueHealth = 3;
            maxPlayerHealth = 3;
        }
        else if (rounds % 3 == 2)
        {
            maxRueHealth = 3 + 2;
            maxPlayerHealth = 3 + 1;
        }
        else if (rounds % 3 == 0)
        {
            maxRueHealth = 3 + 4;
            maxPlayerHealth = 3 + 2;
        }

        underFiftyRue = false;
        underFiftyPlayer = false;

        // Start Again
        weapon.ResetToolVisual();
        StartTurn();
    }

}
