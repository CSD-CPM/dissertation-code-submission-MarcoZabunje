using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class TerminalKeypad : MonoBehaviour
{
    [Header("Keypad UI")]
    public GameObject keypadCanvas;
    public Text codeDisplay;
    
    [Header("Elevator")]
    public GameObject elevatorObject;
    public Transform elevatorBottomPosition;
    
    private string enteredCode = "";
    private bool isActive = false;
    
    void Start()
    {
        if(keypadCanvas != null)
            keypadCanvas.SetActive(false);
    }
    
    // Called when player interacts with terminal
    public void ActivateKeypad()
    {
        if(!isActive)
        {
            keypadCanvas.SetActive(true);
            enteredCode = "";
            UpdateDisplay();
            isActive = true;
        }
    }
    
    // Called by number buttons 0-9
    public void OnNumberPressed(string number)
    {
        if(enteredCode.Length < 4)
        {
            enteredCode += number;
            UpdateDisplay();
            
            if(enteredCode.Length == 4)
            {
                StartCoroutine(CheckCode());
            }
        }
    }
    
    // Clear button
    public void OnClearPressed()
    {
        enteredCode = "";
        UpdateDisplay();
    }
    
    IEnumerator CheckCode()
    {
        yield return new WaitForSeconds(0.5f);
        
        if(enteredCode == "2704")
        {
            codeDisplay.text = "ACCESS GRANTED";
            yield return new WaitForSeconds(1f);
            keypadCanvas.SetActive(false);
            StartCoroutine(ActivateElevator());
        }
        else
        {
            codeDisplay.text = "ERROR";
            yield return new WaitForSeconds(1f);
            enteredCode = "";
            UpdateDisplay();
        }
    }
    
    IEnumerator ActivateElevator()
    {
        if(elevatorObject != null && elevatorBottomPosition != null)
        {
            float moveTime = 3f;
            Vector3 startPos = elevatorObject.transform.position;
            Vector3 endPos = elevatorBottomPosition.position;
            float elapsed = 0;
            
            while(elapsed < moveTime)
            {
                elevatorObject.transform.position = Vector3.Lerp(startPos, endPos, elapsed / moveTime);
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            // Wait for players to enter
            yield return new WaitForSeconds(3f);
            
            // Load next level
            SceneManager.LoadScene("Level4");
        }
    }
    
    void UpdateDisplay()
    {
        if(codeDisplay != null)
        {
            if(string.IsNullOrEmpty(enteredCode))
                codeDisplay.text = "----";
            else
                codeDisplay.text = enteredCode;
        }
    }
}