// EnemyNavigator
using System.Collections;   
using UnityEngine;
using UnityEngine.AI;       // For NavMeshAgent

// Makes the enemy chase the player on the NavMesh and shoot at them.

public class EnemyNavigator : MonoBehaviour
{
    [Header("Chasing")]
    [SerializeField] float detectionRange = 15f;  // Enemy only chases if the player is this close

    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;     // EnemyBullet prefab
    [SerializeField] Transform firePoint;         // where bullets come out
    [SerializeField] float fireRate = 1.5f;       // seconds between shots

    private NavMeshAgent navMeshAgent;            // Moves the enemy on the NavMesh
    private PlayerInputController player;         // Reference to the player

    void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();

        // We rotate the enemy with LookAt

        navMeshAgent.updateRotation = false;
    }

    void Start()
    {
        // Find the player in the scene 
        player = FindAnyObjectByType<PlayerInputController>();

        // Start shooting in parallel 
        StartCoroutine(FireRoutine());
    }

    void Update()
    {
        if (!player) return;   // Player is dead -> do nothing

        if (PlayerInRange())
        {
            //walks towards the player's current position
            navMeshAgent.SetDestination(player.transform.position);

            // faces the player, but onlyleft/right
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

    // Shoots a bullet every 'fireRate' seconds while the player exists
    IEnumerator FireRoutine()
    {
        while (player)
        {
            yield return new WaitForSeconds(fireRate);   

            if (player && PlayerInRange())
            {
                // Create the bullet at the fire point
                GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

                // Point it straight at the player 
                bullet.transform.LookAt(player.transform.position);
            }
        }
    }

    // Draws the detection range
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}