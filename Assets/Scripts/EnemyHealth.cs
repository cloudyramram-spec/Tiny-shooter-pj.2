using UnityEngine;
using UnityEngine.UI;   //fot health bar slider

//  enemy's health when s 0, the enemy is destroyed
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float maxHealth = 3f;     // how many hits the enemy can take
    [SerializeField] Slider healthBar;         // health bar above the enemy UI
    [SerializeField] GameObject deathVFX;      // Optional explosion effect 

    private float health;                      // Current health
    private bool isDead = false;

    void Start()
    {
        health = maxHealth;                    // start with full health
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
        // Slider value goes from empty to full
        if (healthBar) healthBar.value = health / maxHealth;
    }

    private void Die()
    {
        isDead = true;

        // Spawn an explosion effect
        if (deathVFX) Instantiate(deathVFX, transform.position, Quaternion.identity);

        Destroy(gameObject);   // Remove the enemy from the scene
    }
}