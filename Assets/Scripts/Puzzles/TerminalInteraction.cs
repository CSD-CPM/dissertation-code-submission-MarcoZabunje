using UnityEngine;
using MoreMountains.CorgiEngine;

public class TerminalInteraction : MonoBehaviour
{
    public HallwaySequenceController puzzleController;
    public GameObject keypadCanvas;
    
    private ButtonActivated buttonComponent;
    
    void Start()
    {
        buttonComponent = GetComponent<ButtonActivated>();
        
        if(buttonComponent != null)
        {
            // Start disabled - enable only when puzzle complete
            buttonComponent.Activable = false;
            buttonComponent.OnActivation.AddListener(OnTerminalActivated);
        }
        
        if(keypadCanvas)
            keypadCanvas.SetActive(false);
    }
    
    void Update()
    {
        // Enable terminal interaction only when puzzle is done
        if(puzzleController != null && puzzleController.sequenceComplete)
        {
            if(buttonComponent != null && !buttonComponent.Activable)
            {
                buttonComponent.Activable = true;
                Debug.Log("[TERMINAL] Now interactable!");
            }
        }
    }
    
    void OnTerminalActivated()
    {
        Debug.Log("[TERMINAL] Opening keypad...");
        OpenKeypad();
    }
    
    public void OpenKeypad()
    {
        if(keypadCanvas)
        {
            keypadCanvas.SetActive(true);
            Time.timeScale = 0f; // Pause game
        }
    }
    
    public void CloseKeypad()
    {
        if(keypadCanvas)
        {
            keypadCanvas.SetActive(false);
            Time.timeScale = 1f; // Unpause
        }
    }
}