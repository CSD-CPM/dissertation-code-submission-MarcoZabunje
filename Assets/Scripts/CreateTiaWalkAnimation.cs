using UnityEngine;
using UnityEditor;

public static class CreateTiaWalkAnimation
{
    public static void Execute()
    {
        // For now, let's create a simple walk animation using the current sprite
        // This will at least make the animation system work
        
        GameObject player2 = GameObject.Find("Player2_Tia");
        if (player2 == null)
        {
            Debug.LogError("Player2_Tia not found!");
            return;
        }
        
        SpriteRenderer spriteRenderer = player2.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer not found!");
            return;
        }
        
        Sprite currentSprite = spriteRenderer.sprite;
        if (currentSprite == null)
        {
            Debug.LogError("No sprite assigned to Player2_Tia!");
            return;
        }
        
        Debug.Log($"Creating animations using sprite: {currentSprite.name}");
        
        #if UNITY_EDITOR
        // Create Idle Animation
        AnimationClip idleClip = new AnimationClip();
        idleClip.name = "TiaIdle";
        idleClip.frameRate = 12f;
        idleClip.wrapMode = WrapMode.Loop;
        
        ObjectReferenceKeyframe[] idleKeyframes = new ObjectReferenceKeyframe[1];
        idleKeyframes[0] = new ObjectReferenceKeyframe();
        idleKeyframes[0].time = 0f;
        idleKeyframes[0].value = currentSprite;
        
        EditorCurveBinding spriteBinding = new EditorCurveBinding();
        spriteBinding.type = typeof(SpriteRenderer);
        spriteBinding.path = "";
        spriteBinding.propertyName = "m_Sprite";
        
        AnimationUtility.SetObjectReferenceCurve(idleClip, spriteBinding, idleKeyframes);
        
        // Save idle animation
        string idlePath = "Assets/Animations/TiaIdle.anim";
        if (AssetDatabase.LoadAssetAtPath<AnimationClip>(idlePath) != null)
        {
            AssetDatabase.DeleteAsset(idlePath);
        }
        AssetDatabase.CreateAsset(idleClip, idlePath);
        
        // Create Walk Animation (simple version with current sprite)
        AnimationClip walkClip = new AnimationClip();
        walkClip.name = "TiaWalk";
        walkClip.frameRate = 8f;
        walkClip.wrapMode = WrapMode.Loop;
        
        // Create a simple 2-frame animation for now (sprite on/off effect)
        ObjectReferenceKeyframe[] walkKeyframes = new ObjectReferenceKeyframe[2];
        walkKeyframes[0] = new ObjectReferenceKeyframe();
        walkKeyframes[0].time = 0f;
        walkKeyframes[0].value = currentSprite;
        
        walkKeyframes[1] = new ObjectReferenceKeyframe();
        walkKeyframes[1].time = 0.25f;
        walkKeyframes[1].value = currentSprite;
        
        AnimationUtility.SetObjectReferenceCurve(walkClip, spriteBinding, walkKeyframes);
        
        // Save walk animation
        string walkPath = "Assets/Animations/TiaWalk.anim";
        if (AssetDatabase.LoadAssetAtPath<AnimationClip>(walkPath) != null)
        {
            AssetDatabase.DeleteAsset(walkPath);
        }
        AssetDatabase.CreateAsset(walkClip, walkPath);
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("✅ Created TiaIdle and TiaWalk animations!");
        Debug.Log("The animations are now ready to work with the Corgi Engine animator system.");
        #endif
    }
}