using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PortalSceneLoader : MonoBehaviour
{
    [Header("Scene Settings")]
    public string nextSceneName = "Level3_Platform";
    
    [Header("Requirements")]
    public bool requireBothPlayers = true;
    public float loadDelay = 1f; // Small delay for effect
    
    private bool player1Inside = false;
    private bool player2Inside = false;
    private bool isLoading = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading) return;
        
        if (other.CompareTag("Player"))
        {
            // Check which player entered
            if (other.gameObject.name.Contains("Jovan") || other.gameObject.name.Contains("Player1"))
            {
                player1Inside = true;
                Debug.Log("[PORTAL] Player 1 (Jovan) entered portal");
            }
            else if (other.gameObject.name.Contains("Tia") || other.gameObject.name.Contains("Player2"))
            {
                player2Inside = true;
                Debug.Log("[PORTAL] Player 2 (Tia) entered portal");
            }
            
            CheckLoadConditions();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (isLoading) return;
        
        if (other.CompareTag("Player"))
        {
            if (other.gameObject.name.Contains("Jovan") || other.gameObject.name.Contains("Player1"))
            {
                player1Inside = false;
                Debug.Log("[PORTAL] Player 1 left portal");
            }
            else if (other.gameObject.name.Contains("Tia") || other.gameObject.name.Contains("Player2"))
            {
                player2Inside = false;
                Debug.Log("[PORTAL] Player 2 left portal");
            }
        }
    }

    void CheckLoadConditions()
    {
        if (isLoading) return;
        
        // Check if conditions are met
        bool shouldLoad = false;
        
        if (requireBothPlayers)
        {
            shouldLoad = player1Inside && player2Inside;
        }
        else
        {
            shouldLoad = player1Inside || player2Inside;
        }
        
        if (shouldLoad)
        {
            StartCoroutine(LoadNextScene());
        }
    }

    IEnumerator LoadNextScene()
    {
        isLoading = true;
        Debug.Log($"[PORTAL] Loading scene: {nextSceneName} in {loadDelay} seconds...");
        
        yield return new WaitForSeconds(loadDelay);
        
        Debug.Log($"[PORTAL] Loading {nextSceneName} now!");
        SceneManager.LoadScene(nextSceneName);
    }
}