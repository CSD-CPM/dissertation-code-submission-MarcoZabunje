using UnityEngine;

public class SimpleCouchCoopPush : MonoBehaviour
{
    private Rigidbody2D rb;
    private int playersNearby = 0;
    
    [Header("Settings")]
    public float heavyMass = 10000f; // Too heavy for one player
    public float normalMass = 200f; // Normal mass when both push
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("No Rigidbody2D on couch!");
            return;
        }
        
        // Start heavy
        rb.mass = heavyMass;
        Debug.Log("[COUCH] Initialized - needs both players to push");
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playersNearby++;
            Debug.Log($"[COUCH] Player touched. Count: {playersNearby}");
            UpdateCouchState();
        }
    }
    
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playersNearby--;
            if (playersNearby < 0) playersNearby = 0;
            Debug.Log($"[COUCH] Player left. Count: {playersNearby}");
            UpdateCouchState();
        }
    }
    
    void UpdateCouchState()
    {
        if (playersNearby >= 2)
        {
            rb.mass = normalMass;
            Debug.Log("[COUCH] UNLOCKED - Both players can push!");
        }
        else
        {
            rb.mass = heavyMass;
            rb.linearVelocity = Vector2.zero;
            Debug.Log("[COUCH] LOCKED - Need both players!");
        }
    }
}