using UnityEngine;
using UnityEditor;

public static class SliceTiaSpriteSheet
{
    public static void Execute()
    {
        #if UNITY_EDITOR
        string spritePath = "Assets/Creatives/SpriteSheets/Tia_WalkingSprite_Upscale.png";
        
        // Get the texture importer
        TextureImporter importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError("Could not find sprite at: " + spritePath);
            return;
        }
        
        // Configure sprite settings
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.filterMode = FilterMode.Point; // For pixel art
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        
        // Get texture to calculate sprite size
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(spritePath);
        if (texture == null)
        {
            Debug.LogError("Could not load texture");
            return;
        }
        
        Debug.Log($"Texture dimensions: {texture.width} x {texture.height}");
        
        // Calculate sprite size (14 columns, 1 row)
        int frameCount = 14;
        int spriteWidth = texture.width / frameCount;
        int spriteHeight = texture.height;
        
        Debug.Log($"Each sprite will be: {spriteWidth} x {spriteHeight}");
        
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
        
        // Apply changes
        AssetDatabase.ImportAsset(spritePath, ImportAssetOptions.ForceUpdate);
        AssetDatabase.Refresh();
        
        Debug.Log($"Sprite sheet sliced into {frameCount} frames");
        #endif
    }
}