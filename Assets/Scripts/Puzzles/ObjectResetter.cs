using UnityEngine;

public class ObjectResetter : MonoBehaviour
{
    [System.Serializable]
    public class ResettableObject
    {
        public GameObject gameObject;
        public Vector3 originalPosition;
        public Quaternion originalRotation;
        
        public void SavePosition()
        {
            if (gameObject != null)
            {
                originalPosition = gameObject.transform.position;
                originalRotation = gameObject.transform.rotation;
            }
        }
        
        public void ResetPosition()
        {
            if (gameObject != null)
            {
                gameObject.transform.position = originalPosition;
                gameObject.transform.rotation = originalRotation;
                
                // Reset velocity if it has physics
                Rigidbody2D rb = gameObject.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector2.zero;
                    rb.angularVelocity = 0f;
                }
            }
        }
    }
    
    [Header("Objects to Reset")]
    public ResettableObject couch;
    public ResettableObject tv;
    
    [Header("Reset Trigger")]
    public bool requirePlayerInteraction = true;
    public KeyCode resetKey = KeyCode.R;
    
    void Start()
    {
        // Save initial positions
        if (couch.gameObject != null) couch.SavePosition();
        if (tv.gameObject != null) tv.SavePosition();
        
        Debug.Log("[RESETTER] Saved initial positions");
    }
    
    void Update()
    {
        // Allow manual reset with key press
        if (Input.GetKeyDown(resetKey))
        {
            ResetAllObjects();
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (requirePlayerInteraction && other.CompareTag("Player"))
        {
            ResetAllObjects();
        }
    }
    
    public void ResetAllObjects()
    {
        Debug.Log("[RESETTER] Resetting all object positions!");
        
        couch.ResetPosition();
        tv.ResetPosition();
        
        // Also reset any puzzle state if needed
        if (PuzzleManagerEnhanced.Instance != null && !PuzzleManagerEnhanced.Instance.puzzleSolved)
        {
            // This will trigger a puzzle check which should reset things
            PuzzleManagerEnhanced.Instance.CheckPlatePuzzle();
        }
        
        Debug.Log("[RESETTER] Reset complete!");
    }
}