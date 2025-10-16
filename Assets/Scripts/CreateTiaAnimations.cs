using UnityEngine;
using UnityEditor;
using System.Linq;

public static class CreateTiaAnimations
{
    public static void Execute()
    {
        #if UNITY_EDITOR
        // Load all sprites from the sprite sheet
        string spritePath = "Assets/Creatives/SpriteSheets/Tia_WalkingSprite_Upscale.png";
        Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath(spritePath);
        Sprite[] sprites = allAssets.OfType<Sprite>().ToArray();
        
        if (sprites.Length < 14)
        {
            Debug.LogError("Not enough sprites found. Expected 14, found: " + sprites.Length);
            return;
        }
        
        // Sort sprites by name to ensure correct order
        System.Array.Sort(sprites, (a, b) => a.name.CompareTo(b.name));
        
        // Create Idle Animation (frame 0 only)
        AnimationClip idleClip = new AnimationClip();
        idleClip.name = "TiaIdle";
        idleClip.frameRate = 12f;
        
        // Create keyframes for idle (just frame 0)
        ObjectReferenceKeyframe[] idleKeyframes = new ObjectReferenceKeyframe[1];
        idleKeyframes[0] = new ObjectReferenceKeyframe();
        idleKeyframes[0].time = 0f;
        idleKeyframes[0].value = sprites[0]; // Frame 0
        
        // Create curve for sprite property
        EditorCurveBinding spriteBinding = new EditorCurveBinding();
        spriteBinding.type = typeof(SpriteRenderer);
        spriteBinding.path = "";
        spriteBinding.propertyName = "m_Sprite";
        
        AnimationUtility.SetObjectReferenceCurve(idleClip, spriteBinding, idleKeyframes);
        
        // Save idle animation
        AssetDatabase.CreateAsset(idleClip, "Assets/Animations/TiaIdle.anim");
        
        // Create Walk Animation (frames 1-13)
        AnimationClip walkClip = new AnimationClip();
        walkClip.name = "TiaWalk";
        walkClip.frameRate = 12f;
        walkClip.wrapMode = WrapMode.Loop;
        
        // Create keyframes for walk cycle (frames 1-13)
        ObjectReferenceKeyframe[] walkKeyframes = new ObjectReferenceKeyframe[13];
        for (int i = 0; i < 13; i++)
        {
            walkKeyframes[i] = new ObjectReferenceKeyframe();
            walkKeyframes[i].time = i / 12f; // 12 fps
            walkKeyframes[i].value = sprites[i + 1]; // Frames 1-13
        }
        
        AnimationUtility.SetObjectReferenceCurve(walkClip, spriteBinding, walkKeyframes);
        
        // Save walk animation
        AssetDatabase.CreateAsset(walkClip, "Assets/Animations/TiaWalk.anim");
        
        AssetDatabase.SaveAssets();
        Debug.Log("Created TiaIdle and TiaWalk animations");
        #endif
    }
}