using UnityEngine;
using MoreMountains.CorgiEngine;

public static class SetLevelBounds
{
    public static void Execute()
    {
        LevelManager levelManager = Object.FindObjectOfType<LevelManager>();
        if (levelManager == null)
        {
            Debug.LogError("LevelManager not found!");
            return;
        }
        
        // Set custom level bounds
        // These coordinates define the playable area
        levelManager.LevelBounds = new Bounds(
            new Vector3(0, 0, 0),  // Center of the bounds
            new Vector3(20, 10, 1) // Size of the bounds (width, height, depth)
        );
        
        Debug.Log($"Level bounds set to: {levelManager.LevelBounds}");
        Debug.Log($"Min: {levelManager.LevelBounds.min}");
        Debug.Log($"Max: {levelManager.LevelBounds.max}");
    }
}