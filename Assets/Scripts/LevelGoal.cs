using UnityEngine;
using UnityEngine.SceneManagement;   // To load the next level 
using TMPro;                         // For the UI texts

/* The level exit.
 - Locked (red) until the player has collected enough coins in this level 
 - Unlocked (green): touching it loads the next level
 - In the LAST level: shows the congratulations screen with the score*/


public class LevelGoal : MonoBehaviour
{
    [Header("Exit requirement (bonus)")]
    [SerializeField] int coinsRequired = 5;          // Coins needed in this level to open the exit

    [Header("Visuals")]
    [SerializeField] Color lockedColor = Color.red;
    [SerializeField] Color unlockedColor = Color.green;

    [Header("UI")]
    [SerializeField] TMP_Text messageText;           // "You need X coins!" message
    [SerializeField] GameObject winPanel;            // Congratulations screen (last level only)
    [SerializeField] TMP_Text winText;               // Text inside the win panel

    private ScoreBoardManager scoreBoard;
    private Renderer goalRenderer;                   // holds the goal's colour
    private bool levelDone = false;        //so that the level can't be completed twice

    void Start()
    {
        Time.timeScale = 1f;   // Make sure the game isn't frozen 0=frozen

        scoreBoard = FindAnyObjectByType<ScoreBoardManager>();
        goalRenderer = GetComponent<Renderer>();

        if (winPanel) winPanel.SetActive(false);    // Hide the win screen at the start
        if (messageText) messageText.text = "";
    }

    void Update()
    {
        // Show the player whether the exit is open, 
        // after the last coin collected, instantly open/changes to green
        goalRenderer.material.color = IsUnlocked() ? unlockedColor : lockedColor;
    }

    private bool IsUnlocked()
    {
        return scoreBoard.LevelCoins >= coinsRequired;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (levelDone) return;                       // prevents loading the same lvl twice
        if (!other.CompareTag("Player")) return;     // only the player can use the exit

        // Not enough coins, shows the message
        if (!IsUnlocked())
        {
            ShowMessage("You need " + coinsRequired + " coins to open the exit! ("
                        + scoreBoard.LevelCoins + "/" + coinsRequired + ")");
            return;
        }

        levelDone = true;
        scoreBoard.SaveScore();                      // carries the score to the next level

        //the next level (+1) scene 0->scene 1 (lvl 1 to lvl 2 and stops since htere is no lvl 3)
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene < SceneManager.sceneCountInBuildSettings) //for how many scenes in Built profiles
        {
            SceneManager.LoadScene(nextScene);       // Go to the next level
        }
        else
        {
            ShowWinScreen();                         //if there is no lvl after, the congrats text appears
        }
    }

    private void ShowWinScreen()
    {
        if (winPanel) winPanel.SetActive(true); //activates the congrats screen
        if (winText) winText.text = "Congratulations!\nYou completed the game!\n\nCoins: " + scoreBoard.Score;
             //+ showing the score from both lvls coins collected in both 
        Time.timeScale = 0f;   // Freeze the game (enemies, portal, player all stop)
    }

    private void ShowMessage(string message)
    {
        if (!messageText) return;
        messageText.text = message;

        // Hide the message after 2 seconds
        CancelInvoke(nameof(HideMessage));
        Invoke(nameof(HideMessage), 2f);
    }

    private void HideMessage()
    {
        if (messageText) messageText.text = "";
    }
}