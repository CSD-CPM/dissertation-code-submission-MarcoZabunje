using UnityEngine;
using MoreMountains.CorgiEngine;

public class DualPressurePadActivator : MonoBehaviour
{
    [Header("Pressure Pads")]
    public GameObject pressurePad1;
    public GameObject pressurePad2;

    [Header("Platform to Activate")]
    public MovingPlatform targetPlatform;

    [Header("Settings")]
    public bool activateOnce = true;

    private bool hasActivated = false;
    private bool player1OnPad = false;
    private bool player2OnPad = false;
    private bool wasActivePreviously = false;

    void Start()
    {
        // Disable platform immediately
        if (targetPlatform != null)
        {
            targetPlatform.enabled = false;
        }
    }

    void Update()
    {
        if (pressurePad1 == null || pressurePad2 == null || targetPlatform == null)
            return;

        if (activateOnce && hasActivated)
            return;

        // Check if both pads have players on them
        bool pad1Active = IsPlayerOnPad(pressurePad1);
        bool pad2Active = IsPlayerOnPad(pressurePad2);
        bool bothActive = pad1Active && pad2Active;

        // Trigger only when both become active
        if (bothActive && !wasActivePreviously)
        {
            ActivatePlatform();
            hasActivated = true;
        }

        wasActivePreviously = bothActive;
    }

    bool IsPlayerOnPad(GameObject pad)
    {
        if (pad == null) return false;

        Collider2D padCollider = pad.GetComponent<Collider2D>();
        if (padCollider == null) return false;

        // Check if any player is overlapping this pad
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            padCollider.bounds.center,
            padCollider.bounds.size,
            0f
        );

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                return true;
            }
        }

        return false;
    }

    void ActivatePlatform()
    {
        Debug.Log("Both pressure pads activated! Starting moving platform.");
        
        if (targetPlatform != null)
        {
            targetPlatform.enabled = true;
        }
    }
}