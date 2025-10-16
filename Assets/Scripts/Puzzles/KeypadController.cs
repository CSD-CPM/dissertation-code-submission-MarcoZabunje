using UnityEngine;
using TMPro;
using System.Collections;

public class KeypadController : MonoBehaviour
{
    public TMP_Text displayText;
    public TerminalInteraction terminalScript;
    public HallwaySequenceController puzzleController;
    
    private string currentInput = "";
    
    void OnEnable()
    {
        currentInput = "";
        UpdateDisplay();
    }
    
    public void PressNumber(string digit)
    {
        if(currentInput.Length >= 4) return;
        
        currentInput += digit;
        UpdateDisplay();
        Debug.Log($"[KEYPAD] Input: {currentInput}");
        
        if(currentInput.Length == 4)
        {
            CheckCode();
        }
    }
    
    public void PressClear()
    {
        currentInput = "";
        UpdateDisplay();
        Debug.Log("[KEYPAD] Cleared");
    }
    
    void UpdateDisplay()
    {
        if(displayText)
        {
            displayText.text = currentInput.PadRight(4, '-');
        }
    }
    
    void CheckCode()
    {
        if(currentInput == "2704")
        {
            Debug.Log("[KEYPAD] ★★★ CORRECT CODE! ★★★");
            displayText.text = "OPEN";
            displayText.color = Color.green;
            
            StartCoroutine(CodeAccepted());
        }
        else
        {
            Debug.Log("[KEYPAD] WRONG CODE!");
            displayText.text = "ERR!";
            displayText.color = Color.red;
            
            StartCoroutine(ResetAfterWrong());
        }
    }
    
    IEnumerator CodeAccepted()
    {
        yield return new WaitForSecondsRealtime(1f); // Uses real time, ignores timeScale
        
        if(puzzleController) puzzleController.CodeEntered();
        if(terminalScript) terminalScript.CloseKeypad();
    }
    
    IEnumerator ResetAfterWrong()
    {
        yield return new WaitForSecondsRealtime(1f);
        currentInput = "";
        displayText.color = Color.white;
        UpdateDisplay();
    }
}