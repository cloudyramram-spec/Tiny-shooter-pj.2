using UnityEngine;
using UnityEngine.UI;   // For the health bar Slider (UI step later)

// The enemy's health. When it reaches 0, the enemy is destroyed.
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float maxHealth = 3f;     // How many hits the enemy can take
    [SerializeField] Slider healthBar;         // Health bar above the enemy (UI step later)
    [SerializeField] GameObject deathVFX;      // Optional explosion effect (L2_5), can stay empty

    private float health;                      // Current health
    private bool isDead = false;

    void Start()
    {
        health = maxHealth;                    // Start with full health
        UpdateHealthBar();
    }

    // Called by the player's bullets
    public void TakeDamage(float amount)
    {
        if (isDead) return;

        health -= amount;
        UpdateHealthBar();

        if (health <= 0) Die();
    }

    private void UpdateHealthBar()
    {
        // Slider value goes from 0 (empty) to 1 (full) (L2_5)
        if (healthBar) healthBar.value = health / maxHealth;
    }

    private void Die()
    {
        isDead = true;

        // Spawn an explosion effect if one is assigned (L2_5)
        if (deathVFX) Instantiate(deathVFX, transform.position, Quaternion.identity);

        Destroy(gameObject);   // Remove the enemy (and its robot model) from the scene
    }
}