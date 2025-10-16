using UnityEngine;
using MoreMountains.CorgiEngine;
using System.Collections.Generic;

[System.Serializable]
public class LevelManagerSetup : MonoBehaviour
{
    [Header("Player Prefabs")]
    public Character[] playerPrefabs;
    
    [Header("Spawn Points")]
    public Transform initialSpawnPoint;
    
    void Start()
    {
        LevelManager levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null && playerPrefabs != null && playerPrefabs.Length > 0)
        {
            // Set the player prefabs
            levelManager.PlayerPrefabs = playerPrefabs;
            
            // Clear scene characters to force spawning from prefabs
            levelManager.SceneCharacters = new List<Character>();
            
            Debug.Log($"LevelManager configured with {playerPrefabs.Length} player prefabs");
        }
    }
}