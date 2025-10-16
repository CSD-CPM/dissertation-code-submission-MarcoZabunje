using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class KeypadSystem : MonoBehaviour
{
    [Header("UI References")]
    public GameObject keypadPanel;
    public Text displayText;
    public Button[] numberButtons = new Button[10];
    public Button clearButton;
    public Button submitButton;
    
    [Header("Settings")]
    public string correctCode = "2704";
    
    [Header("Elevator")]
    public GameObject elevator;
    public Transform elevatorEndPosition;
    public float elevatorMoveTime = 3f;
    
    private string currentInput = "";
    private bool isUnlocked = false;
    
    void Start()
    {
        // Hide keypad initially
        if(keypadPanel != null)
            keypadPanel.SetActive(false);
            
        // Set up number button listeners
        for(int i = 0; i < numberButtons.Length; i++)
        {
            int num = i; // Capture for closure
            if(numberButtons[i] != null)
                numberButtons[i].onClick.AddListener(() => OnNumberPressed(num));
        }
        
        // Set up clear and submit
        if(clearButton != null)
            clearButton.onClick.AddListener(OnClear);
        if(submitButton != null)
            submitButton.onClick.AddListener(OnSubmit);
            
        UpdateDisplay();
    }
    
    public void ShowKeypad()
    {
        if(keypadPanel != null && !isUnlocked)
        {
            keypadPanel.SetActive(true);
            currentInput = "";
            UpdateDisplay();
        }
    }
    
    public void HideKeypad()
    {
        if(keypadPanel != null)
            keypadPanel.SetActive(false);
    }
    
    void OnNumberPressed(int num)
    {
        if(currentInput.Length < 4)
        {
            currentInput += num.ToString();
            UpdateDisplay();
            
            // Auto-check at 4 digits
            if(currentInput.Length == 4)
            {
                StartCoroutine(AutoCheck());
            }
        }
    }
    
    void OnClear()
    {
        currentInput = "";
        UpdateDisplay();
    }
    
    void OnSubmit()
    {
        CheckCode();
    }
    
    IEnumerator AutoCheck()
    {
        yield return new WaitForSeconds(0.5f);
        CheckCode();
    }
    
    void CheckCode()
    {
        if(currentInput == correctCode)
        {
            displayText.text = "CORRECT!";
            isUnlocked = true;
            StartCoroutine(UnlockSequence());
        }
        else
        {
            displayText.text = "WRONG!";
            StartCoroutine(ResetAfterWrong());
        }
    }
    
    IEnumerator ResetAfterWrong()
    {
        yield return new WaitForSeconds(1f);
        currentInput = "";
        UpdateDisplay();
    }
    
    IEnumerator UnlockSequence()
    {
        yield return new WaitForSeconds(1f);
        HideKeypad();
        
        // Open elevator
        if(elevator != null && elevatorEndPosition != null)
        {
            StartCoroutine(MoveElevator());
        }
    }
    
    IEnumerator MoveElevator()
    {
        Vector3 startPos = elevator.transform.position;
        Vector3 endPos = elevatorEndPosition.position;
        float elapsed = 0;
        
        while(elapsed < elevatorMoveTime)
        {
            elevator.transform.position = Vector3.Lerp(startPos, endPos, elapsed / elevatorMoveTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        elevator.transform.position = endPos;
        
        // Load next scene after delay
        yield return new WaitForSeconds(2f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("NextLevel");
    }
    
    void UpdateDisplay()
    {
        if(displayText != null)
        {
            if(currentInput.Length == 0)
                displayText.text = "----";
            else
                displayText.text = currentInput;
        }
    }
}