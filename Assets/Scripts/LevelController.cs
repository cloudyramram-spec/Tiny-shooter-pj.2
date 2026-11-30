using UnityEngine;
using UnityEngine.SceneManagement;   // To load scenes

// Restarts the current level
public class LevelController : MonoBehaviour
{
    [SerializeField] float reloadDelay = 1.5f;   // Seconds to wait before restarting

    //  call this when the player dies
    public void TriggerReloadLevel()
    {
        // Invoke calls ReloadLevel after 'reloadDelay' seconds
        Invoke(nameof(ReloadLevel), reloadDelay);
    }

    private void ReloadLevel()
    {
        // Load the scene we're currently in again/ restart
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}