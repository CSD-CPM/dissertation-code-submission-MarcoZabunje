using UnityEngine;
using MoreMountains.CorgiEngine;

public static class SetColliderBounds
{
    public static void Execute()
    {
        LevelManager levelManager = Object.FindObjectOfType<LevelManager>();
        if (levelManager == null)
        {
            Debug.LogError("LevelManager not found!");
            return;
        }
        
        // Find the background image to match its size
        GameObject background = GameObject.Find("Bedroom_1_NoDoor_0");
        if (background != null)
        {
            Renderer bgRenderer = background.GetComponent<Renderer>();
            if (bgRenderer != null)
            {
                Bounds bgBounds = bgRenderer.bounds;
                levelManager.LevelBounds = bgBounds;
                Debug.Log($"Level bounds set to match background: {levelManager.LevelBounds}");
                return;
            }
        }
        
        // Fallback: Set larger bounds manually
        levelManager.LevelBounds = new Bounds(
            new Vector3(0, 0, 0),    // Center
            new Vector3(30, 20, 1)   // Size (width, height, depth)
        );
        
        Debug.Log($"Level bounds set to: {levelManager.LevelBounds}");
    }
}