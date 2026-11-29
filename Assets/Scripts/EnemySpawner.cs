using System.Collections;   // For coroutines
using UnityEngine;

// A fixed portal that spawns an enemy every few seconds.
// Same idea as the enemy's FireRoutine (L2_4), but spawning enemies.
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;      // The Enemy prefab to spawn
    [SerializeField] float spawnInterval = 5f;    // Seconds between spawns (1 enemy every 5 s)
    [SerializeField] int maxEnemies = 5;          // Don't spawn if there are already this many enemies

    void Start()
    {
        StartCoroutine(SpawnRoutine());   // Start spawning in parallel
    }

    IEnumerator SpawnRoutine()
    {
        while (true)   // Keep spawning for the whole level
        {
            yield return new WaitForSeconds(spawnInterval);   // Wait between spawns

            // Count how many enemies exist right now (placed + spawned)
            int enemyCount = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None).Length;

            if (enemyCount < maxEnemies)
            {
                // Spawn a new enemy 1 unit above the portal
                Instantiate(enemyPrefab, transform.position + Vector3.up, transform.rotation);
            }
        }
    }

    // Draws a purple sphere in the Scene view where enemies appear (debug only)
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position + Vector3.up, 0.5f);
    }
}