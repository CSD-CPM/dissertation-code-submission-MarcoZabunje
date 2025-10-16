using UnityEngine;
using MoreMountains.CorgiEngine;

public static class CoopLevelSetup
{
    public static void Execute()
    {
        // Find the LevelManager
        GameObject levelManagerGO = GameObject.Find("LevelManager");
        if (levelManagerGO == null)
        {
            Debug.LogError("LevelManager not found!");
            return;
        }
        
        LevelManager levelManager = levelManagerGO.GetComponent<LevelManager>();
        if (levelManager == null)
        {
            Debug.LogError("LevelManager component not found!");
            return;
        }
        
        // Load the player prefabs
        GameObject jovanPrefab = Resources.Load<GameObject>("Assets/Prefabs/Players/JovanPlayer");
        GameObject tiaPrefab = Resources.Load<GameObject>("Assets/Prefabs/Players/TiaPlayer");
        
        if (jovanPrefab == null)
        {
            Debug.LogError("JovanPlayer prefab not found!");
            return;
        }
        
        if (tiaPrefab == null)
        {
            Debug.LogError("TiaPlayer prefab not found!");
            return;
        }
        
        // Set up the player prefabs array
        levelManager.PlayerPrefabs = new Character[] { 
            jovanPrefab.GetComponent<Character>(), 
            tiaPrefab.GetComponent<Character>() 
        };
        
        // Set up scene characters (empty for auto-spawn)
        levelManager.SceneCharacters = new System.Collections.Generic.List<Character> { null, null };
        
        Debug.Log("LevelManager configured for co-op play!");
        Debug.Log($"Player prefabs count: {levelManager.PlayerPrefabs.Length}");
    }
}