using UnityEngine;
using System.Collections;
using MoreMountains.CorgiEngine;

public class DualClueManager : MonoBehaviour
{
    [Header("Clue Tracking")]
    public GameObject noteClueObject;
    public GameObject bedClueObject;
    public GameObject laptopClueObject;
    
    [Header("Screen Display")]
    public GameObject laptopScreenImage;
    public float screenDisplayDuration = 0f; // 0 = manual close
    
    [Header("Delay Settings")]
    public float delayAfterBothClues = 30f;
    public bool requireBothClues = true;
    
    private bool noteRead = false;
    private bool bedRead = false;
    private bool laptopActivated = false;
    private DialogueZone laptopDialogue;
    
    void Start()
    {
        // Get laptop dialogue component
        if (laptopClueObject != null)
        {
            laptopDialogue = laptopClueObject.GetComponent<DialogueZone>();
            // Disable the entire laptop GameObject at start
            laptopClueObject.SetActive(false);
            Debug.Log("Laptop clue GameObject disabled at start");
        }
        
        // Hide laptop screen initially
        if (laptopScreenImage != null)
        {
            laptopScreenImage.SetActive(false);
        }
        
        // Hook into clue dialogues
        SetupClueTracking();
    }
    
    void SetupClueTracking()
    {
        // This would normally hook into the DialogueZone events
        // but we'll use public methods instead for simplicity
    }
    
    public void OnNoteRead()
    {
        noteRead = true;
        Debug.Log("Note clue read!");
        CheckBothCluesRead();
    }
    
    public void OnBedRead()
    {
        bedRead = true;
        Debug.Log("Bed clue read!");
        CheckBothCluesRead();
    }
    
    void CheckBothCluesRead()
    {
        if (requireBothClues && noteRead && bedRead && !laptopActivated)
        {
            Debug.Log("Both clues read! Activating laptop after delay...");
            StartCoroutine(ActivateLaptopAfterDelay());
        }
        else if (!requireBothClues && (noteRead || bedRead) && !laptopActivated)
        {
            StartCoroutine(ActivateLaptopAfterDelay());
        }
    }

    public bool AllCluesFound()
{
    return noteRead && bedRead && laptopActivated;
}
    
    IEnumerator ActivateLaptopAfterDelay()
    {
        laptopActivated = true;
        
        // Wait for specified delay
        Debug.Log($"Waiting {delayAfterBothClues} seconds before enabling laptop...");
        yield return new WaitForSeconds(delayAfterBothClues);
        
        // Enable the entire laptop GameObject
        if (laptopClueObject != null)
        {
            laptopClueObject.SetActive(true);
            Debug.Log("Laptop clue GameObject ACTIVATED! Players can now interact with it.");
        }
    }
    
    public void ShowLaptopScreen()
    {
        if (laptopScreenImage != null)
        {
            laptopScreenImage.SetActive(true);
            
            // Auto-hide after duration if set
            if (screenDisplayDuration > 0)
            {
                StartCoroutine(HideLaptopScreenAfterDelay());
            }
        }
    }
    
    IEnumerator HideLaptopScreenAfterDelay()
    {
        yield return new WaitForSeconds(screenDisplayDuration);
        HideLaptopScreen();
    }
    
    public void HideLaptopScreen()
    {
        if (laptopScreenImage != null)
        {
            laptopScreenImage.SetActive(false);
        }
    }
}
