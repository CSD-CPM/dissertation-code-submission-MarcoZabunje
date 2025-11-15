using UnityEngine;
using MoreMountains.CorgiEngine;

public class WeightPressurePlate : MonoBehaviour
{
    [Header("Weight Settings")]
    public float requiredWeight = 20f;
    public string plateName = "Plate1";
    public float tolerance = 5f;
    
    [Header("Visual Feedback")]
    public SpriteRenderer plateSprite;
    public Color inactiveColor = Color.gray;
    public Color activeColor = Color.green;
    
    [Header("Current State - Debug")]
    public bool isActivated = false;
    public float currentWeight = 0f;
    
    private Animator animator;
    
    void Start()
    {
        // Get Animator from parent RetroPressurePad
        animator = GetComponentInParent<Animator>();
        if (animator == null)
            animator = GetComponent<Animator>();
            
        if (animator == null)
            Debug.LogError($"No Animator found for {gameObject.name}!");
        else
            Debug.Log($"Found Animator on {animator.gameObject.name}");
            
        // Ensure collider is trigger
        Collider2D col = GetComponent<Collider2D>();
        if (col != null && !col.isTrigger)
        {
            col.isTrigger = true;
            Debug.LogWarning($"Set {gameObject.name} collider to trigger");
        }
        
        UpdatePadState(false);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        float weightToAdd = 0f;
        string objectName = other.name;
        
        // Check pushable objects
        if (other.CompareTag("Pushable") || other.gameObject.layer == 8) // 8 is Platform layer
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                weightToAdd = rb.mass;
                Debug.Log($"[{plateName}] Object '{objectName}' entered: +{weightToAdd}kg");
            }
            else
            {
                // Fallback weight detection by name
                if (objectName.ToLower().Contains("couch") || objectName.ToLower().Contains("sofa"))
                {
                    weightToAdd = 200f;
                    Debug.Log($"[{plateName}] Couch detected: +200kg");
                }
                else if (objectName.ToLower().Contains("tv"))
                {
                    weightToAdd = 60f;
                    Debug.Log($"[{plateName}] TV detected: +60kg");
                }
            }
        }
        // Check players
        else if (other.CompareTag("Player"))
        {
            Character character = other.GetComponent<Character>();
            if (character != null)
            {
                if (character.PlayerID == "Player1") // Jovan
                {
                    weightToAdd = 70f;
                    Debug.Log($"[{plateName}] Player1 (Aleks): +70kg");
                }
                else if (character.PlayerID == "Player2") // Tia
                {
                    weightToAdd = 50f;
                    Debug.Log($"[{plateName}] Player2 (Mira): +50kg");
                }
            }
        }
        
        if (weightToAdd > 0)
        {
            currentWeight += weightToAdd;
            Debug.Log($"[{plateName}] Total: {currentWeight}kg");
            CheckWeight();
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        float weightToRemove = 0f;
        string objectName = other.name;
        
        if (other.CompareTag("Pushable") || other.gameObject.layer == 8)
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                weightToRemove = rb.mass;
                Debug.Log($"[{plateName}] Object left: -{weightToRemove}kg");
            }
            else
            {
                if (objectName.ToLower().Contains("couch") || objectName.ToLower().Contains("sofa"))
                {
                    weightToRemove = 200f;
                }
                else if (objectName.ToLower().Contains("tv"))
                {
                    weightToRemove = 60f;
                }
            }
        }
        else if (other.CompareTag("Player"))
        {
            Character character = other.GetComponent<Character>();
            if (character != null)
            {
                if (character.PlayerID == "Player1")
                    weightToRemove = 70f;
                else if (character.PlayerID == "Player2")
                    weightToRemove = 50f;
            }
        }
        
        if (weightToRemove > 0)
        {
            currentWeight = Mathf.Max(0, currentWeight - weightToRemove);
            Debug.Log($"[{plateName}] Total: {currentWeight}kg");
            CheckWeight();
        }
    }
    
    void CheckWeight()
    {
        bool shouldBeActive = Mathf.Abs(currentWeight - requiredWeight) < tolerance;
        
        if (shouldBeActive != isActivated)
        {
            isActivated = shouldBeActive;
            UpdatePadState(isActivated);
            
            Debug.Log($"{plateName} {(isActivated ? "ACTIVATED" : "DEACTIVATED")}");
            
            if (PuzzleManagerEnhanced.Instance != null)
                PuzzleManagerEnhanced.Instance.CheckPlatePuzzle();
        }
    }
    
    void UpdatePadState(bool activated)
    {
        if (animator != null)
        {
            animator.SetBool("On", activated);
            
        }
        
        if (plateSprite != null)
        {
            plateSprite.color = activated ? activeColor : inactiveColor;
        }
    }
}