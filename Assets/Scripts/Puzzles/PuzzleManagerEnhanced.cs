using UnityEngine;
using System.Collections;
using MoreMountains.CorgiEngine;

public class PuzzleManagerEnhanced : MonoBehaviour
{
    public static PuzzleManagerEnhanced Instance;
    
    [Header("Puzzle Objects")]
    public GameObject darknessOverlay;
    public GameObject electricDoor;
    public GameObject doorPowerIndicator;
    public GameObject tvObject;
    
    [Header("Sprite Changes")]
    public Sprite tvCodeSprite; // Drag the TV_Code sprite here in inspector
    public Sprite electricBoxGreenSprite; // Drag the green box sprite here
    
    [Header("Pressure Plate GameObjects")]
    public GameObject plate1GameObject; // Drag PressurePadZone here
    public GameObject plate2GameObject; // Drag PressurePadZone here
    public GameObject plate3GameObject; // Drag PressurePadZone here
    
    [Header("Puzzle Settings")]
    public float timeoutDuration = 15f;
    public bool requireSimultaneous = false;
    
    [Header("Debug Info")]
    public bool puzzleSolved = false;
    public float firstPlateTime = 0f;
    public int platesActive = 0;
    public float timeRemaining = 0f;
    
    // Private references to the actual components
    private WeightPressurePlate plate1_couch;
    private WeightPressurePlate plate2_tv;
    private WeightPressurePlate plate3_player;
    private Coroutine timeoutCoroutine;
    
    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        // Find the WeightPressurePlate components on the GameObjects
        if (plate1GameObject != null)
            plate1_couch = plate1GameObject.GetComponent<WeightPressurePlate>();
        
        if (plate2GameObject != null)
            plate2_tv = plate2GameObject.GetComponent<WeightPressurePlate>();
        
        if (plate3GameObject != null)
            plate3_player = plate3GameObject.GetComponent<WeightPressurePlate>();
        
        // Debug log to confirm we found them
        Debug.Log($"[PUZZLE] Plate components found: " +
            $"P1={plate1_couch != null}, " +
            $"P2={plate2_tv != null}, " +
            $"P3={plate3_player != null}");
        
        // Make sure darkness is on at start
        if (darknessOverlay != null)
            darknessOverlay.SetActive(true);
            
        // DON'T hide the door at start - just leave it visible
    }
    
    void Update()
    {
        // Show time remaining in debug
        if (firstPlateTime > 0 && !puzzleSolved)
        {
            timeRemaining = timeoutDuration - (Time.time - firstPlateTime);
            if (timeRemaining < 0) timeRemaining = 0;
        }
    }
    
    public void CheckPlatePuzzle()
    {
        if (puzzleSolved) return;
        
        platesActive = 0;
        
        if (plate1_couch != null && plate1_couch.isActivated) platesActive++;
        if (plate2_tv != null && plate2_tv.isActivated) platesActive++;
        if (plate3_player != null && plate3_player.isActivated) platesActive++;
        
        Debug.Log($"[PUZZLE] Plates active: {platesActive}/3");
        
        // Check if puzzle complete FIRST
        if (platesActive == 3)
        {
            SolvePuzzle();
            return;
        }
        
        // Only handle timer if puzzle isn't solved
        if (platesActive >= 1 && firstPlateTime == 0)
        {
            firstPlateTime = Time.time;
            Debug.Log($"[PUZZLE] Timer started! You have {timeoutDuration} seconds!");
            
            if (timeoutCoroutine != null)
                StopCoroutine(timeoutCoroutine);
            timeoutCoroutine = StartCoroutine(TimeoutCheck());
        }
        
        // Reset timer if all plates deactivated
        if (platesActive == 0)
        {
            ResetPuzzle();
        }
    }
    
    IEnumerator TimeoutCheck()
    {
        yield return new WaitForSeconds(timeoutDuration);
        
        // Double check we're not solved
        if (!puzzleSolved && platesActive < 3)
        {
            Debug.Log("[PUZZLE] TIMEOUT! Too slow - puzzle reset!");
            StartCoroutine(TimeoutFlash());
            ResetPuzzle();
        }
    }
    
    IEnumerator TimeoutFlash()
    {
        for (int i = 0; i < 3; i++)
        {
            if (darknessOverlay != null)
            {
                darknessOverlay.SetActive(false);
                yield return new WaitForSeconds(0.1f);
                darknessOverlay.SetActive(true);
                yield return new WaitForSeconds(0.1f);
            }
        }
    }
    
    void ResetPuzzle()
    {
        if (puzzleSolved) return; // Don't reset if solved
        
        firstPlateTime = 0;
        timeRemaining = 0;
        
        if (timeoutCoroutine != null)
        {
            StopCoroutine(timeoutCoroutine);
            timeoutCoroutine = null;
        }
        
        Debug.Log("[PUZZLE] Puzzle reset - try again!");
    }
    
    void SolvePuzzle()
    {
        if (puzzleSolved) return;
        
        puzzleSolved = true;
        
        // IMMEDIATELY stop the timeout timer
        if (timeoutCoroutine != null)
        {
            StopCoroutine(timeoutCoroutine);
            timeoutCoroutine = null;
        }
        
        Debug.Log("[PUZZLE] SOLVED! Power restored!");
        firstPlateTime = 0;
        timeRemaining = 0;
        
        StartCoroutine(PowerOnSequence());
    }
    
    IEnumerator PowerOnSequence()
    {
        Debug.Log("[PUZZLE] Starting power-on sequence...");
        
        // Flicker effect
        for (int i = 0; i < 5; i++)
        {
            if (darknessOverlay != null)
            {
                darknessOverlay.SetActive(false);
                yield return new WaitForSeconds(0.1f);
                darknessOverlay.SetActive(true);
                yield return new WaitForSeconds(0.1f);
            }
        }
        
        // Final power on - darkness stays off
        if (darknessOverlay != null)
        {
            darknessOverlay.SetActive(false);
            Debug.Log("[PUZZLE] Lights are ON!");
        }
        
        // Change TV sprite to show code
        if (tvObject != null) // tvObject is already TV_NoCode_0
        {
            var tvRenderer = tvObject.GetComponent<SpriteRenderer>();
            if (tvRenderer != null && tvCodeSprite != null)
            {
                tvRenderer.sprite = tvCodeSprite;
                Debug.Log("[PUZZLE] TV now shows code!");
            }
        }
        
        // Change electric box sprite properly - with correct name and no color tint
        GameObject electricBox = GameObject.Find("ElectricBoxRed_0"); // Note the _0
        if (electricBox != null && electricBoxGreenSprite != null)
        {
            var boxRenderer = electricBox.GetComponent<SpriteRenderer>();
            if (boxRenderer != null)
            {
                boxRenderer.sprite = electricBoxGreenSprite;
                boxRenderer.color = Color.white; // Reset to white, removes any color overlay
                Debug.Log("[PUZZLE] Electric box turned green!");
            }
        }
        
        // Just make the door passable - no rotation needed
        if (electricDoor != null)
        {
            var doorCollider = electricDoor.GetComponent<Collider2D>();
            if (doorCollider != null)
            {
                doorCollider.enabled = false; // Can now walk through
                Debug.Log("[PUZZLE] Door is now passable!");
            }
            
            // Optional: make door semi-transparent to show it's open/passable
            var doorRenderer = electricDoor.GetComponent<SpriteRenderer>();
            if (doorRenderer != null)
            {
                Color c = doorRenderer.color;
                c.a = 0.5f; // 50% transparent
                doorRenderer.color = c;
            }
        }
        
        Debug.Log("[PUZZLE] Power-on sequence complete! Exit is open!");
    }
}