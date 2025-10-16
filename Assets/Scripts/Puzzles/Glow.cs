using UnityEngine;
using System.Collections;
using MoreMountains.CorgiEngine;

public class Glow : MonoBehaviour
{
    public GameObject glowChild;
    public float glowDuration = 5f;
    
    private ButtonActivated buttonComponent;
    private bool isGlowing = false;
    
    void Start()
    {
        if(glowChild) 
            glowChild.SetActive(false);
            
        // Get the ButtonActivated component
        buttonComponent = GetComponent<ButtonActivated>();
        if(buttonComponent != null)
        {
            // Subscribe to button activation
            buttonComponent.OnActivation.AddListener(OnButtonActivated);
        }
        
        Debug.Log($"[GLOW] Initialized on {gameObject.name}");
    }
    
    void OnButtonActivated()
    {
        if(!isGlowing)
            StartCoroutine(ShowGlow());
    }
    
    IEnumerator ShowGlow()
    {
        isGlowing = true;
        if(glowChild) glowChild.SetActive(true);
        
        Debug.Log($"[GLOW] {gameObject.name} glowing for {glowDuration} seconds");
        
        yield return new WaitForSeconds(glowDuration);
        
        if(glowChild) glowChild.SetActive(false);
        isGlowing = false;
    }
}