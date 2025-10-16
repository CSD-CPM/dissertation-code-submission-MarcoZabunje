using UnityEngine;

public static class LevelSetupLock
{
    public static void Execute()
    {
        // Get your manually positioned objects
        GameObject jovan = GameObject.Find("JovanPlayer");
        GameObject apartment = GameObject.Find("ApartmentBackground/Bedroom_1_NoDoor_0");
        GameObject floor = GameObject.Find("Floor");
        GameObject leftWall = GameObject.Find("LeftWall");
        GameObject rightWall = GameObject.Find("RightWall");
        GameObject camera = GameObject.Find("Main Camera");
        
        if (jovan == null || apartment == null || floor == null)
        {
            Debug.LogError("Could not find required objects!");
            return;
        }
        
        // Get apartment bounds for reference
        Renderer apartmentRenderer = apartment.GetComponent<Renderer>();
        Bounds apartmentBounds = apartmentRenderer.bounds;
        
        Debug.Log($"Jovan position: {jovan.transform.position}");
        Debug.Log($"Apartment bounds: {apartmentBounds}");
        
        // Position floor exactly at the bottom of the apartment image
        float floorY = apartmentBounds.min.y - 0.1f; // Slightly below the visual floor
        floor.transform.position = new Vector3(apartmentBounds.center.x, floorY, 0);
        
        // Ensure floor collider covers the apartment width
        BoxCollider2D floorCollider = floor.GetComponent<BoxCollider2D>();
        if (floorCollider != null)
        {
            floorCollider.size = new Vector2(apartmentBounds.size.x, 1f);
        }
        
        // Position walls at apartment edges
        if (leftWall != null)
        {
            leftWall.transform.position = new Vector3(apartmentBounds.min.x - 0.5f, apartmentBounds.center.y, 0);
            BoxCollider2D leftCollider = leftWall.GetComponent<BoxCollider2D>();
            if (leftCollider != null)
            {
                leftCollider.size = new Vector2(1f, apartmentBounds.size.y);
            }
        }
        
        if (rightWall != null)
        {
            rightWall.transform.position = new Vector3(apartmentBounds.max.x + 0.5f, apartmentBounds.center.y, 0);
            BoxCollider2D rightCollider = rightWall.GetComponent<BoxCollider2D>();
            if (rightCollider != null)
            {
                rightCollider.size = new Vector2(1f, apartmentBounds.size.y);
            }
        }
        
        // Position camera to show the apartment
        if (camera != null)
        {
            camera.transform.position = new Vector3(apartmentBounds.center.x, apartmentBounds.center.y, -10f);
            
            // Adjust camera size to fit apartment
            Camera cam = camera.GetComponent<Camera>();
            if (cam != null && cam.orthographic)
            {
                float apartmentHeight = apartmentBounds.size.y;
                cam.orthographicSize = apartmentHeight * 0.6f; // Show apartment with some padding
            }
        }
        
        // If Jovan is positioned correctly by you, ensure he's above the floor
        float jovenY = jovan.transform.position.y;
        if (jovenY < floorY + 1f) // If Jovan is too close to or below floor
        {
            jovan.transform.position = new Vector3(jovan.transform.position.x, floorY + 1.5f, jovan.transform.position.z);
            Debug.Log($"Adjusted Jovan position to: {jovan.transform.position}");
        }
        
        Debug.Log("Level setup locked and optimized!");
        Debug.Log($"Floor at: {floor.transform.position}");
        Debug.Log($"Jovan at: {jovan.transform.position}");
        Debug.Log($"Camera at: {camera.transform.position}");
    }
}