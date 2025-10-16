using UnityEngine;
using MoreMountains.CorgiEngine;

public class CharacterSpecificTrigger : MonoBehaviour
{
    [Header("Character Restriction")]
    public string allowedPlayerID = "Player2"; // Mira is Player2
    public bool showHintForWrongPlayer = true;
    
    private DialogueZone dialogueZone;
    
    void Start()
    {
        dialogueZone = GetComponent<DialogueZone>();
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        
        Character character = other.GetComponent<Character>();
        if (character == null) return;
        
        if (character.PlayerID != allowedPlayerID)
        {
            // Wrong player - disable interaction temporarily
            if (dialogueZone != null && showHintForWrongPlayer)
            {
                Debug.Log($"[{character.PlayerID}] I should let Mira look at this. She's better with details.");
            }
            if (dialogueZone != null)
            {
                dialogueZone.enabled = false;
            }
        }
        else
        {
            // Right player - enable interaction
            if (dialogueZone != null)
            {
                dialogueZone.enabled = true;
            }
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        // Re-enable for next approach
        if (dialogueZone != null)
        {
            dialogueZone.enabled = true;
        }
    }
}
