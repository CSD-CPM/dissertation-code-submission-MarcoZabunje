using UnityEngine;
using MoreMountains.CorgiEngine;

public class CoopCameraController : MonoBehaviour
{
    [Header("Players")]
    public Transform player1;
    public Transform player2;
    
    [Header("Camera Settings")]
    public float minZoom = 5f;
    public float maxZoom = 10f;
    public float zoomSpeed = 2f;
    public float followSpeed = 3f;
    public float maxPlayerDistance = 15f;
    
    [Header("Bounds")]
    public float leftBound = -30f;
    public float rightBound = 30f;
    public float topBound = 5f;
    public float bottomBound = -5f;
    
    private Camera cam;
    private CameraController corgiCamera;
    
    void Start()
    {
        cam = GetComponent<Camera>();
        corgiCamera = GetComponent<CameraController>();
        
        // Disable Corgi's camera follow
        if (corgiCamera != null)
        {
            corgiCamera.FollowsPlayer = false;
        }
        
        // Find players if not assigned
        if (player1 == null)
        {
            GameObject p1 = GameObject.Find("Player1_Jovan");
            if (p1 != null) player1 = p1.transform;
        }
        if (player2 == null)
        {
            GameObject p2 = GameObject.Find("Player2_Tia");
            if (p2 != null) player2 = p2.transform;
        }
    }
    
    void LateUpdate()
    {
        if (player1 == null || player2 == null)
            return;
        
        // Calculate center point between players
        Vector3 centerPoint = (player1.position + player2.position) / 2f;
        
        // Calculate distance between players
        float distance = Vector3.Distance(player1.position, player2.position);
        
        // MUCH SMALLER ZOOM RANGE - barely noticeable
        float targetZoom = Mathf.Lerp(minZoom, maxZoom, distance / maxPlayerDistance);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, zoomSpeed * Time.deltaTime);
        
        // Keep camera Z position
        centerPoint.z = transform.position.z;
        
        // Only follow horizontally, keep Y relatively stable
        float targetX = centerPoint.x;
        float targetY = Mathf.Lerp(transform.position.y, centerPoint.y, 0.1f); // Slow vertical follow
        
        // Clamp to room boundaries (prevents seeing next room)
        targetX = Mathf.Clamp(targetX, leftBound, rightBound);
        targetY = Mathf.Clamp(targetY, bottomBound, topBound);
        
        Vector3 targetPosition = new Vector3(targetX, targetY, transform.position.z);
        
        // Smooth follow
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
        
        // Prevent players from getting too far apart
        if (distance > maxPlayerDistance)
        {
            // Optional: Add visual indicator that players are too far
            Debug.LogWarning("Players too far apart!");
        }
    }
    
    void OnDrawGizmosSelected()
    {
        // Draw level bounds in editor
        Gizmos.color = Color.yellow;
        Vector3 topLeft = new Vector3(leftBound, topBound, 0);
        Vector3 topRight = new Vector3(rightBound, topBound, 0);
        Vector3 bottomLeft = new Vector3(leftBound, bottomBound, 0);
        Vector3 bottomRight = new Vector3(rightBound, bottomBound, 0);
        
        Gizmos.DrawLine(topLeft, topRight);
        Gizmos.DrawLine(topRight, bottomRight);
        Gizmos.DrawLine(bottomRight, bottomLeft);
        Gizmos.DrawLine(bottomLeft, topLeft);
    }
}
