using UnityEngine;
using MoreMountains.CorgiEngine;

public class AnimationFixer : MonoBehaviour
{
    void Start()
    {
        // Find Tia player
        GameObject tia = GameObject.Find("Player2_Tia");
        if (tia != null)
        {
            // Get the Character component
            Character character = tia.GetComponent<Character>();
            if (character != null)
            {
                // Find the Model child
                Transform model = tia.transform.Find("Model");
                if (model != null)
                {
                    // Get the Animator from Model
                    Animator animator = model.GetComponent<Animator>();
                    if (animator != null)
                    {
                        // Set this as the Character's animator
                        character.CharacterAnimator = animator;
                        Debug.Log("Successfully linked Tia's animator!");
                        
                        // Load and assign the controller if needed
                        if (animator.runtimeAnimatorController == null)
                        {
                            animator.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animations/TiaAnimController");
                            Debug.Log("Assigned TiaAnimController!");
                        }
                    }
                    
                    // Set up the sprite renderer
                    SpriteRenderer sr = model.GetComponent<SpriteRenderer>();
                    if (sr != null && sr.sprite == null)
                    {
                        // Load the first frame as idle sprite
                        Sprite[] sprites = Resources.LoadAll<Sprite>("Creatives/SpriteSheets/Tia_WalkingSprite_Upscale");
                        if (sprites.Length > 0)
                        {
                            sr.sprite = sprites[0]; // First frame as idle
                            Debug.Log("Set Tia sprite!");
                        }
                    }
                }
            }
        }
        
        // Do the same for Jovan if needed
        GameObject jovan = GameObject.Find("Player1_Jovan");
        if (jovan != null)
        {
            // Similar setup for Jovan...
        }
    }
}
