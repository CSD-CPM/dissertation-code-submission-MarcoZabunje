using UnityEngine;
using MoreMountains.CorgiEngine;

public class DualPadCannonActivator : MonoBehaviour
{
    [Header("Pressure Pad Zones")]
    public GameObject pressurePadZone1;
    public GameObject pressurePadZone2;

    [Header("Cannon Spawners")]
    public PathedProjectileSpawner cannonSpawner1;
    public PathedProjectileSpawner cannonSpawner2;

    [Header("Settings")]
    public bool activateOnce = true;
    public float firingDuration = 5f;

    private bool hasActivated = false;
    private bool wasActivePreviously = false;
    private bool isFiring = false;
    private float firingTimer = 0f;

    void Start()
    {
        Debug.Log("=== DUAL CANNON ACTIVATOR START ===");
        Debug.Log("Pad Zone 1: " + (pressurePadZone1 != null ? pressurePadZone1.name : "NULL"));
        Debug.Log("Pad Zone 2: " + (pressurePadZone2 != null ? pressurePadZone2.name : "NULL"));
        Debug.Log("Cannon Spawner 1: " + (cannonSpawner1 != null ? "Found" : "NULL"));
        Debug.Log("Cannon Spawner 2: " + (cannonSpawner2 != null ? "Found" : "NULL"));
        
        if (cannonSpawner1 != null)
        {
            cannonSpawner1.enabled = false;
            Debug.Log("Cannon 1 disabled");
        }
        
        if (cannonSpawner2 != null)
        {
            cannonSpawner2.enabled = false;
            Debug.Log("Cannon 2 disabled");
        }
    }

    void Update()
    {
        if (pressurePadZone1 == null || pressurePadZone2 == null)
        {
            Debug.LogError("Missing pressure pad zones!");
            return;
        }

        if (activateOnce && hasActivated)
            return;

        bool pad1Active = IsPlayerOnPad(pressurePadZone1);
        bool pad2Active = IsPlayerOnPad(pressurePadZone2);
        bool bothActive = pad1Active && pad2Active;

        // Debug spam (comment out after testing)
        if (Time.frameCount % 60 == 0) // Every 60 frames
        {
            Debug.Log("Pad 1 Active: " + pad1Active + " | Pad 2 Active: " + pad2Active);
        }

        if (bothActive && !wasActivePreviously)
        {
            ActivateCannons();
            hasActivated = true;
            isFiring = true;
            firingTimer = firingDuration;
        }

        wasActivePreviously = bothActive;

        if (isFiring)
        {
            firingTimer -= Time.deltaTime;
            if (firingTimer <= 0f)
            {
                DeactivateCannons();
                isFiring = false;
            }
        }
    }

    bool IsPlayerOnPad(GameObject pad)
    {
        if (pad == null) return false;

        Collider2D padCollider = pad.GetComponent<Collider2D>();
        if (padCollider == null)
        {
            Debug.LogWarning("Pad " + pad.name + " has no collider!");
            return false;
        }

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            padCollider.bounds.center,
            padCollider.bounds.size,
            0f
        );

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Debug.Log("Player detected on: " + pad.name);
                return true;
            }
        }

        return false;
    }

    void ActivateCannons()
    {
        Debug.Log("!!! BOTH PADS ACTIVATED! FIRING CANNONS !!!");

        if (cannonSpawner1 != null)
        {
            cannonSpawner1.enabled = true;
            Debug.Log("Cannon 1 ENABLED");
        }

        if (cannonSpawner2 != null)
        {
            cannonSpawner2.enabled = true;
            Debug.Log("Cannon 2 ENABLED");
        }
    }

    void DeactivateCannons()
    {
        Debug.Log("Cannons deactivated.");

        if (cannonSpawner1 != null)
        {
            cannonSpawner1.enabled = false;
        }

        if (cannonSpawner2 != null)
        {
            cannonSpawner2.enabled = false;
        }
    }
}