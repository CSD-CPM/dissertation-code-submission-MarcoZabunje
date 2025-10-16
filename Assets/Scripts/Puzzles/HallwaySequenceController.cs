using UnityEngine;
using System.Collections;
using MoreMountains.CorgiEngine;

public class HallwaySequenceController : MonoBehaviour
{
    [Header("Button References")]
    public ButtonActivated buttonA;
    public ButtonActivated buttonB;  
    public ButtonActivated buttonC;
    
    [Header("Terminal")]
    public GameObject terminal;
    public Sprite terminalActivatedSprite;
    
    [Header("Debug")]
    public int currentStep = 0;
    public bool sequenceComplete = false;
    public bool codeEntered = false;
    public string lastButton = "";
    
    // Sequence: AB (together) → C → B → AC (together)
    private string pendingButton = "";
    private float pendingTime = 0f;
    
    void Start()
    {
        // Subscribe to button events
        if(buttonA) buttonA.OnActivation.AddListener(() => ButtonPressed("A"));
        if(buttonB) buttonB.OnActivation.AddListener(() => ButtonPressed("B"));
        if(buttonC) buttonC.OnActivation.AddListener(() => ButtonPressed("C"));
        
        Debug.Log("[HALLWAY] Sequence: AB → C → B → AC");
    }
    
    public void ButtonPressed(string button)
    {
        if(sequenceComplete) return;
        
        lastButton = button;
        Debug.Log($"[HALLWAY] Button {button} pressed at step {currentStep}");
        
        switch(currentStep)
        {
            case 0: // Need A+B together
                CheckSimultaneous(button, "A", "B");
                break;
                
            case 1: // Need C
                if(button == "C")
                {
                    Debug.Log("[HALLWAY] Step 1 correct!");
                    currentStep++;
                }
                else
                {
                    Debug.Log("[HALLWAY] WRONG! Need C. Resetting...");
                    ResetSequence();
                }
                break;
                
            case 2: // Need B
                if(button == "B")
                {
                    Debug.Log("[HALLWAY] Step 2 correct!");
                    currentStep++;
                }
                else
                {
                    Debug.Log("[HALLWAY] WRONG! Need B. Resetting...");
                    ResetSequence();
                }
                break;
                
            case 3: // Need A+C together
                CheckSimultaneous(button, "A", "C");
                break;
        }
    }
    
    void CheckSimultaneous(string button, string need1, string need2)
    {
        // First button pressed
        if(string.IsNullOrEmpty(pendingButton))
        {
            pendingButton = button;
            pendingTime = Time.time;
            StartCoroutine(SimultaneousTimeout());
            Debug.Log($"[HALLWAY] {button} pressed, waiting for {(button == need1 ? need2 : need1)}...");
            return;
        }
        
        // Second button within 0.5 seconds
        if(Time.time - pendingTime <= 0.5f)
        {
            bool correctPair = (pendingButton == need1 && button == need2) || 
                              (pendingButton == need2 && button == need1);
            
            if(correctPair)
            {
                Debug.Log($"[HALLWAY] Step {currentStep} CORRECT! Both buttons pressed!");
                pendingButton = "";
                currentStep++;
                
                // Check if sequence complete
                if(currentStep >= 4)
                {
                    CompleteSequence();
                }
            }
            else
            {
                Debug.Log("[HALLWAY] WRONG buttons! Resetting...");
                ResetSequence();
            }
        }
        else
        {
            Debug.Log("[HALLWAY] Too slow! Second button must be within 0.5 seconds. Resetting...");
            ResetSequence();
        }
    }
    
    IEnumerator SimultaneousTimeout()
    {
        yield return new WaitForSeconds(0.6f);
        
        if(!string.IsNullOrEmpty(pendingButton))
        {
            Debug.Log("[HALLWAY] Timeout - no second button pressed. Resetting...");
            ResetSequence();
        }
    }
    
    void ResetSequence()
    {
        currentStep = 0;
        pendingButton = "";
        lastButton = "";
        Debug.Log("[HALLWAY] === PUZZLE RESET ===");
    }
    
    void CompleteSequence()
    {
        sequenceComplete = true;
        Debug.Log("[HALLWAY] ★★★ SEQUENCE COMPLETE! ★★★");
        
        // Change terminal sprite
        if(terminal && terminalActivatedSprite)
        {
            var sr = terminal.GetComponent<SpriteRenderer>();
            if(sr)
            {
                sr.sprite = terminalActivatedSprite;
                Debug.Log("[HALLWAY] Terminal sprite changed!");
            }
        }
        else
        {
            Debug.LogWarning("[HALLWAY] Terminal or sprite not assigned!");
        }
    }
    
    public void CodeEntered()
    {
        codeEntered = true;
        Debug.Log("[HALLWAY] CODE ACCEPTED! Elevator unlocked!");
    
        GameObject blocker = GameObject.Find("ElevatorBlocker");
        if(blocker) blocker.SetActive(false);
        
    }
}