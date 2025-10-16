using UnityEngine;
using MoreMountains.CorgiEngine;

[RequireComponent(typeof(Character))]
public class TiaAnimationSetup : MonoBehaviour
{
    void Start()
    {
        // Get components on this GameObject
        Character character = GetComponent<Character>();
        
        // Find the Model child
        Transform modelTransform = transform.Find("Model");
        if (modelTransform == null)
        {
            Debug.LogError("Model child not found on " + gameObject.name);
            return;
        }
        
        // Get the Animator from Model
        Animator modelAnimator = modelTransform.GetComponent<Animator>();
        if (modelAnimator == null)
        {
            Debug.LogError("Animator not found on Model child");
            return;
        }
        
        // Set the references
        character.CharacterAnimator = modelAnimator;
        character.CharacterModel = modelTransform.gameObject;
        character.CanFlip = true;
        character.FlipModelOnDirectionChange = true;
        character.ModelFlipValue = new Vector3(-1, 1, 1);
        
        // Make sure the controller is assigned
        if (modelAnimator.runtimeAnimatorController == null)
        {
            Debug.LogWarning("No animator controller assigned to Model's Animator!");
        }
        else
        {
            Debug.Log("Tia animation setup complete! Controller: " + modelAnimator.runtimeAnimatorController.name);
        }
    }
}
