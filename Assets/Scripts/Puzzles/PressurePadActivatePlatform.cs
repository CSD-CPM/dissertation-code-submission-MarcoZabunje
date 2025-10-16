using UnityEngine;
using MoreMountains.CorgiEngine;

public class PressurePadActivatePlatform : MonoBehaviour
{
    [Header("Platform to Activate")]
    public MovingPlatform targetPlatform;
    
    [Header("Behavior")]
    [Tooltip("Should platform stay active after player leaves pad?")]
    public bool stayActive = true;
    
    [Header("Visual Feedback")]
    public Color activatedColor = Color.green;
    public Color deactivatedColor = Color.red;
    
    private SpriteRenderer spriteRenderer;
    private bool playerOnPad = false;
    private bool hasBeenActivated = false;

    void Awake()
    {
        // Disable platform immediately before it starts moving
        if (targetPlatform != null)
        {
            targetPlatform.enabled = false;
        }
    }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Set initial color
        if (spriteRenderer != null)
        {
            spriteRenderer.color = deactivatedColor;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !playerOnPad)
        {
            ActivatePlatform();
            playerOnPad = true;
            
            // Visual feedback
            if (spriteRenderer != null)
            {
                spriteRenderer.color = activatedColor;
            }
            
            Debug.Log("Pressure pad activated - platform moving!");
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && playerOnPad)
        {
            playerOnPad = false;
            
            // Only deactivate if not set to stay active
            if (!stayActive)
            {
                DeactivatePlatform();
                
                // Visual feedback
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = deactivatedColor;
                }
                
                Debug.Log("Pressure pad deactivated - platform stopped!");
            }
        }
    }

    void ActivatePlatform()
    {
        if (targetPlatform != null)
        {
            targetPlatform.enabled = true;
            hasBeenActivated = true;
            Debug.Log("Platform activated!");
        }
    }

    void DeactivatePlatform()
    {
        if (targetPlatform != null)
        {
            targetPlatform.enabled = false;
            Debug.Log("Platform deactivated!");
        }
    }
}