using UnityEngine;

public static class CameraFixer
{
    public static void Execute()
    {
        GameObject camera = GameObject.Find("Main Camera");
        GameObject apartment = GameObject.Find("ApartmentBackground/Bedroom_1_NoDoor_0");
        GameObject jovan = GameObject.Find("JovanPlayer");
        
        if (camera == null)
        {
            Debug.LogError("Camera not found!");
            return;
        }
        
        if (apartment == null)
        {
            Debug.LogError("Apartment not found!");
            return;
        }
        
        // Get apartment bounds
        Renderer apartmentRenderer = apartment.GetComponent<Renderer>();
        Bounds apartmentBounds = apartmentRenderer.bounds;
        
        Debug.Log($"Apartment bounds: {apartmentBounds}");
        Debug.Log($"Jovan position: {(jovan != null ? jovan.transform.position.ToString() : "Not found")}");
        
        // Position camera to show the apartment
        Vector3 cameraPos = new Vector3(apartmentBounds.center.x, apartmentBounds.center.y, -10f);
        camera.transform.position = cameraPos;
        
        Debug.Log($"Camera positioned at: {camera.transform.position}");
        
        // Adjust camera size to fit the apartment
        Camera cam = camera.GetComponent<Camera>();
        if (cam != null && cam.orthographic)
        {
            float apartmentHeight = apartmentBounds.size.y;
            cam.orthographicSize = apartmentHeight * 0.6f; // Show apartment with padding
            Debug.Log($"Camera orthographic size set to: {cam.orthographicSize}");
        }
        
        Debug.Log("Camera fixed!");
    }
}