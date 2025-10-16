using UnityEngine;
using System.Collections.Generic;

public class CoopPushRequired : MonoBehaviour
{
    private Rigidbody2D rb;
    private Dictionary<string, float> playerLastSeen = new Dictionary<string, float>();
    
    [Header("Push Settings")]
    public float singlePlayerDrag = 500f;
    public float twoPlayerDrag = 10f;
    public bool requiresBothPlayers = true;
    public float playerTimeout = 0.5f; // How long to remember a player after they stop touching
    
    [Header("Visual Feedback")]
    public bool changeColorWhenReady = true;
    public Color notReadyColor = new Color(0.7f, 0.7f, 0.7f, 1f);
    public Color readyColor = Color.white;
    
    private SpriteRenderer spriteRenderer;
    private float originalMass;
    private bool wasUnlocked = false;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (rb == null)
        {
            Debug.LogError($"No Rigidbody2D found!");
            enabled = false;
            return;
        }
        
        originalMass = rb.mass;
        
        if (requiresBothPlayers)
        {
            rb.linearDamping = singlePlayerDrag;
            UpdateVisuals(false);
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            string playerName = collision.gameObject.name;
            playerLastSeen[playerName] = Time.time;
            Debug.Log($"[COOP] {playerName} started pushing");
        }
    }
    
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            string playerName = collision.gameObject.name;
            playerLastSeen[playerName] = Time.time;
        }
    }
    
    void Update()
    {
        if (!requiresBothPlayers) return;
        
        // Remove players who haven't touched in a while
        List<string> toRemove = new List<string>();
        foreach (var kvp in playerLastSeen)
        {
            if (Time.time - kvp.Value > playerTimeout)
            {
                toRemove.Add(kvp.Key);
                Debug.Log($"[COOP] {kvp.Key} timed out");
            }
        }
        
        foreach (string key in toRemove)
        {
            playerLastSeen.Remove(key);
        }
        
        // Check if we have enough players
        int activePlayerCount = playerLastSeen.Count;
        bool shouldUnlock = activePlayerCount >= 2;
        
        if (shouldUnlock != wasUnlocked)
        {
            wasUnlocked = shouldUnlock;
            
            if (shouldUnlock)
            {
                rb.linearDamping = twoPlayerDrag;
                rb.mass = originalMass;
                UpdateVisuals(true);
                Debug.Log($"[COOP] UNLOCKED! {activePlayerCount} players pushing!");
            }
            else
            {
                rb.linearDamping = singlePlayerDrag;
                rb.mass = originalMass * 10;
                rb.linearVelocity = Vector2.zero;
                UpdateVisuals(false);
                Debug.Log($"[COOP] LOCKED! Only {activePlayerCount} player(s)");
            }
        }
    }
    
    void UpdateVisuals(bool ready)
    {
        if (!changeColorWhenReady || spriteRenderer == null) return;
        spriteRenderer.color = ready ? readyColor : notReadyColor;
    }
}