using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class Level2Setup : MonoBehaviour
{
    [Header("Objects to Copy from Level 1")]
    public List<string> objectsToCopy = new List<string>()
    {
        "InputManager",
        "InputManager_Player2",
        "LevelManager",
        "Player1_Jovan",
        "Player2_Tia",
        "RegularCamera",
        "GameManager"
    };
    
    [Header("Living Room Setup")]
    public Vector3 player1StartPosition = new Vector3(-3, 0, 0);
    public Vector3 player2StartPosition = new Vector3(3, 0, 0);
    
    void Start()
    {
        Debug.Log("Level 2: Living Room Scene Initialized");
        
        // Position players at start
        GameObject player1 = GameObject.Find("Player1_Jovan");
        GameObject player2 = GameObject.Find("Player2_Tia");
        
        if (player1) player1.transform.position = player1StartPosition;
        if (player2) player2.transform.position = player2StartPosition;
    }
}
