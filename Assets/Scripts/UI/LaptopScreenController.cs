using UnityEngine;
using UnityEngine.UI;

public class LaptopScreenController : MonoBehaviour
{
    [Header("Screen Settings")]
    public GameObject screenImageObject;
    public Button closeButton; // Optional UI button to close
    public float autoCloseDelay = 0f; // 0 means manual close only
    
    void Start()
    {
        // Make sure screen is hidden at start
        if (screenImageObject != null)
        {
            screenImageObject.SetActive(false);
        }
        
        // Setup close button if exists
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseScreen);
        }
    }
    
    public void ShowScreen()
    {
        if (screenImageObject != null)
        {
            screenImageObject.SetActive(true);
            
            if (autoCloseDelay > 0)
            {
                Invoke("CloseScreen", autoCloseDelay);
            }
        }
    }
    
    public void CloseScreen()
    {
        if (screenImageObject != null)
        {
            screenImageObject.SetActive(false);
        }
    }
    
    // Called when players press E while screen is showing
    public void ToggleScreen()
    {
        if (screenImageObject != null)
        {
            if (screenImageObject.activeSelf)
            {
                CloseScreen();
            }
            else
            {
                ShowScreen();
            }
        }
    }
}
