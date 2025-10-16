using UnityEngine;
using UnityEditor;
using System.Linq;

public static class SetupTiaAnimationsSimple
{
    public static void Execute()
    {
        #if UNITY_EDITOR
        // Load the sprite sheet
        string spritePath = "Assets/Creatives/SpriteSheets/Tia_WalkingSprite_Upscale.png";
        
        // Load all assets from the sprite sheet path
        Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath(spritePath);
        Sprite[] sprites = allAssets.OfType<Sprite>().ToArray();
        
        Debug.Log($"Found {sprites.Length} sprites in {spritePath}");
        Debug.Log($"Total assets: {allAssets.Length}");
        
        if (sprites.Length == 0)
        {
            // If no sprites found, the sheet might not be sliced yet
            // Let's just use the main texture as a single sprite for now
            Sprite mainSprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (mainSprite != null)
            {
                sprites = new Sprite[] { mainSprite };
                Debug.Log("Using main texture as single sprite");
            }
            else
            {
                Debug.LogError("Could not load any sprites from the sprite sheet");
                return;
            }
        }
        
        // Sort sprites by name to ensure correct order
        System.Array.Sort(sprites, (a, b) => a.name.CompareTo(b.name));
        
        // Set Player2_Tia's sprite to the first frame
        GameObject player2 = GameObject.Find("Player2_Tia");
        if (player2 != null)
        {
            SpriteRenderer spriteRenderer = player2.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = sprites[0];
                Debug.Log($"Set Player2_Tia sprite to: {sprites[0].name}");
            }
        }
        
        // Create simple animations
        CreateSimpleIdleAnimation(sprites[0]);
        
        // If we have multiple sprites, create a walk animation
        if (sprites.Length > 1)
        {
            // Use all available sprites for walk animation
            CreateSimpleWalkAnimation(sprites);
        }
        else
        {
            // Create a simple walk animation with just the one sprite
            CreateSimpleWalkAnimation(new Sprite[] { sprites[0] });
        }
        
        Debug.Log("Tia animations setup complete!");
        #endif
    }
    
    #if UNITY_EDITOR
    private static void CreateSimpleIdleAnimation(Sprite idleSprite)
    {
        AnimationClip idleClip = new AnimationClip();
        idleClip.name = "TiaIdle";
        idleClip.frameRate = 12f;
        idleClip.wrapMode = WrapMode.Loop;
        
        // Create keyframes for idle
        ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[1];
        keyframes[0] = new ObjectReferenceKeyframe();
        keyframes[0].time = 0f;
        keyframes[0].value = idleSprite;
        
        // Create curve for sprite property
        EditorCurveBinding spriteBinding = new EditorCurveBinding();
        spriteBinding.type = typeof(SpriteRenderer);
        spriteBinding.path = "";
        spriteBinding.propertyName = "m_Sprite";
        
        AnimationUtility.SetObjectReferenceCurve(idleClip, spriteBinding, keyframes);
        
        // Save animation
        string animPath = "Assets/Animations/TiaIdle.anim";
        if (AssetDatabase.LoadAssetAtPath<AnimationClip>(animPath) != null)
        {
            AssetDatabase.DeleteAsset(animPath);
        }
        AssetDatabase.CreateAsset(idleClip, animPath);
        
        Debug.Log("Created TiaIdle animation");
    }
    
    private static void CreateSimpleWalkAnimation(Sprite[] walkSprites)
    {
        AnimationClip walkClip = new AnimationClip();
        walkClip.name = "TiaWalk";
        walkClip.frameRate = 8f; // Slower for better visibility
        walkClip.wrapMode = WrapMode.Loop;
        
        // Create keyframes for walk
        ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[walkSprites.Length];
        for (int i = 0; i < walkSprites.Length; i++)
        {
            keyframes[i] = new ObjectReferenceKeyframe();
            keyframes[i].time = i / 8f; // 8 fps
            keyframes[i].value = walkSprites[i];
        }
        
        // Create curve for sprite property
        EditorCurveBinding spriteBinding = new EditorCurveBinding();
        spriteBinding.type = typeof(SpriteRenderer);
        spriteBinding.path = "";
        spriteBinding.propertyName = "m_Sprite";
        
        AnimationUtility.SetObjectReferenceCurve(walkClip, spriteBinding, keyframes);
        
        // Save animation
        string animPath = "Assets/Animations/TiaWalk.anim";
        if (AssetDatabase.LoadAssetAtPath<AnimationClip>(animPath) != null)
        {
            AssetDatabase.DeleteAsset(animPath);
        }
        AssetDatabase.CreateAsset(walkClip, animPath);
        
        Debug.Log($"Created TiaWalk animation with {walkSprites.Length} frames");
    }
    #endif
}