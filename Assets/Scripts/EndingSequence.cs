using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class EndingSequence : MonoBehaviour
{
    [Header("Comic Display")]
    public Image comicImage;
    public float comicDisplayTime = 15f;
    public bool allowSkipComic = true;
    
    [Header("To Be Continued")]
    public GameObject blackPanel;
    public TextMeshProUGUI continueText; 
    public float fadeInDuration = 2f;
    public float textDisplayDuration = 4f;
    
    [Header("Restart")]
    public string restartScene = "Level1_Room";
    public bool allowRestart = true;
    
    private float timer = 0f;
    private bool showingComic = true;

    void Start()
    {
        // Show comic first, hide text panel
        comicImage.gameObject.SetActive(true);
        blackPanel.SetActive(false);
    }

    void Update()
    {
        if (showingComic)
        {
            timer += Time.deltaTime;
            
            // Skip comic with any key
            if (allowSkipComic && (Input.anyKeyDown || Input.GetMouseButtonDown(0)))
            {
                ShowToBeContinued();
            }
            
            // Auto-advance after time
            if (timer >= comicDisplayTime)
            {
                ShowToBeContinued();
            }
        }
    }
    
    void ShowToBeContinued()
    {
        if (!showingComic) return;
        
        showingComic = false;
        comicImage.gameObject.SetActive(false);
        StartCoroutine(ToBeContinuedSequence());
    }
    
    IEnumerator ToBeContinuedSequence()
    {
        // Show black panel
        blackPanel.SetActive(true);
        
        // Start with invisible text
        continueText.text = "To Be Continued...";
        Color color = continueText.color;
        color.a = 0f;
        continueText.color = color;
        
        yield return new WaitForSeconds(1f);
        
        // Fade in text
        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, elapsed / fadeInDuration);
            continueText.color = color;
            yield return null;
        }
        
        // Display
        yield return new WaitForSeconds(textDisplayDuration);
        
        // Show restart option
        if (allowRestart)
        {
            continueText.text = "To Be Continued...\n\nPress Any Key to Restart";
            
            // Wait for input
            while (!Input.anyKeyDown && !Input.GetMouseButtonDown(0))
            {
                yield return null;
            }
            
            SceneManager.LoadScene(restartScene);
        }
        else
        {
            continueText.text = "To Be Continued...\n\nThank you for playing!";
            yield return new WaitForSeconds(2f);
            Application.Quit();
        }
    }
}