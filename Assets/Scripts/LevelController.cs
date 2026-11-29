using UnityEngine;
using UnityEngine.SceneManagement;   // To load scenes (L2_3)

// Restarts the current level. Lives on the "GameplayManager" object.
// Based on the professor's LevelController (L2_3).
public class LevelController : MonoBehaviour
{
    [SerializeField] float reloadDelay = 1.5f;   // Seconds to wait before restarting

    // Other scripts call this when the player dies
    public void TriggerReloadLevel()
    {
        // Invoke calls ReloadLevel after 'reloadDelay' seconds
        Invoke(nameof(ReloadLevel), reloadDelay);
    }

    private void ReloadLevel()
    {
        // Load the scene we're currently in again (= restart)
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}