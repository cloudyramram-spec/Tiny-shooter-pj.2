using System.Collections;   // For coroutines (IEnumerator)
using UnityEngine;
using UnityEngine.AI;       // For NavMeshAgent

// Makes the enemy chase the player on the NavMesh and shoot at them.
// Based on the professor's EnemyNavigator (L2_4).
public class EnemyNavigator : MonoBehaviour
{
    [Header("Chasing")]
    [SerializeField] float detectionRange = 15f;  // Enemy only chases if the player is this close

    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;     // The EnemyBullet prefab
    [SerializeField] Transform firePoint;         // Where bullets come out
    [SerializeField] float fireRate = 1.5f;       // Seconds between shots

    private NavMeshAgent navMeshAgent;            // Moves the enemy on the NavMesh
    private PlayerInputController player;         // Reference to the player

    void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();

        // We rotate the enemy ourselves with LookAt (below),
        // so the agent shouldn't also rotate it (they would fight)
        navMeshAgent.updateRotation = false;
    }

    void Start()
    {
        // Find the player in the scene (L2_4)
        player = FindAnyObjectByType<PlayerInputController>();

        // Start shooting in parallel (coroutine, L2_4)
        StartCoroutine(FireRoutine());
    }

    void Update()
    {
        if (!player) return;   // Player is gone (e.g. dead) -> do nothing

        if (PlayerInRange())
        {
            // Walk towards the player's current position
            navMeshAgent.SetDestination(player.transform.position);

            // Face the player, but only turn left/right (keep our own height)
            Vector3 lookPos = new Vector3(player.transform.position.x,
                                          transform.position.y,
                                          player.transform.position.z);
            transform.LookAt(lookPos);
        }
        else
        {
            // Player too far away -> stop chasing
            navMeshAgent.ResetPath();
        }
    }

    // True if the player is within detectionRange
    private bool PlayerInRange()
    {
        return Vector3.Distance(transform.position, player.transform.position) <= detectionRange;
    }

    // Shoots a bullet every 'fireRate' seconds while the player exists (L2_4)
    IEnumerator FireRoutine()
    {
        while (player)
        {
            yield return new WaitForSeconds(fireRate);   // Pause this coroutine only

            if (player && PlayerInRange())
            {
                // Create the bullet at the fire point
                GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

                // Point it straight at the player (also works if the player is higher/lower)
                bullet.transform.LookAt(player.transform.position);
            }
        }
    }

    // Draws the detection range as a red circle in the Scene view (debug only)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}