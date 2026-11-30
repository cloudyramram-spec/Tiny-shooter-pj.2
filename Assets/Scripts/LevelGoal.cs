using UnityEngine;
using UnityEngine.SceneManagement;   // To load the next level (L2_3)
using TMPro;                         // For the UI texts

// The level exit.
// - Locked (red) until the player has collected enough coins in this level (BONUS POINT)
// - Unlocked (green): touching it loads the next level
// - In the LAST level: shows the congratulations screen with the score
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
    private Renderer goalRenderer;                   // To change the goal's colour
    private bool levelDone = false;

    void Start()
    {
        Time.timeScale = 1f;   // Make sure the game isn't frozen (we freeze it on the win screen)

        scoreBoard = FindAnyObjectByType<ScoreBoardManager>();
        goalRenderer = GetComponent<Renderer>();

        if (winPanel) winPanel.SetActive(false);    // Hide the win screen at the start
        if (messageText) messageText.text = "";
    }

    void Update()
    {
        // Show the player whether the exit is open: red = locked, green = unlocked
        goalRenderer.material.color = IsUnlocked() ? unlockedColor : lockedColor;
    }

    private bool IsUnlocked()
    {
        return scoreBoard.LevelCoins >= coinsRequired;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (levelDone) return;                       // Already finished
        if (!other.CompareTag("Player")) return;     // Only the player can use the exit

        // Not enough coins yet -> tell the player and do nothing
        if (!IsUnlocked())
        {
            ShowMessage("You need " + coinsRequired + " coins to open the exit! ("
                        + scoreBoard.LevelCoins + "/" + coinsRequired + ")");
            return;
        }

        levelDone = true;
        scoreBoard.SaveScore();                      // Carry the score to the next level

        // Is there another level after this one in the Build Profiles list?
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);       // Go to the next level
        }
        else
        {
            ShowWinScreen();                         // This was the last level -> we won!
        }
    }

    private void ShowWinScreen()
    {
        if (winPanel) winPanel.SetActive(true);
        if (winText) winText.text = "Congratulations!\nYou completed the game!\n\nCoins: " + scoreBoard.Score;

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