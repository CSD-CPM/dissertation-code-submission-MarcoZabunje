using UnityEngine;

namespace ReunionInTheDark.Player
{
    /// <summary>
    /// Player 1: WASD + Space | Player 2: Arrow Keys + Right Shift
    /// </summary>
    public class PlayerInput : MonoBehaviour
    {
        private int playerNumber = 1;
        
        // Input state
        private bool jumpPressed;
        private bool jumpReleased;
        private float horizontal;
        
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
            if (playerNumber == 1)
            {
                
                horizontal = Input.GetAxisRaw("Horizontal"); // A/D keys
                jumpPressed = Input.GetKeyDown(KeyCode.Space);
                jumpReleased = Input.GetKeyUp(KeyCode.Space);
                
                // Alternative keys for consistency
                if (Input.GetKey(KeyCode.A)) horizontal = -1f;
                if (Input.GetKey(KeyCode.D)) horizontal = 1f;
            }
            else if (playerNumber == 2)
            {
               
                horizontal = 0f;
                if (Input.GetKey(KeyCode.LeftArrow)) horizontal = -1f;
                if (Input.GetKey(KeyCode.RightArrow)) horizontal = 1f;
                
                jumpPressed = Input.GetKeyDown(KeyCode.RightShift);
                jumpReleased = Input.GetKeyUp(KeyCode.RightShift);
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
            if (playerNumber == 1)
                return Input.GetKeyDown(KeyCode.E);
            else
                return Input.GetKeyDown(KeyCode.RightControl);
        }
        
        public bool GetFlashlightInput()
        {
            if (playerNumber == 1)
                return Input.GetKey(KeyCode.F);
            else
                return false; 
        }
    }
}