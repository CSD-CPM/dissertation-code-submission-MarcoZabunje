using UnityEngine;

public class CloseOnKeyPress : MonoBehaviour
{
    [Header("Close Settings")]
    public KeyCode closeKey = KeyCode.X;
    public GameObject objectToClose;
    
    void Start()
    {
        // If no object specified, use this one
        if (objectToClose == null)
        {
            objectToClose = gameObject;
        }
    }
    
    void Update()
    {
        // Only check for input when this object is active
        if (objectToClose.activeSelf && Input.GetKeyDown(closeKey))
        {
            objectToClose.SetActive(false);
        }
    }
}
