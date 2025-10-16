using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SimpleTypewriter : MonoBehaviour
{
    private Text textComponent;
    private string fullText;
    private string currentText = "";
    
    [Header("Typewriter Settings")]
    public float letterDelay = 0.05f;
    public bool playOnEnable = true;
    
    void OnEnable()
    {
        textComponent = GetComponent<Text>();
        if (playOnEnable && textComponent != null)
        {
            fullText = textComponent.text;
            StartCoroutine(TypeText());
        }
    }
    
    IEnumerator TypeText()
    {
        textComponent.text = "";
        foreach (char letter in fullText.ToCharArray())
        {
            currentText += letter;
            textComponent.text = currentText;
            yield return new WaitForSeconds(letterDelay);
        }
    }
    
    public void ResetText()
    {
        currentText = "";
        if (textComponent != null)
        {
            textComponent.text = "";
        }
    }
}
