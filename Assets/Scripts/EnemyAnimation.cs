using UnityEngine;
using UnityEngine.AI;   // For NavMeshAgent

// Plays the robot's walk animation while the enemy is moving
// robotSphere model (child of Enemy)
public class EnemyAnimation : MonoBehaviour
{
    private Animator anim;          // the robot's Animator
    private NavMeshAgent agent;     // NavMeshAgent is on the parent (Enemy)

    void Awake()
    {
        anim = GetComponent<Animator>();
        agent = GetComponentInParent<NavMeshAgent>();   // Searches this object and its parents
    }

    void Update()
    {
        // Moving faster than a tiny amount -> walk, otherwise -> idle
        bool isMoving = agent.velocity.magnitude > 0.1f;
        anim.SetBool("Walk_Anim", isMoving); 
    }
}