using UnityEngine;

// Moves a projectile in a straight line, deals damage, and destroys it.

public class Bullet : MonoBehaviour
{
    [SerializeField] float speed = 15f;            // how fast the bullet flies
    [SerializeField] float lifetime = 3f;          // seconds before it disappears by itself
    [SerializeField] int damage = 1;               // how much damage it does
    [SerializeField] string shooterTag = "Player";   // who shot it (ignored on hit)

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        rb.linearVelocity = transform.forward * speed;   // Fly straight forward

        //destroy after 'lifetime' seconds if it hits nothing
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(shooterTag)) return;  // don't hit whoever shot it
        if (other.isTrigger) return;               // Ignore other triggers (coins, kill zone...)

        // Did we hit an enemy? -> damage it
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy) enemy.TakeDamage(damage);

        // Did we hit the player? -> damage them
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player) player.TakeDamage(damage);

        //destroy the bullet on collision
        Destroy(gameObject);
    }
}