using UnityEngine;
using MoreMountains.CorgiEngine;

public class PressurePadFreeze : MonoBehaviour
{
    [Header("Platform to Freeze")]
    public MovingPlatform targetPlatform;
    
    [Header("Visual Feedback")]
    public Color activatedColor = Color.green;
    public Color deactivatedColor = Color.red;
    
    private SpriteRenderer spriteRenderer;
    private bool playerOnPad = false;
    private float originalSpeed;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (targetPlatform != null)
        {
            originalSpeed = targetPlatform.MovementSpeed;
        }
        
        // Set initial color
        if (spriteRenderer != null)
        {
            spriteRenderer.color = deactivatedColor;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if player entered
        if (collision.CompareTag("Player") && !playerOnPad)
        {
            FreezePlatform();
            playerOnPad = true;
            
            // Visual feedback
            if (spriteRenderer != null)
            {
                spriteRenderer.color = activatedColor;
            }
            
            Debug.Log("Pressure pad activated - platform frozen!");
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        // Check if player left
        if (collision.CompareTag("Player") && playerOnPad)
        {
            UnfreezePlatform();
            playerOnPad = false;
            
            // Visual feedback
            if (spriteRenderer != null)
            {
                spriteRenderer.color = deactivatedColor;
            }
            
            Debug.Log("Pressure pad deactivated - platform moving!");
        }
    }

    void FreezePlatform()
    {
        if (targetPlatform != null)
        {
            // Stop the platform by setting speed to 0
            targetPlatform.MovementSpeed = 0f;
        }
    }

    void UnfreezePlatform()
    {
        if (targetPlatform != null)
        {
            // Restore original speed
            targetPlatform.MovementSpeed = originalSpeed;
        }
    }
}