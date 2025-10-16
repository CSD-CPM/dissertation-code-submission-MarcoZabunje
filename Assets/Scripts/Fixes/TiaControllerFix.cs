using UnityEngine;
using MoreMountains.CorgiEngine;
using System.Collections;

/// <summary>
/// Emergency fix script to properly connect Tia's Character component to her Model
/// Run this once in Play mode to fix the references
/// </summary>
public class TiaControllerFix : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(FixTiaReferences());
    }
    
    IEnumerator FixTiaReferences()
    {
        // Wait a frame to ensure everything is initialized
        yield return null;
        
        GameObject tia = GameObject.Find("Player2_Tia");
        if (tia == null)
        {
            Debug.LogError("Can't find Player2_Tia!");
            yield break;
        }
        
        Character character = tia.GetComponent<Character>();
        if (character == null)
        {
            Debug.LogError("No Character component on Tia!");
            yield break;
        }
        
        // Find the Model child
        Transform modelTransform = tia.transform.Find("Model");
        if (modelTransform == null)
        {
            Debug.LogError("No Model child found!");
            yield break;
        }
        
        // Get the Animator from Model
        Animator animator = modelTransform.GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("No Animator on Model!");
            yield break;
        }
        
        // NOW FIX THE REFERENCES
        character.CharacterModel = modelTransform.gameObject;
        character.CharacterAnimator = animator;
        character.CanFlip = true;
        character.FlipModelOnDirectionChange = true;
        
        Debug.Log("✅ Fixed Tia's Character references!");
        Debug.Log("- CharacterModel: " + character.CharacterModel.name);
        Debug.Log("- CharacterAnimator: " + (character.CharacterAnimator != null ? "Connected" : "NULL"));
        Debug.Log("- CanFlip: " + character.CanFlip);
        
        // Also ensure the sprite is properly sliced
        SpriteRenderer sr = modelTransform.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            // Check if we need to assign a sliced sprite
            if (sr.sprite.name == "Tia_WalkingSprite_Upscale")
            {
                Debug.LogWarning("⚠️ Sprite sheet is not sliced! You need to:");
                Debug.LogWarning("1. Select 'Tia_WalkingSprite_Upscale' in Project");
                Debug.LogWarning("2. In Inspector, set Sprite Mode to 'Multiple'");
                Debug.LogWarning("3. Click 'Sprite Editor'");
                Debug.LogWarning("4. Slice by Grid Size: 4x4");
                Debug.LogWarning("5. Apply and close");
            }
        }
    }
}
