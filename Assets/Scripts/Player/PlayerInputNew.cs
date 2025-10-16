using UnityEngine;
using UnityEngine.InputSystem;

namespace ReunionInTheDark.Player
{
    /// <summary>
    /// Handles input for two-player local co-op using Unity's new Input System
    /// Player 1: WASD + Space | Player 2: Arrow Keys + Right Shift
    /// </summary>
    public class PlayerInputNew : MonoBehaviour
    {
        private int playerNumber = 1;
        
        // Input state
        private bool jumpPressed;
        private bool jumpReleased;
        private float horizontal;
        
        // Input System references
        private Keyboard keyboard;
        
        private void Awake()
        {
            keyboard = Keyboard.current;
        }
        
        public void SetPlayerNumber(int number)
        {
            playerNumber = number;
        }
        
        private void Update()
        {
            HandleInput();
        }
        
        private void HandleInput()
        {
            if (keyboard == null) return;
            
            if (playerNumber == 1)
            {
                // Player 1 (Mira) - WASD + Space
                horizontal = 0f;
                if (keyboard.aKey.isPressed) horizontal = -1f;
                if (keyboard.dKey.isPressed) horizontal = 1f;
                
                jumpPressed = keyboard.spaceKey.wasPressedThisFrame;
                jumpReleased = keyboard.spaceKey.wasReleasedThisFrame;
            }
            else if (playerNumber == 2)
            {
                // Player 2 (Aleks) - Arrow Keys + Right Shift
                horizontal = 0f;
                if (keyboard.leftArrowKey.isPressed) horizontal = -1f;
                if (keyboard.rightArrowKey.isPressed) horizontal = 1f;
                
                jumpPressed = keyboard.rightShiftKey.wasPressedThisFrame;
                jumpReleased = keyboard.rightShiftKey.wasReleasedThisFrame;
            }
        }
        
        public float GetHorizontalInput()
        {
            return horizontal;
        }
        
        public bool GetJumpInput()
        {
            return jumpPressed;
        }
        
        public bool GetJumpInputUp()
        {
            return jumpReleased;
        }
        
        public bool GetInteractInput()
        {
            if (keyboard == null) return false;
            
            if (playerNumber == 1)
                return keyboard.eKey.wasPressedThisFrame;
            else
                return keyboard.rightCtrlKey.wasPressedThisFrame;
        }
        
        public bool GetFlashlightInput()
        {
            if (keyboard == null) return false;
            
            if (playerNumber == 1)
                return keyboard.fKey.isPressed;
            else
                return false; // Only Player 1 has flashlight
        }
    }
}