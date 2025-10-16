using UnityEngine;
using System.Linq;

public static class ConfigureTiaSprites
{
    public static void Execute()
    {
        // First, let's just set the Player2_Tia sprite to the first frame of the sprite sheet
        GameObject player2 = GameObject.Find("Player2_Tia");
        if (player2 == null)
        {
            Debug.LogError("Player2_Tia not found!");
            return;
        }
        
        SpriteRenderer spriteRenderer = player2.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer not found on Player2_Tia!");
            return;
        }
        
        #if UNITY_EDITOR
        // Try direct path
        Object[] allAssets = UnityEditor.AssetDatabase.LoadAllAssetsAtPath("Assets/Creatives/SpriteSheets/Tia_WalkingSprite_Upscale.png");
        Sprite[] sprites = allAssets.OfType<Sprite>().ToArray();
        
        if (sprites.Length > 0)
        {
            // Sort by name and use first sprite
            System.Array.Sort(sprites, (a, b) => a.name.CompareTo(b.name));
            spriteRenderer.sprite = sprites[0];
            Debug.Log($"Set Player2_Tia sprite to: {sprites[0].name}");
            Debug.Log($"Found {sprites.Length} sprites total");
            
            // List all sprites
            for (int i = 0; i < sprites.Length; i++)
            {
                Debug.Log($"Sprite {i}: {sprites[i].name}");
            }
        }
        else
        {
            Debug.LogError("No sprites found in the sprite sheet!");
            
            // Check if the file exists
            if (allAssets.Length > 0)
            {
                Debug.Log($"Found {allAssets.Length} assets in the file:");
                foreach (var asset in allAssets)
                {
                    Debug.Log($"Asset: {asset.name} (Type: {asset.GetType()})");
                }
            }
        }
        #endif
    }
}