using UnityEngine;
using UnityEngine.UI;   // For the heart images (UI step later)

// The player's lives. When they reach 0, the player dies and the level restarts.
// Based on the professor's PlayerHealth (L2_5).
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int maxLives = 3;       // How many hits the player can take
    [SerializeField] Image[] livesBar;       // Heart images (we fill this in the UI step)

    private int lives;                       // Current lives
    private bool isDead = false;             // So we don't die twice

    void Start()
    {
        lives = maxLives;                    // Start with full lives
        UpdateLivesBar();
    }

    // Called by enemy bullets
    public void TakeDamage(int amount)
    {
        if (isDead) return;

        lives -= amount;
        if (lives < 0) lives = 0;            // Never below 0
        UpdateLivesBar();

        if (lives == 0) Die();
    }

    // Called when lives reach 0, or by the KillZone when falling
    public void Die()
    {
        if (isDead) return;
        isDead = true;

        lives = 0;
        UpdateLivesBar();
        Debug.Log("Player died!");

        // Ask the LevelController to restart the level (L2_3)
        LevelController levelController = FindAnyObjectByType<LevelController>();
        if (levelController) levelController.TriggerReloadLevel();

        // Hide the player while waiting for the restart
        gameObject.SetActive(false);
    }

    // Shows one heart per remaining life (L2_5)
    private void UpdateLivesBar()
    {
        if (livesBar == null) return;        // No hearts assigned yet -> skip

        for (int i = 0; i < livesBar.Length; i++)
        {
            // Heart i is visible only if we still have more than i lives
            livesBar[i].gameObject.SetActive(i < lives);
        }
    }
}