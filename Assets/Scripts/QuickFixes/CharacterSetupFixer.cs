using UnityEngine;
using MoreMountains.CorgiEngine;

[ExecuteInEditMode]
public class CharacterSetupFixer : MonoBehaviour
{
    [Header("Quick Fix Tool")]
    [Tooltip("Click to apply fixes to this character")]
    public bool applyFixes = false;
    
    [Header("References to Assign")]
    public Sprite defaultSprite;
    public RuntimeAnimatorController animatorController;
    
    void Update()
    {
        if (applyFixes)
        {
            applyFixes = false;
            ApplyCharacterFixes();
        }
    }
    
    void ApplyCharacterFixes()
    {
        // Get components
        var character = GetComponent<Character>();
        var spriteRenderer = GetComponent<SpriteRenderer>();
        var animator = GetComponent<Animator>();
        
        if (animator == null)
        {
            animator = gameObject.AddComponent<Animator>();
            Debug.Log("Added Animator component");
        }
        
        // Fix sprite
        if (spriteRenderer != null && defaultSprite != null)
        {
            spriteRenderer.sprite = defaultSprite;
            Debug.Log("Assigned sprite");
        }
        
        // Fix animator
        if (animator != null && animatorController != null)
        {
            animator.runtimeAnimatorController = animatorController;
            Debug.Log("Assigned animator controller");
        }
        
        // Fix Character references
        if (character != null)
        {
            character.CharacterAnimator = animator;
            character.CharacterModel = gameObject;
            character.CanFlip = true;
            character.FlipModelOnDirectionChange = true;
            Debug.Log("Fixed Character component references");
        }
        
        // Ensure proper sorting order
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = 10;
        }
        
        Debug.Log($"Character fixes applied to {gameObject.name}");
    }
}
