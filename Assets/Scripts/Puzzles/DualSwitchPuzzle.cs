using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Simple dual-switch puzzle that requires both players to activate switches simultaneously
/// Perfect for demonstrating cooperation mechanics in your dissertation
/// </summary>
public class DualSwitchPuzzle : MonoBehaviour
{
    [Header("Puzzle Setup")]
    public GameObject doorToOpen;
    public float doorOpenSpeed = 2f;
    public Vector3 doorOpenOffset = new Vector3(0, 3, 0);
    
    [Header("Visual Feedback")]
    public Color inactiveColor = Color.red;
    public Color activeColor = Color.green;
    public GameObject connectionLine; // Optional line renderer between switches
    
    [Header("Switches")]
    public List<PuzzleSwitch> switches = new List<PuzzleSwitch>();
    
    private Vector3 doorClosedPosition;
    private Vector3 doorOpenPosition;
    private bool puzzleSolved = false;
    
    [System.Serializable]
    public class PuzzleSwitch
    {
        public GameObject switchObject;
        public bool isActivated = false;
        public string requiredPlayerID = ""; // Empty means any player can activate
        [HideInInspector] public SpriteRenderer spriteRenderer;
    }
    
    void Start()
    {
        if (doorToOpen != null)
        {
            doorClosedPosition = doorToOpen.transform.position;
            doorOpenPosition = doorClosedPosition + doorOpenOffset;
        }
        
        // Initialize switch renderers
        foreach (var puzzleSwitch in switches)
        {
            if (puzzleSwitch.switchObject != null)
            {
                puzzleSwitch.spriteRenderer = puzzleSwitch.switchObject.GetComponent<SpriteRenderer>();
                if (puzzleSwitch.spriteRenderer != null)
                {
                    puzzleSwitch.spriteRenderer.color = inactiveColor;
                }
            }
        }
        
        UpdateConnectionLine();
    }
    
    void Update()
    {
        if (!puzzleSolved && AllSwitchesActivated())
        {
            puzzleSolved = true;
            OpenDoor();
        }
        else if (puzzleSolved && !AllSwitchesActivated())
        {
            puzzleSolved = false;
            CloseDoor();
        }
        
        // Smoothly move door
        if (doorToOpen != null)
        {
            Vector3 targetPos = puzzleSolved ? doorOpenPosition : doorClosedPosition;
            doorToOpen.transform.position = Vector3.Lerp(
                doorToOpen.transform.position, 
                targetPos, 
                doorOpenSpeed * Time.deltaTime
            );
        }
    }
    
    public void OnSwitchTriggerEnter(GameObject switchObj, GameObject player)
    {
        var character = player.GetComponent<MoreMountains.CorgiEngine.Character>();
        if (character == null) return;
        
        foreach (var puzzleSwitch in switches)
        {
            if (puzzleSwitch.switchObject == switchObj)
            {
                // Check if specific player is required
                if (!string.IsNullOrEmpty(puzzleSwitch.requiredPlayerID) && 
                    character.PlayerID != puzzleSwitch.requiredPlayerID)
                {
                    Debug.Log($"Switch requires {puzzleSwitch.requiredPlayerID}, but {character.PlayerID} tried to activate it");
                    return;
                }
                
                puzzleSwitch.isActivated = true;
                if (puzzleSwitch.spriteRenderer != null)
                {
                    puzzleSwitch.spriteRenderer.color = activeColor;
                }
                
                UpdateConnectionLine();
                Debug.Log($"Switch activated by {character.PlayerID}");
                break;
            }
        }
    }
    
    public void OnSwitchTriggerExit(GameObject switchObj, GameObject player)
    {
        foreach (var puzzleSwitch in switches)
        {
            if (puzzleSwitch.switchObject == switchObj)
            {
                puzzleSwitch.isActivated = false;
                if (puzzleSwitch.spriteRenderer != null)
                {
                    puzzleSwitch.spriteRenderer.color = inactiveColor;
                }
                
                UpdateConnectionLine();
                Debug.Log("Switch deactivated");
                break;
            }
        }
    }
    
    bool AllSwitchesActivated()
    {
        if (switches.Count == 0) return false;
        
        foreach (var puzzleSwitch in switches)
        {
            if (!puzzleSwitch.isActivated) return false;
        }
        return true;
    }
    
    void OpenDoor()
    {
        Debug.Log("Puzzle solved! Door opening...");
        // You can add sound effects or particle effects here
    }
    
    void CloseDoor()
    {
        Debug.Log("Puzzle reset. Door closing...");
    }
    
    void UpdateConnectionLine()
    {
        if (connectionLine != null)
        {
            // Show connection line only when all switches are active
            connectionLine.SetActive(AllSwitchesActivated());
        }
    }
}
