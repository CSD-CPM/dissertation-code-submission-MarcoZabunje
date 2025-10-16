using UnityEngine;

public class TiaSpriteFix : MonoBehaviour
{
    public Sprite tiaSprite; // Drag the sprite here in inspector
    
    void Start()
    {
        GameObject tia = GameObject.Find("Player2_Tia");
        if (tia != null)
        {
            // Check if Model child exists
            Transform model = tia.transform.Find("Model");
            if (model != null)
            {
                SpriteRenderer sr = model.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    // Try to load sprite if not assigned
                    if (tiaSprite != null)
                    {
                        sr.sprite = tiaSprite;
                        Debug.Log("Assigned Tia sprite from inspector!");
                    }
                    else
                    {
                        Debug.LogError("Please assign Tia sprite in TiaSpriteFix component!");
                    }
                    
                    // Make sure sorting order is correct
                    sr.sortingOrder = 10; // Bring to front
                }
            }
            else
            {
                // Model doesn't exist, add SpriteRenderer to main object
                SpriteRenderer sr = tia.GetComponent<SpriteRenderer>();
                if (sr == null)
                {
                    sr = tia.AddComponent<SpriteRenderer>();
                }
                
                if (sr != null && tiaSprite != null)
                {
                    sr.sprite = tiaSprite;
                    sr.sortingOrder = 10;
                    Debug.Log("Added sprite to Player2_Tia directly!");
                }
            }
        }
    }
}
