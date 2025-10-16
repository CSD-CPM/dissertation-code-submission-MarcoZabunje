using UnityEngine;
using MoreMountains.CorgiEngine;
using System.Collections.Generic;

public class PressurePadDirectionChange : MonoBehaviour
{
    [Header("Platform to Control")]
    public MovingPlatform targetPlatform;
    
    [Header("Movement Directions")]
    [Tooltip("Waypoints for vertical movement (top to bottom)")]
    public Vector3[] verticalWaypoints = new Vector3[2];
    
    [Tooltip("Waypoints for horizontal movement (left to right)")]
    public Vector3[] horizontalWaypoints = new Vector3[2];
    
    [Header("Behavior")]
    [Tooltip("Should direction stay changed after player leaves pad?")]
    public bool permanentChange = false;
    
    [Header("Visual Feedback")]
    public Color activatedColor = Color.green;
    public Color deactivatedColor = Color.red;
    
    private SpriteRenderer spriteRenderer;
    private bool playerOnPad = false;
    private bool isHorizontal = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Set initial color
        if (spriteRenderer != null)
        {
            spriteRenderer.color = deactivatedColor;
        }
        
        // Store current platform path as vertical if not set
        if (verticalWaypoints[0] == Vector3.zero && targetPlatform != null && targetPlatform.PathElements.Count >= 2)
        {
            verticalWaypoints[0] = targetPlatform.PathElements[0].PathElementPosition;
            verticalWaypoints[1] = targetPlatform.PathElements[1].PathElementPosition;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !playerOnPad)
        {
            ChangeToHorizontal();
            playerOnPad = true;
            
            // Visual feedback
            if (spriteRenderer != null)
            {
                spriteRenderer.color = activatedColor;
            }
            
            Debug.Log("Pressure pad activated - platform direction changed to horizontal!");
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && playerOnPad)
        {
            playerOnPad = false;
            
            // Only revert if not permanent
            if (!permanentChange)
            {
                ChangeToVertical();
                
                // Visual feedback
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = deactivatedColor;
                }
                
                Debug.Log("Pressure pad deactivated - platform reverted to vertical!");
            }
        }
    }

    void ChangeToHorizontal()
    {
        if (targetPlatform != null && horizontalWaypoints.Length >= 2 && !isHorizontal)
        {
            // Modify existing path elements
            if (targetPlatform.PathElements.Count >= 2)
            {
                var element0 = targetPlatform.PathElements[0];
                element0.PathElementPosition = horizontalWaypoints[0];
                targetPlatform.PathElements[0] = element0;
                
                var element1 = targetPlatform.PathElements[1];
                element1.PathElementPosition = horizontalWaypoints[1];
                targetPlatform.PathElements[1] = element1;
                
                // Reset platform to start of new path
                targetPlatform.transform.position = horizontalWaypoints[0];
            }
            
            isHorizontal = true;
            Debug.Log("Platform switched to horizontal path");
        }
    }

    void ChangeToVertical()
    {
        if (targetPlatform != null && verticalWaypoints.Length >= 2 && isHorizontal)
        {
            // Modify existing path elements
            if (targetPlatform.PathElements.Count >= 2)
            {
                var element0 = targetPlatform.PathElements[0];
                element0.PathElementPosition = verticalWaypoints[0];
                targetPlatform.PathElements[0] = element0;
                
                var element1 = targetPlatform.PathElements[1];
                element1.PathElementPosition = verticalWaypoints[1];
                targetPlatform.PathElements[1] = element1;
                
                // Reset platform to start of new path
                targetPlatform.transform.position = verticalWaypoints[0];
            }
            
            isHorizontal = false;
            Debug.Log("Platform switched to vertical path");
        }
    }
}