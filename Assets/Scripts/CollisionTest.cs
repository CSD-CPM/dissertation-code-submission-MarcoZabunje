using UnityEngine;

public static class CollisionTest
{
    public static void Execute()
    {
        GameObject jovan = GameObject.Find("JovanPlayer");
        GameObject floor = GameObject.Find("Floor");
        GameObject leftWall = GameObject.Find("LeftWall");
        GameObject rightWall = GameObject.Find("RightWall");
        
        Debug.Log("=== COLLISION SETUP VERIFICATION ===");
        
        if (jovan != null)
        {
            Debug.Log($"Jovan Position: {jovan.transform.position}");
            
            // Check Jovan's physics components
            Rigidbody2D rb = jovan.GetComponent<Rigidbody2D>();
            Collider2D col = jovan.GetComponent<Collider2D>();
            
            Debug.Log($"Jovan has Rigidbody2D: {rb != null}");
            Debug.Log($"Jovan has Collider2D: {col != null}");
            
            if (rb != null)
            {
                Debug.Log($"Rigidbody2D - Gravity Scale: {rb.gravityScale}, Body Type: {rb.bodyType}");
            }
        }
        
        if (floor != null)
        {
            Debug.Log($"Floor Position: {floor.transform.position}");
            BoxCollider2D floorCol = floor.GetComponent<BoxCollider2D>();
            if (floorCol != null)
            {
                Debug.Log($"Floor Collider Size: {floorCol.size}, Enabled: {floorCol.enabled}");
            }
        }
        
        if (leftWall != null)
        {
            Debug.Log($"Left Wall Position: {leftWall.transform.position}");
        }
        
        if (rightWall != null)
        {
            Debug.Log($"Right Wall Position: {rightWall.transform.position}");
        }
        
        Debug.Log("=== VERIFICATION COMPLETE ===");
    }
}