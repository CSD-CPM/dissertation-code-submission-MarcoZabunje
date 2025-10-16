using UnityEngine;

public class SimpleCoopCamera : MonoBehaviour
{
    [Header("Players")]
    public Transform player1;
    public Transform player2;
    
    [Header("Camera Settings")]
    public float smoothSpeed = 3f;
    public float baseZoom = 5f;
    public float maxZoom = 5.5f; // Barely any zoom
    public float verticalOffset = 0f; // Keep camera at fixed Y
    
    [Header("Boundaries")]
    public float leftLimit = -10f;
    public float rightLimit = 10f;
    
    private Camera cam;
    
    void Start()
    {
        cam = GetComponent<Camera>();
        cam.orthographicSize = baseZoom;
        
        // Auto-find players if not assigned
        if (player1 == null)
        {
            GameObject p1 = GameObject.FindGameObjectWithTag("Player");
            if (p1 != null) player1 = p1.transform;
        }
        if (player2 == null)
        {
            GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
            if (players.Length > 1) 
            {
                player2 = players[1].transform;
            }
        }
    }
    
    void LateUpdate()
    {
        if (player1 == null || player2 == null) 
        {
            // Try to find players again
            GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
            if (players.Length >= 2)
            {
                player1 = players[0].transform;
                player2 = players[1].transform;
            }
            return;
        }
        
        // Get the middle X position between players
        float middleX = (player1.position.x + player2.position.x) / 2f;
        
        // Calculate distance for slight zoom
        float distance = Mathf.Abs(player1.position.x - player2.position.x);
        
        // Very subtle zoom - barely noticeable
        float targetZoom = Mathf.Lerp(baseZoom, maxZoom, distance / 20f);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, Time.deltaTime);
        
        // Clamp X to boundaries
        middleX = Mathf.Clamp(middleX, leftLimit, rightLimit);
        
        // Target position - ONLY move horizontally
        Vector3 targetPos = new Vector3(middleX, verticalOffset, -10f);
        
        // Smooth movement - horizontal only
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
    }
    
    public void SetLimits(float left, float right)
    {
        leftLimit = left;
        rightLimit = right;
    }
}