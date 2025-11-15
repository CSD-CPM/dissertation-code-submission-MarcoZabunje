using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class DoorLoader : MonoBehaviour
{
    [Header("Scene To Load")]
    public string sceneName = "Level2_LivingRoom";
    
    [Header("Clue Requirements")]
    public DualClueManager clueManager;
    public bool requireAllClues = true;
    
    [Header("Visual Feedback")]
    public SpriteRenderer doorSprite; // The door's sprite
    public Color lockedColor = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray/dim
    public Color unlockedColor = Color.white; // Bright/normal
    public GameObject glowEffect; // Optional: particle effect or glow sprite
    
    [Header("Transition")]
    public float fadeDuration = 1f;
    public Color fadeColor = Color.black;
    
    private bool isTransitioning = false;
    private bool wasUnlocked = false;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
        
        if (clueManager == null)
        {
            clueManager = FindObjectOfType<DualClueManager>();
        }
        
        if (doorSprite == null)
        {
            doorSprite = GetComponent<SpriteRenderer>();
        }
        
        // Start locked
        UpdateDoorAppearance(false);
        
        if (glowEffect != null)
        {
            glowEffect.SetActive(false);
        }
    }

    void Update()
    {
        // Check if door just became unlocked
        bool isUnlocked = CanEnter();
        
        if (isUnlocked && !wasUnlocked)
        {
            // Door just unlocked!
            UpdateDoorAppearance(true);
            Debug.Log("Door is now UNLOCKED! Walk through to continue.");
        }
        
        wasUnlocked = isUnlocked;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isTransitioning)
        {
            if (CanEnter())
            {
                Debug.Log("Player entering door - loading next level!");
                StartCoroutine(LoadSceneSmooth());
            }
            else
            {
                Debug.Log("Door is locked - investigate the room first.");
            }
        }
    }

    bool CanEnter()
    {
        if (!requireAllClues) return true;
        if (clueManager == null) return true;
        
        return clueManager.AllCluesFound();
    }

    void UpdateDoorAppearance(bool unlocked)
    {
        if (doorSprite != null)
        {
            doorSprite.color = unlocked ? unlockedColor : lockedColor;
        }
        
        if (glowEffect != null)
        {
            glowEffect.SetActive(unlocked);
        }
    }

    IEnumerator LoadSceneSmooth()
    {
        isTransitioning = true;
        
        if (mainCamera != null)
        {
            float elapsed = 0f;
            Color originalBG = mainCamera.backgroundColor;
            
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / fadeDuration;
                mainCamera.backgroundColor = Color.Lerp(originalBG, fadeColor, t);
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(fadeDuration);
        }
        
        SceneManager.LoadScene(sceneName);
    }
}