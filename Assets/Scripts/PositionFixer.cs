using UnityEngine;

public class PositionFixer : MonoBehaviour
{
    [ContextMenu("Fix Positions")]
    public void FixPositions()
    {
        // Find the apartment background to get the proper bounds
        GameObject apartmentBg = GameObject.Find("ApartmentBackground/Bedroom_1_NoDoor_0");
        if (apartmentBg == null)
        {
            Debug.LogError("Could not find apartment background!");
            return;
        }
        
        // Get the bounds of the apartment image
        Renderer bgRenderer = apartmentBg.GetComponent<Renderer>();
        if (bgRenderer == null)
        {
            Debug.LogError("Apartment background has no renderer!");
            return;
        }
        
        Bounds apartmentBounds = bgRenderer.bounds;
        Debug.Log($"Apartment bounds: {apartmentBounds}");
        
        // Position floor at the bottom of the apartment image
        GameObject floor = GameObject.Find("Floor");
        if (floor != null)
        {
            float floorY = apartmentBounds.min.y - 0.5f; // Slightly below the image
            floor.transform.position = new Vector3(apartmentBounds.center.x, floorY, 0);
            Debug.Log($"Floor positioned at: {floor.transform.position}");
        }
        
        // Position player above the floor
        GameObject player = GameObject.Find("JovanPlayer");
        if (player != null)
        {
            float playerY = apartmentBounds.min.y + 1.5f; // Above the floor
            player.transform.position = new Vector3(apartmentBounds.center.x, playerY, 0);
            Debug.Log($"Player positioned at: {player.transform.position}");
        }
        
        // Position walls at the sides
        GameObject leftWall = GameObject.Find("LeftWall");
        if (leftWall != null)
        {
            leftWall.transform.position = new Vector3(apartmentBounds.min.x - 0.5f, apartmentBounds.center.y, 0);
            Debug.Log($"Left wall positioned at: {leftWall.transform.position}");
        }
        
        GameObject rightWall = GameObject.Find("RightWall");
        if (rightWall != null)
        {
            rightWall.transform.position = new Vector3(apartmentBounds.max.x + 0.5f, apartmentBounds.center.y, 0);
            Debug.Log($"Right wall positioned at: {rightWall.transform.position}");
        }
        
        Debug.Log("Position fixing complete!");
    }
}