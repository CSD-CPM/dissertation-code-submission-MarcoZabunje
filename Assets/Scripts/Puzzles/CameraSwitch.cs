using UnityEngine;
using Unity.Cinemachine;

public class CameraConfinerSwitcher : MonoBehaviour
{
    [Header("What this zone switches TO")]
    public Collider2D newBoundsCollider;
    
    [Header("References")]
    public CinemachineCamera cinemachineCamera;
    
    private CinemachineConfiner2D confiner;
    private bool hasTriggered = false;

    void Start()
    {
        if (cinemachineCamera != null)
        {
            confiner = cinemachineCamera.GetComponent<CinemachineConfiner2D>();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;
        
        if (other.CompareTag("Player"))
        {
            if (confiner != null && newBoundsCollider != null)
            {
                // Disable confiner temporarily
                confiner.enabled = false;
                
                // Change bounds
                confiner.BoundingShape2D = newBoundsCollider;
                
                // Re-enable to force refresh
                confiner.enabled = true;
                
                // Force invalidate cache
                confiner.InvalidateCache();
                
                hasTriggered = true;
                Debug.Log($"[SWITCH] ✅ Switched to {newBoundsCollider.gameObject.name} and FORCED REFRESH");
            }
        }
    }
}