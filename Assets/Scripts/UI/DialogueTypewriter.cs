using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DialogueTypewriter : MonoBehaviour
{
    private Text textComponent;
    private Coroutine typingCoroutine;
    private string originalText;
    
    [Header("Typewriter Settings")]
    public float letterDelay = 0.03f;
    
    void Awake()
    {
        textComponent = GetComponent<Text>();
    }
    
    void OnEnable()
    {
        // Store the original text when enabled
        if (textComponent != null)
        {
            originalText = textComponent.text;
            StartTyping();
        }
    }
    
    public void StartTyping()
    {
        if (!string.IsNullOrEmpty(originalText))
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            typingCoroutine = StartCoroutine(TypeText());
        }
    }
    
    IEnumerator TypeText()
    {
        textComponent.text = "";
        
        foreach (char letter in originalText)
        {
            textComponent.text += letter;
            yield return new WaitForSeconds(letterDelay);
        }
    }
    
    void OnDisable()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
    }
}
