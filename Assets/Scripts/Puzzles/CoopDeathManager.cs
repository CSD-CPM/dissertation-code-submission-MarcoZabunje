using UnityEngine;
using MoreMountains.CorgiEngine;
using UnityEngine.SceneManagement;

public class CoopDeathManager : MonoBehaviour
{
    [Header("Player References")]
    public GameObject player1;
    public GameObject player2;
    public Health player1Health;
    public Health player2Health;

    [Header("Checkpoint")]
    public Transform currentCheckpoint;

    [Header("Settings")]
    public float respawnDelay = 2f;
    public bool resetFacingDirection = true;
    public bool faceRight = true; // Direction to face on respawn

    private bool isRespawning = false;
    private float respawnTimer = 0f;
    private bool player1WasAlive = true;
    private bool player2WasAlive = true;

    void Update()
    {
        if (player1Health == null || player2Health == null)
            return;

        // Handle respawn timer
        if (isRespawning)
        {
            respawnTimer -= Time.deltaTime;
            if (respawnTimer <= 0f)
            {
                DoRespawn();
                isRespawning = false;
            }
            return;
        }

        // Check if either player died
        bool player1Alive = player1Health.CurrentHealth > 0;
        bool player2Alive = player2Health.CurrentHealth > 0;

        // If player 1 just died
        if (player1WasAlive && !player1Alive)
        {
            Debug.Log("Player 1 died! Starting respawn...");
            StartRespawn();
        }

        // If player 2 just died
        if (player2WasAlive && !player2Alive)
        {
            Debug.Log("Player 2 died! Starting respawn...");
            StartRespawn();
        }

        player1WasAlive = player1Alive;
        player2WasAlive = player2Alive;
    }

    void StartRespawn()
    {
        if (isRespawning) return;
        
        isRespawning = true;
        respawnTimer = respawnDelay;
        
        Debug.Log("Respawn will happen in " + respawnDelay + " seconds at: " + currentCheckpoint.name);
    }

    void DoRespawn()
    {
        Debug.Log("=== RESPAWNING BOTH PLAYERS ===");

        if (currentCheckpoint == null)
        {
            Debug.LogError("NO CHECKPOINT SET! Reloading scene instead.");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        Vector3 spawnPos = currentCheckpoint.position;
        Vector3 player1SpawnPos = spawnPos + new Vector3(-1f, 0, 0);
        Vector3 player2SpawnPos = spawnPos + new Vector3(1f, 0, 0);

        // Respawn Player 1
        RespawnPlayer(player1, player1Health, player1SpawnPos, "Player 1");

        // Respawn Player 2
        RespawnPlayer(player2, player2Health, player2SpawnPos, "Player 2");

        // Reset alive tracking
        player1WasAlive = true;
        player2WasAlive = true;
    }

    void RespawnPlayer(GameObject player, Health health, Vector3 spawnPos, string playerName)
    {
        if (player == null) return;

        if (health != null)
        {
            health.CurrentHealth = health.MaximumHealth;
            health.Revive();
        }

        // SET POSITION AFTER REVIVE
        player.transform.position = spawnPos;

        // Reset velocity
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Re-enable controller
        CorgiController controller = player.GetComponent<CorgiController>();
        if (controller != null)
        {
            controller.enabled = true;
        }

        // Reset facing direction
        if (resetFacingDirection)
        {
            Character character = player.GetComponent<Character>();
            if (character != null)
            {
                character.Face(faceRight ? Character.FacingDirections.Right : Character.FacingDirections.Left);
            }
        }

        Debug.Log(playerName + " respawned at checkpoint: " + currentCheckpoint.name);
    }

    public void SetCheckpoint(Transform checkpoint)
    {
        currentCheckpoint = checkpoint;
        Debug.Log("Checkpoint updated to: " + checkpoint.name);
    }
}