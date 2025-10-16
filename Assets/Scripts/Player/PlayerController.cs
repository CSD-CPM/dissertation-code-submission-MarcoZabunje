using UnityEngine;
using System.Collections;

namespace ReunionInTheDark.Player
{
    /// <summary>
    /// Production-grade 2D platformer controller with precise physics and animation
    /// Designed for tight, responsive controls with cooperative gameplay support
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Configuration")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float jumpForce = 12f;
        [SerializeField] private float airControlMultiplier = 0.8f;
        [SerializeField] private float coyoteTime = 0.15f;
        [SerializeField] private float jumpBufferTime = 0.1f;
        
        [Header("Physics Settings")]
        [SerializeField] private float gravityScale = 2.5f;
        [SerializeField] private float fallMultiplier = 2.5f;
        [SerializeField] private float lowJumpMultiplier = 2f;
        [SerializeField] private float groundDrag = 5f;
        [SerializeField] private float airDrag = 1f;
        
        [Header("Ground Detection")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.2f;
        [SerializeField] private LayerMask groundLayerMask = 1;
        
        [Header("Player Settings")]
        [SerializeField] private int playerNumber = 1;
        [SerializeField] private Color playerColor = Color.white;
        [SerializeField] private bool debugMode = false;
        
        [Header("Animation")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private ParticleSystem jumpParticles;
        [SerializeField] private ParticleSystem landParticles;
        
        // Component references
        private Rigidbody2D rb;
        private Animator animator;
        private Collider2D playerCollider;
        
        // Input handling
        private PlayerInputNew inputHandler;
        private bool inputEnabled = true;
        
        // Movement state
        private float horizontalInput;
        private bool jumpInput;
        private bool jumpInputReleased;
        
        // Physics state
        private bool isGrounded;
        private bool wasGrounded;
        private float coyoteTimeCounter;
        private float jumpBufferCounter;
        private bool canDoubleJump;
        private bool hasUsedDoubleJump;
        
        // Animation state
        private bool facingRight = true;
        private Vector2 lastVelocity;
        
        // Public properties
        public int PlayerNumber => playerNumber;
        public bool IsGrounded => isGrounded;
        public Vector2 Velocity => rb.linearVelocity;
        public bool IsFacingRight => facingRight;
        
        // Events
        public System.Action<int> OnPlayerJump;
        public System.Action<int> OnPlayerLand;
        public System.Action<int, float> OnPlayerMove;
        
        private void Awake()
        {
            InitializeComponents();
            SetupPhysics();
        }
        
        private void Start()
        {
            InitializePlayer();
        }
        
        private void InitializeComponents()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            playerCollider = GetComponent<Collider2D>();
            
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
                
            // Create ground check if not assigned
            if (groundCheck == null)
            {
                GameObject groundCheckObj = new GameObject("GroundCheck");
                groundCheckObj.transform.SetParent(transform);
                groundCheckObj.transform.localPosition = new Vector3(0, -0.5f, 0);
                groundCheck = groundCheckObj.transform;
            }
            
            // Initialize input handler
            inputHandler = gameObject.AddComponent<PlayerInputNew>();
        }
        
        private void SetupPhysics()
        {
            rb.gravityScale = gravityScale;
            rb.linearDamping = groundDrag;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
        
        private void InitializePlayer()
        {
            SetPlayerNumber(playerNumber);
            ApplyPlayerColor();
            
            if (debugMode)
                UnityEngine.Debug.Log($"[PlayerController] Player {playerNumber} initialized");
        }
        
        public void SetPlayerNumber(int number)
        {
            playerNumber = number;
            inputHandler.SetPlayerNumber(number);
            
            // Set player-specific colors
            switch (number)
            {
                case 1:
                    playerColor = new Color(0.2f, 0.6f, 1f); // Blue for Mira
                    break;
                case 2:
                    playerColor = new Color(1f, 0.4f, 0.2f); // Orange for Aleks
                    break;
            }
            
            ApplyPlayerColor();
        }
        
        private void ApplyPlayerColor()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(Color.white, playerColor, 0.3f);
            }
        }
        
        public void SetInputEnabled(bool enabled)
        {
            inputEnabled = enabled;
            
            if (!enabled)
            {
                horizontalInput = 0f;
                jumpInput = false;
                jumpInputReleased = false;
            }
        }
        
        private void Update()
        {
            if (!inputEnabled) return;
            
            HandleInput();
            UpdateTimers();
            HandleAnimations();
        }
        
        private void FixedUpdate()
        {
            CheckGrounded();
            ApplyMovement();
            ApplyPhysics();
        }
        
        private void HandleInput()
        {
            // Get input from PlayerInput component
            horizontalInput = inputHandler.GetHorizontalInput();
            jumpInput = inputHandler.GetJumpInput();
            jumpInputReleased = inputHandler.GetJumpInputUp();
            
            // Jump buffering
            if (jumpInput)
                jumpBufferCounter = jumpBufferTime;
        }
        
        private void UpdateTimers()
        {
            // Coyote time
            if (isGrounded)
                coyoteTimeCounter = coyoteTime;
            else
                coyoteTimeCounter -= Time.deltaTime;
                
            // Jump buffer
            if (jumpBufferCounter > 0)
                jumpBufferCounter -= Time.deltaTime;
        }
        
        private void CheckGrounded()
        {
            wasGrounded = isGrounded;
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayerMask);
            
            // Reset double jump when grounded
            if (isGrounded && !wasGrounded)
            {
                hasUsedDoubleJump = false;
                canDoubleJump = true;
                
                OnPlayerLand?.Invoke(playerNumber);
                PlayLandEffect();
            }
        }
        
        private void ApplyMovement()
        {
            HandleHorizontalMovement();
            HandleJumping();
        }
        
        private void HandleHorizontalMovement()
        {
            float targetSpeed = horizontalInput * moveSpeed;
            float speedDifference = targetSpeed - rb.linearVelocity.x;
            
            // Apply air control multiplier
            if (!isGrounded)
                speedDifference *= airControlMultiplier;
            
            // Calculate force based on whether we're accelerating or decelerating
            float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? 
                (isGrounded ? 10f : 7f) : (isGrounded ? 15f : 8f);
            
            float movement = speedDifference * accelRate;
            
            rb.AddForce(Vector2.right * movement, ForceMode2D.Force);
            
            // Handle sprite flipping
            if (horizontalInput > 0 && !facingRight)
                Flip();
            else if (horizontalInput < 0 && facingRight)
                Flip();
                
            OnPlayerMove?.Invoke(playerNumber, Mathf.Abs(horizontalInput));
        }
        
        private void HandleJumping()
        {
            bool canCoyoteJump = coyoteTimeCounter > 0f;
            bool canBufferJump = jumpBufferCounter > 0f;
            
            // Regular jump
            if (canBufferJump && (isGrounded || canCoyoteJump))
            {
                PerformJump(jumpForce);
                jumpBufferCounter = 0f;
                coyoteTimeCounter = 0f;
            }
            // Double jump
            else if (canBufferJump && canDoubleJump && !hasUsedDoubleJump && !isGrounded)
            {
                PerformJump(jumpForce * 0.9f); // Slightly weaker double jump
                hasUsedDoubleJump = true;
                canDoubleJump = false;
                jumpBufferCounter = 0f;
            }
            
            // Variable jump height
            if (jumpInputReleased && rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
            }
        }
        
        private void PerformJump(float force)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); // Reset Y velocity
            rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
            
            OnPlayerJump?.Invoke(playerNumber);
            PlayJumpEffect();
        }
        
        private void ApplyPhysics()
        {
            // Enhanced falling
            if (rb.linearVelocity.y < 0)
            {
                rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
            }
            else if (rb.linearVelocity.y > 0 && !jumpInput)
            {
                rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
            }
            
            // Apply appropriate drag
            rb.linearDamping = isGrounded ? groundDrag : airDrag;
        }
        
        private void HandleAnimations()
        {
            if (animator == null) return;
            
            // TODO: Set animation parameters when animator controller has the correct parameters
            // animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
            // animator.SetFloat("VelocityY", rb.linearVelocity.y);
            // animator.SetBool("IsGrounded", isGrounded);
            // animator.SetBool("IsMoving", Mathf.Abs(horizontalInput) > 0.1f);
            
            lastVelocity = rb.linearVelocity;
        }
        
        private void Flip()
        {
            facingRight = !facingRight;
            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = !facingRight;
            }
        }
        
        private void PlayJumpEffect()
        {
            if (jumpParticles != null)
            {
                jumpParticles.transform.position = groundCheck.position;
                jumpParticles.Play();
            }
        }
        
        private void PlayLandEffect()
        {
            if (landParticles != null)
            {
                landParticles.transform.position = groundCheck.position;
                landParticles.Play();
            }
        }
        
        // Public methods for external control
        public void AddForce(Vector2 force, ForceMode2D mode = ForceMode2D.Impulse)
        {
            rb.AddForce(force, mode);
        }
        
        public void SetVelocity(Vector2 velocity)
        {
            rb.linearVelocity = velocity;
        }
        
        public void ResetPlayer()
        {
            rb.linearVelocity = Vector2.zero;
            hasUsedDoubleJump = false;
            canDoubleJump = true;
            coyoteTimeCounter = 0f;
            jumpBufferCounter = 0f;
        }
        
        // Debug visualization
        private void OnDrawGizmosSelected()
        {
            if (groundCheck != null)
            {
                Gizmos.color = isGrounded ? Color.green : Color.red;
                Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
            }
        }
        
        private void OnValidate()
        {
            // Ensure reasonable values in inspector
            moveSpeed = Mathf.Max(0f, moveSpeed);
            jumpForce = Mathf.Max(0f, jumpForce);
            coyoteTime = Mathf.Max(0f, coyoteTime);
            jumpBufferTime = Mathf.Max(0f, jumpBufferTime);
            groundCheckRadius = Mathf.Max(0.1f, groundCheckRadius);
        }
    }
}