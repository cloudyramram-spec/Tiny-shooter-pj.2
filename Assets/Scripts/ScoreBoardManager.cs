using UnityEngine;
using TMPro;   // For TextMeshPro text (UI step later)

// Keeps track of the coin score and shows it on screen.
// Based on the professor's ScoreBoardManager (L2_3).
public class ScoreBoardManager : MonoBehaviour
{
    [SerializeField] TMP_Text scoreBoardText;   // The score text (we fill this in the UI step)

    private int score = 0;
    public int Score => score;                  // Other scripts can READ the score (e.g. the exit door)

    void Start()
    {
        UpdateText();
    }

    // Called by coins when the player picks them up
    public void IncreaseScore(int amount)
    {
        score += amount;
        Debug.Log("Coins: " + score);           // So we can test before the UI exists
        UpdateText();
    }

    private void UpdateText()
    {
        if (scoreBoardText) scoreBoardText.text = "Coins: " + score;
    }
}