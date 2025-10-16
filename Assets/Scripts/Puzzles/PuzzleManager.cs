using UnityEngine;
using System.Collections.Generic;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance;
    
    [Header("Pressure Plates")]
    public List<WeightPressurePlate> pressurePlates;
    
    [Header("Door")]
    public GameObject electricDoor;
    public SpriteRenderer doorLight;
    public bool doorPowered = false;
    
    [Header("TV Stand")]
    public GameObject tvStand;
    public float pushDistance = 3f;
    private bool tvMoved = false;
    
    void Awake()
    {
        Instance = this;
    }
    
public void CheckPlatePuzzle()
    {
        // Count activated plates
        int activePlates = 0;
        foreach(var plate in pressurePlates)
        {
            if (plate != null && plate.isActivated)
                activePlates++;
        }
        
        Debug.Log($"[PUZZLE] Plates active: {activePlates}/{pressurePlates.Count}");
        
        // Check if all plates are activated
        bool allActivated = (activePlates == pressurePlates.Count && pressurePlates.Count > 0);
        
        if (allActivated && !doorPowered)
        {
            // Power restored!
            doorPowered = true;
            Debug.Log("[PUZZLE] ALL PLATES ACTIVE! Power restored!");
            
            // Visual feedback
            if (doorLight != null)
                doorLight.color = Color.green;
            
            // Remove darkness
            GameObject darkness = GameObject.Find("DarknessOverlay");
            if (darkness != null)
                darkness.SetActive(false);
            
            // Open door directly
            if (electricDoor != null)
            {
                electricDoor.SetActive(true);
                StartCoroutine(OpenDoor());
            }
            
            // Make TV stand pushable if needed
            if (tvStand != null)
            {
                tvStand.tag = "Pushable";
            }
        }
        else if (!allActivated && doorPowered)
        {
            // Lost power
            doorPowered = false;
            if (doorLight != null)
                doorLight.color = Color.red;
            Debug.Log("[PUZZLE] Lost power - need all plates active");
        }
    }
    
    public void OnTVStandMoved()
    {
        if (!tvMoved && doorPowered)
        {
            tvMoved = true;
            // Open the door
            doorLight.color = Color.green;
            electricDoor.GetComponent<BoxCollider2D>().enabled = false;
            
            // Optional: Animate door opening
            StartCoroutine(OpenDoor());
        }
    }
    
    System.Collections.IEnumerator OpenDoor()
    {
        float timer = 0;
        Vector3 startPos = electricDoor.transform.position;
        Vector3 endPos = startPos + Vector3.up * 3f;
        
        while (timer < 1f)
        {
            timer += Time.deltaTime;
            electricDoor.transform.position = Vector3.Lerp(startPos, endPos, timer);
            yield return null;
        }
    }
}