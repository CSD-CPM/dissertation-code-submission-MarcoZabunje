using UnityEngine;

public class CollisionDebugger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"Trigger entered by: {other.name} on layer: {other.gameObject.layer}");
    }
    
    void OnTriggerStay2D(Collider2D other)
    {
        Debug.Log($"Trigger staying: {other.name}");
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log($"Trigger exited by: {other.name}");
    }
}
