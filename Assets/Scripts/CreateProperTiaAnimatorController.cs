using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public static class CreateProperTiaAnimatorController
{
    public static void Execute()
    {
        #if UNITY_EDITOR
        // Delete the corrupted controller
        string controllerPath = "Assets/Animations/TiaAnimController.controller";
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath) != null)
        {
            AssetDatabase.DeleteAsset(controllerPath);
            Debug.Log("Deleted corrupted animator controller");
        }
        
        // Create a new Animator Controller
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        
        // Add parameters that Corgi Engine uses
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("xSpeed", AnimatorControllerParameterType.Float);
        controller.AddParameter("ySpeed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Idle", AnimatorControllerParameterType.Bool);
        
        // Load the animation clips
        AnimationClip idleClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animations/TiaIdle.anim");
        AnimationClip walkClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animations/TiaWalk.anim");
        
        // Get the root state machine
        AnimatorStateMachine rootStateMachine = controller.layers[0].stateMachine;
        
        // Create Idle state
        AnimatorState idleState = rootStateMachine.AddState("Idle");
        if (idleClip != null)
        {
            idleState.motion = idleClip;
        }
        
        // Create Walking state
        AnimatorState walkState = rootStateMachine.AddState("Walking");
        if (walkClip != null)
        {
            walkState.motion = walkClip;
            walkState.speed = 0.4f; // Slow down the walk animation
        }
        
        // Set Idle as default state
        rootStateMachine.defaultState = idleState;
        
        // Create transitions
        // Idle to Walking (when Speed > 0.1)
        AnimatorStateTransition idleToWalk = idleState.AddTransition(walkState);
        idleToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        idleToWalk.hasExitTime = false;
        idleToWalk.duration = 0.1f;
        
        // Walking to Idle (when Speed < 0.1)
        AnimatorStateTransition walkToIdle = walkState.AddTransition(idleState);
        walkToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        walkToIdle.hasExitTime = false;
        walkToIdle.duration = 0.1f;
        
        // Save the controller
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        
        Debug.Log("✅ Created new TiaAnimController with proper states and transitions!");
        
        // Assign it to Player2_Tia
        GameObject player2 = GameObject.Find("Player2_Tia");
        if (player2 != null)
        {
            Animator animator = player2.GetComponent<Animator>();
            if (animator != null)
            {
                animator.runtimeAnimatorController = controller;
                Debug.Log("✅ Assigned new controller to Player2_Tia!");
            }
        }
        #endif
    }
}