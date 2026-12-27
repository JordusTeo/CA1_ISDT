using UnityEngine;

// handles the bullet logic where it shall stop when it physically hits a wall, enemy collider etc.
public class Bullet : MonoBehaviour
{
    [SerializeField] private float damage = 25f;

    [SerializeField] private float lifetime = 3f;

    [SerializeField] private float bulletHoleOffset = 0.01f;

    [SerializeField] private GameObject bulletholeGraphic;

    /* private void Start()
    {
        //remove old bullets in the scene
        Destroy(gameObject, lifetime);
    } */


    // -----  When the bullet physically hits another collider ------
    private void OnCollisionEnter(Collision collision)
    {
        // Applies damage if the bullet hits an object with the enemy health component
        EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        SpawnBulletHole(collision);
    }

    private void SpawnBulletHole(Collision collision)
    {
        // Use the first contact point between the bullet and the object.
        ContactPoint contact = collision.contacts[0];

        // Move the hole slightly away from the surface to prevent z-fighting.
        Vector3 bulletHolePosition = contact.point + contact.normal * bulletHoleOffset;

        // Rotate the bullet hole so its forward direction matches the surface normal.
        Quaternion bulletHoleRotation = Quaternion.LookRotation(contact.normal);

        GameObject bulletHole = Instantiate(
            bulletholeGraphic,
            bulletHolePosition,
            bulletHoleRotation
        );

        // Destroy the bullet hole after a delay to prevent too many objects in the scene.
        Destroy(bulletHole, lifetime);

    }
}