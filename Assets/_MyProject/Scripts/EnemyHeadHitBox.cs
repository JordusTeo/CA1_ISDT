using UnityEngine;

/// <summary>
/// Detects bullets entering the enemy head trigger and applies bonus damage.
/// </summary>
public class EnemyHeadHitbox : MonoBehaviour
{
    [SerializeField] private EnemyHealth enemyHealth;

    [SerializeField] private float bonusDamage = 25f;

    /// <summary>
    /// Called when a bullet trigger collider overlaps the head hitbox.
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        Bullet bullet = other.GetComponent<Bullet>();

        if (bullet == null)
        {
            return;
        }

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(bonusDamage, true);
        }

        Destroy(other.gameObject);
    }
}
