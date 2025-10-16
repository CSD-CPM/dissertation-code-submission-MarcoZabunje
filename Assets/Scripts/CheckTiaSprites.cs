using UnityEngine;
using UnityEditor;
using System.Linq;

public static class CheckTiaSprites
{
    public static void Execute()
    {
        #if UNITY_EDITOR
        string spritePath = "Assets/Creatives/SpriteSheets/Tia_WalkingSprite_Upscale.png";
        
        // Load all assets from the sprite sheet
        Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath(spritePath);
        Sprite[] sprites = allAssets.OfType<Sprite>().ToArray();
        
        Debug.Log($"=== TIA SPRITE SHEET ANALYSIS ===");
        Debug.Log($"File: {spritePath}");
        Debug.Log($"Total assets found: {allAssets.Length}");
        Debug.Log($"Sprites found: {sprites.Length}");
        
        if (sprites.Length > 0)
        {
            Debug.Log("Available sprites:");
            for (int i = 0; i < sprites.Length; i++)
            {
                Debug.Log($"  [{i}] {sprites[i].name}");
            }
        }
        else
        {
            Debug.Log("No individual sprites found - the sprite sheet may not be sliced yet.");
            Debug.Log("All assets in the file:");
            for (int i = 0; i < allAssets.Length; i++)
            {
                Debug.Log($"  [{i}] {allAssets[i].name} (Type: {allAssets[i].GetType().Name})");
            }
        }
        #endif
    }
}