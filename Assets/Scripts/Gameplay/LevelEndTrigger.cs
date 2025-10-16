using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelEndTrigger : MonoBehaviour
{
    [Header("Level Completion")]
    public string nextSceneName = "Level2";
    public bool requireBothPlayers = true;
    
    [Header("Visual Feedback")]
    public GameObject activationEffect;
    public Color activeColor = Color.green;
    private SpriteRenderer spriteRenderer;
    
    private bool player1Inside = false;
    private bool player2Inside = false;
    private bool levelCompleted = false;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (activationEffect != null)
            activationEffect.SetActive(false);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var character = other.GetComponent<MoreMountains.CorgiEngine.Character>();
            if (character != null)
            {
                if (character.PlayerID == "Player1")
                    player1Inside = true;
                else if (character.PlayerID == "Player2")
                    player2Inside = true;
                
                CheckLevelCompletion();
            }
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var character = other.GetComponent<MoreMountains.CorgiEngine.Character>();
            if (character != null)
            {
                if (character.PlayerID == "Player1")
                    player1Inside = false;
                else if (character.PlayerID == "Player2")
                    player2Inside = false;
                
                UpdateVisuals();
            }
        }
    }
    
    void CheckLevelCompletion()
    {
        bool canComplete = requireBothPlayers ? (player1Inside && player2Inside) : (player1Inside || player2Inside);
        
        UpdateVisuals();
        
        if (canComplete && !levelCompleted)
        {
            levelCompleted = true;
            StartCoroutine(CompleteLevel());
        }
    }
    
    void UpdateVisuals()
    {
        bool bothPlayersPresent = player1Inside && player2Inside;
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = bothPlayersPresent ? activeColor : Color.white;
        }
        
        if (activationEffect != null)
        {
            activationEffect.SetActive(bothPlayersPresent);
        }
    }
    
    IEnumerator CompleteLevel()
    {
        Debug.Log("Level Complete! Both players reached the exit.");
        
        // Add any completion effects here
        yield return new WaitForSeconds(1.5f);
        
        // Load next scene
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.Log("No next scene specified. Game Complete!");
        }
    }
}
