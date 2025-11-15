using UnityEngine;

public class ProjectileBlocker : MonoBehaviour
{
    [Header("What to Block")]
    public LayerMask projectileLayer;
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if it's a projectile
        if (((1 << collision.gameObject.layer) & projectileLayer) != 0)
        {
            Debug.Log("Pushable block blocked projectile: " + collision.gameObject.name);
            
            // Destroy the projectile
            Destroy(collision.gameObject);
        }
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        // Backup check in case it's a trigger
        if (((1 << collision.gameObject.layer) & projectileLayer) != 0)
        {
            Debug.Log("Pushable block blocked projectile (trigger): " + collision.gameObject.name);
            Destroy(collision.gameObject);
        }
    }
}