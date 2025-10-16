using UnityEngine;
using MoreMountains.CorgiEngine;

public class CheckpointUpdater : MonoBehaviour
{
    private CoopDeathManager deathManager;
    private CheckPoint checkPoint;

    void Start()
    {
        deathManager = FindObjectOfType<CoopDeathManager>();
        checkPoint = GetComponent<CheckPoint>();
        
        if (deathManager == null)
        {
            Debug.LogError("No CoopDeathManager found in scene!");
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (deathManager != null)
            {
                deathManager.SetCheckpoint(this.transform);
                Debug.Log("Checkpoint updated: " + gameObject.name);
            }
        }
    }
}