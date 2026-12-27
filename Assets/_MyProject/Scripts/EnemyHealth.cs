using UnityEngine;

/// <summary>
/// Stores enemy health and handles damage taken from bullets.
/// </summary>
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;

    [SerializeField] private float headshotMultiplier = 2f;
    
    [Header("Death Settings")]
    [SerializeField] private Animator enemyAnimator;

    [SerializeField] private string deathTriggerName = "Die";

    [SerializeField] private float destroyDelay = 3f;

    private float currentHealth;
    
    private bool isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    /// <summary>
    /// Reduces enemy health and destroys the enemy when health reaches zero.
    /// </summary>
    public void TakeDamage(float damage, bool isHeadshot = false)
    {
        // If enemy is already dead, it won't take anymore damage
        if(isDead)
        {
            return;
        }

        float finalDamage = isHeadshot ? damage * headshotMultiplier : damage;

        currentHealth -= finalDamage;

        // Calls the Vignette to tint red when the enemy is hit
        DamageVignette.Instance.Flash();

        if (currentHealth <= 0f)
        {
            // Enemy dies and plays dying animation
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        if(enemyAnimator != null)
        {
            enemyAnimator.SetTrigger(deathTriggerName);
        }

        // Remove the enemy after the animation has finished.
        Destroy(gameObject, destroyDelay);
    }
}
