using UnityEngine;
using MoreMountains.CorgiEngine;
using UnityEditor;
using UnityEditor.Animations;

public static class FixTiaPlayerPrefabAnimation
{
    public static void Execute()
    {
        #if UNITY_EDITOR
        // Load the TiaPlayer prefab
        GameObject tiaPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Players/TiaPlayer.prefab");
        if (tiaPrefab == null)
        {
            Debug.LogError("TiaPlayer prefab not found!");
            return;
        }
        
        Debug.Log("Found TiaPlayer prefab");
        
        // Get the Character component on the root
        Character character = tiaPrefab.GetComponent<Character>();
        if (character == null)
        {
            Debug.LogError("Character component not found on TiaPlayer!");
            return;
        }
        
        Debug.Log("Found Character component");
        
        // Find the Model child object
        Transform modelTransform = tiaPrefab.transform.Find("Model");
        if (modelTransform == null)
        {
            Debug.LogError("Model child not found!");
            return;
        }
        
        Debug.Log("Found Model child");
        
        // Get the Animator component on the Model
        Animator animator = modelTransform.GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("Animator component not found on Model!");
            return;
        }
        
        Debug.Log("Found Animator on Model");
        
        // Set the TiaAnimController to the animator
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Animations/TiaAnimController.controller");
        if (controller != null)
        {
            animator.runtimeAnimatorController = controller;
            Debug.Log("✅ Assigned TiaAnimController to Model animator");
        }
        else
        {
            Debug.LogError("TiaAnimController not found!");
        }
        
        // Set the character animator reference
        character.CharacterAnimator = animator;
        character.UseDefaultMecanim = true;
        
        Debug.Log("✅ Connected Character component to Model animator");
        
        // Set the sprite on the SpriteRenderer
        Transform spriteRendererTransform = modelTransform.Find("SpriteRenderer");
        if (spriteRendererTransform != null)
        {
            SpriteRenderer spriteRenderer = spriteRendererTransform.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                // Set the sprite to the sprite sheet
                Sprite tiaSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Creatives/SpriteSheets/Tia_WalkingSprite_Upscale.png");
                if (tiaSprite != null)
                {
                    spriteRenderer.sprite = tiaSprite;
                    Debug.Log("✅ Set Tia sprite on SpriteRenderer");
                }
            }
        }
        
        // Mark the prefab as dirty to save changes
        EditorUtility.SetDirty(tiaPrefab);
        AssetDatabase.SaveAssets();
        
        Debug.Log("🎉 TiaPlayer prefab animation setup complete!");
        Debug.Log("The prefab should now animate when moving in the game.");
        #endif
    }
}