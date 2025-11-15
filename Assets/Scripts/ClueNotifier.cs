using UnityEngine;
using MoreMountains.CorgiEngine;

public class ClueNotifier : MonoBehaviour
{
    [Header("Setup")]
    public DualClueManager clueManager;
    public enum ClueType { Note, Bed }
    public ClueType clueType;
    
    private DialogueZone dialogueZone;
    private bool hasNotified = false;

    void Start()
    {
        dialogueZone = GetComponent<DialogueZone>();
        
        if (clueManager == null)
        {
            clueManager = FindObjectOfType<DualClueManager>();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasNotified)
        {
            NotifyClueRead();
        }
    }

    void NotifyClueRead()
    {
        if (hasNotified || clueManager == null) return;
        
        hasNotified = true;
        
        if (clueType == ClueType.Note)
        {
            clueManager.OnNoteRead();
            Debug.Log("Notified: Note read");
        }
        else if (clueType == ClueType.Bed)
        {
            clueManager.OnBedRead();
            Debug.Log("Notified: Bed read");
        }
    }
}