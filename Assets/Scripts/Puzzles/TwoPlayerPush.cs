using UnityEngine;
using MoreMountains.CorgiEngine;

public class TwoPlayerPush : MonoBehaviour
{
    [Header("Settings")]
    public float requiredPushForce = 150f;
    public float moveSpeed = 2f;
    
    private bool player1Pushing = false;
    private bool player2Pushing = false;
    private Rigidbody2D rb;
    private bool canBePushed = false;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static; // Can't be pushed initially
    }
    
    void Update()
    {
        // Only check after power is on
        if (!canBePushed && CompareTag("Pushable"))
        {
            canBePushed = true;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
        
        if (!canBePushed) return;
        
        // Check if both players are pushing
        if (player1Pushing && player2Pushing)
        {
            // Move the TV stand
            transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
            
            // Check if moved enough
            if (transform.position.x > 8f)
            {
                PuzzleManager.Instance.OnTVStandMoved();
                enabled = false; // Stop checking
            }
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        Character character = collision.gameObject.GetComponent<Character>();
        if (character != null)
        {
            if (character.PlayerID == "Player1")
                player1Pushing = true;
            else if (character.PlayerID == "Player2")
                player2Pushing = true;
        }
    }
    
    void OnCollisionExit2D(Collision2D collision)
    {
        Character character = collision.gameObject.GetComponent<Character>();
        if (character != null)
        {
            if (character.PlayerID == "Player1")
                player1Pushing = false;
            else if (character.PlayerID == "Player2")
                player2Pushing = false;
        }
    }
}