using UnityEngine;
using MoreMountains.CorgiEngine;

public class HeavyPushable : MonoBehaviour
{
    [Header("Push Settings")]
    public float requiredPushForce = 100f;
    public float pushResistance = 0.95f; // Higher = harder to push
    public bool requiresBothPlayers = false;
    
    private Rigidbody2D rb;
    private int playersCurrentlyPushing = 0;
    private float currentPushForce = 0f;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.mass = 200f;
        rb.linearDamping = 10f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }
    
    void FixedUpdate()
    {
        // Apply resistance - object slows down quickly
        if (rb.linearVelocity.x != 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * pushResistance, rb.linearVelocity.y);
            
            // Stop completely if moving too slow
            if (Mathf.Abs(rb.linearVelocity.x) < 0.01f)
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
        }
    }
    
    void OnCollisionStay2D(Collision2D collision)
    {
        Character character = collision.gameObject.GetComponent<Character>();
        if (character != null)
        {
            CharacterHorizontalMovement movement = character.GetComponent<CharacterHorizontalMovement>();
            if (movement != null && Mathf.Abs(movement.HorizontalMovementForce) > 0.1f)
            {
                // Only move if pushing hard enough
                if (requiresBothPlayers && playersCurrentlyPushing < 2)
                {
                    // Need both players
                    Debug.Log("Need both players to push this!");
                    rb.linearVelocity = Vector2.zero;
                    return;
                }
                
                // Apply push but with heavy resistance
                float pushDirection = Mathf.Sign(movement.HorizontalMovementForce);
                rb.linearVelocity = new Vector2(pushDirection * 0.3f, rb.linearVelocity.y);
            }
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playersCurrentlyPushing++;
            Debug.Log("Players pushing: " + playersCurrentlyPushing);
        }
    }
    
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playersCurrentlyPushing--;
            rb.linearVelocity = Vector2.zero; // Stop when player stops pushing
        }
    }
}