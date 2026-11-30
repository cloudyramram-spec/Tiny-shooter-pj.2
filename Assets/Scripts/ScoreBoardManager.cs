using UnityEngine;
using UnityEngine.SceneManagement;   // To know which level we're in
using TMPro;                         // For the score text

// Keeps track of the coin score and shows it on screen.
// The score is carried from level 1 to level 2.
// Based on the professor's ScoreBoardManager (L2_3).
public class ScoreBoardManager : MonoBehaviour
{
    [SerializeField] TMP_Text scoreBoardText;   // The "Coins: X" text

    // 'static' = belongs to the class, not to one object,
    // so it SURVIVES when a new scene is loaded
    private static int savedScore = 0;          // Score saved when a level was completed

    private int score;                          // Current total score
    private int startScore;                     // Score when this level started

    public int Score => score;                       // Total coins (for the win screen)
    public int LevelCoins => score - startScore;     // Coins collected in THIS level (for the exit)

    void Start()
    {
        // If this is the first level, start a fresh game from 0
        if (SceneManager.GetActiveScene().buildIndex == 0) savedScore = 0;

        // Start this level with the score from previous levels.
        // (If the player dies, the level reloads and the coins collected
        //  in this attempt are lost -> back to savedScore. That's fair!)
        score = savedScore;
        startScore = savedScore;
        UpdateText();
    }

    // Called by coins when the player picks them up
    public void IncreaseScore(int amount)
    {
        score += amount;
        UpdateText();
    }

    // Called by the goal when the level is completed
    public void SaveScore()
    {
        savedScore = score;
    }

    private void UpdateText()
    {
        if (scoreBoardText) scoreBoardText.text = "Coins: " + score;
    }
}