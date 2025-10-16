using UnityEngine;
using UnityEditor;
using System.Linq;

public static class SetupTiaSpriteSheetAndAnimations
{
    public static void Execute()
    {
        #if UNITY_EDITOR
        string spritePath = "Assets/Creatives/SpriteSheets/Tia_WalkingSprite_Upscale.png";
        
        // Configure the sprite sheet
        TextureImporter importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError("Could not find sprite at: " + spritePath);
            return;
        }
        
        // Set up sprite import settings
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.filterMode = FilterMode.Point; // For pixel art
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        
        // Get texture dimensions
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(spritePath);
        if (texture == null)
        {
            Debug.LogError("Could not load texture");
            return;
        }
        
        // Calculate sprite dimensions (assuming 14 frames in a row)
        int frameCount = 14;
        int spriteWidth = texture.width / frameCount;
        int spriteHeight = texture.height;
        
        Debug.Log($"Texture size: {texture.width}x{texture.height}");
        Debug.Log($"Each sprite: {spriteWidth}x{spriteHeight}");
        
        // Create sprite metadata for slicing
        SpriteMetaData[] spritesheet = new SpriteMetaData[frameCount];
        for (int i = 0; i < frameCount; i++)
        {
            SpriteMetaData smd = new SpriteMetaData();
            smd.name = $"Tia_WalkingSprite_Upscale_{i}";
            smd.rect = new Rect(i * spriteWidth, 0, spriteWidth, spriteHeight);
            smd.pivot = new Vector2(0.5f, 0.5f); // Center pivot
            spritesheet[i] = smd;
        }
        
        importer.spritesheet = spritesheet;
        
        // Apply import settings
        AssetDatabase.ImportAsset(spritePath, ImportAssetOptions.ForceUpdate);
        AssetDatabase.Refresh();
        
        Debug.Log($"Sprite sheet configured with {frameCount} frames");
        
        // Wait a frame for import to complete, then set up animations
        UnityEditor.EditorApplication.delayCall += SetupAnimations;
        #endif
    }
    
    #if UNITY_EDITOR
    private static void SetupAnimations()
    {
        string spritePath = "Assets/Creatives/SpriteSheets/Tia_WalkingSprite_Upscale.png";
        
        // Load all sprites from the sprite sheet
        Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath(spritePath);
        Sprite[] sprites = allAssets.OfType<Sprite>().ToArray();
        
        if (sprites.Length < 14)
        {
            Debug.LogError($"Not enough sprites found. Expected 14, found: {sprites.Length}");
            return;
        }
        
        // Sort sprites by name to ensure correct order
        System.Array.Sort(sprites, (a, b) => a.name.CompareTo(b.name));
        
        Debug.Log($"Found {sprites.Length} sprites");
        for (int i = 0; i < sprites.Length; i++)
        {
            Debug.Log($"Sprite {i}: {sprites[i].name}");
        }
        
        // Set Player2_Tia's default sprite to frame 0 (idle frame)
        GameObject player2 = GameObject.Find("Player2_Tia");
        if (player2 != null)
        {
            SpriteRenderer spriteRenderer = player2.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = sprites[0]; // Frame 0 as default/idle
                Debug.Log("Set Player2_Tia default sprite to frame 0");
            }
        }
        
        // Create Idle Animation (frame 0 only)
        CreateIdleAnimation(sprites[0]);
        
        // Create Walk Animation (frames 1-13, but we'll use the best ones)
        // Let's use frames 1-8 for a smoother walk cycle
        Sprite[] walkSprites = new Sprite[8];
        for (int i = 0; i < 8; i++)
        {
            walkSprites[i] = sprites[i + 1]; // Frames 1-8
        }
        CreateWalkAnimation(walkSprites);
        
        Debug.Log("Animations created successfully!");
    }
    
    private static void CreateIdleAnimation(Sprite idleSprite)
    {
        AnimationClip idleClip = new AnimationClip();
        idleClip.name = "TiaIdle";
        idleClip.frameRate = 12f;
        
        // Create keyframes for idle (just frame 0)
        ObjectReferenceKeyframe[] idleKeyframes = new ObjectReferenceKeyframe[1];
        idleKeyframes[0] = new ObjectReferenceKeyframe();
        idleKeyframes[0].time = 0f;
        idleKeyframes[0].value = idleSprite;
        
        // Create curve for sprite property
        EditorCurveBinding spriteBinding = new EditorCurveBinding();
        spriteBinding.type = typeof(SpriteRenderer);
        spriteBinding.path = "";
        spriteBinding.propertyName = "m_Sprite";
        
        AnimationUtility.SetObjectReferenceCurve(idleClip, spriteBinding, idleKeyframes);
        
        // Save idle animation (overwrite existing)
        string idlePath = "Assets/Animations/TiaIdle.anim";
        AssetDatabase.DeleteAsset(idlePath);
        AssetDatabase.CreateAsset(idleClip, idlePath);
        
        Debug.Log("Created TiaIdle animation with frame 0");
    }
    
    private static void CreateWalkAnimation(Sprite[] walkSprites)
    {
        AnimationClip walkClip = new AnimationClip();
        walkClip.name = "TiaWalk";
        walkClip.frameRate = 12f;
        walkClip.wrapMode = WrapMode.Loop;
        
        // Create keyframes for walk cycle
        ObjectReferenceKeyframe[] walkKeyframes = new ObjectReferenceKeyframe[walkSprites.Length];
        for (int i = 0; i < walkSprites.Length; i++)
        {
            walkKeyframes[i] = new ObjectReferenceKeyframe();
            walkKeyframes[i].time = i / 12f; // 12 fps
            walkKeyframes[i].value = walkSprites[i];
        }
        
        // Create curve for sprite property
        EditorCurveBinding spriteBinding = new EditorCurveBinding();
        spriteBinding.type = typeof(SpriteRenderer);
        spriteBinding.path = "";
        spriteBinding.propertyName = "m_Sprite";
        
        AnimationUtility.SetObjectReferenceCurve(walkClip, spriteBinding, walkKeyframes);
        
        // Save walk animation (overwrite existing)
        string walkPath = "Assets/Animations/TiaWalk.anim";
        AssetDatabase.DeleteAsset(walkPath);
        AssetDatabase.CreateAsset(walkClip, walkPath);
        
        Debug.Log($"Created TiaWalk animation with {walkSprites.Length} frames");
    }
    #endif
}