using UnityEngine;
using System.Collections;

namespace ReunionInTheDark.Puzzles
{
    /// <summary>
    /// Base class for all cooperative puzzles requiring both players
    /// Production-ready framework with visual feedback and audio cues
    /// </summary>
    public abstract class CooperativePuzzle : MonoBehaviour
    {
        [Header("Puzzle Configuration")]
        [SerializeField] protected bool requiresBothPlayers = true;
        [SerializeField] protected float activationRange = 3f;
        [SerializeField] protected bool puzzleCompleted = false;
        [SerializeField] protected bool debugMode = false;
        
        [Header("Visual Feedback")]
        [SerializeField] protected Color activeColor = Color.green;
        [SerializeField] protected Color inactiveColor = Color.red;
        [SerializeField] protected Color completedColor = Color.gold;
        [SerializeField] protected GameObject completionEffect;
        
        [Header("Audio")]
        [SerializeField] protected AudioClip activationSound;
        [SerializeField] protected AudioClip successSound;
        [SerializeField] protected AudioClip failureSound;
        [SerializeField] protected AudioSource audioSource;
        
        // Player tracking
        protected bool player1InRange = false;
        protected bool player2InRange = false;
        protected GameObject player1Object;
        protected GameObject player2Object;
        
        // State management
        protected bool puzzleActive = false;
        protected Coroutine puzzleCoroutine;
        
        // Events
        public System.Action<CooperativePuzzle> OnPuzzleCompleted;
        public System.Action<CooperativePuzzle> OnPuzzleActivated;
        public System.Action<CooperativePuzzle> OnPuzzleDeactivated;
        
        public bool IsCompleted => puzzleCompleted;
        public bool IsActive => puzzleActive;
        public bool BothPlayersPresent => player1InRange && player2InRange;
        
        protected virtual void Awake()
        {
            InitializePuzzle();
        }
        
        protected virtual void Start()
        {
            SetupPuzzle();
        }
        
        protected virtual void InitializePuzzle()
        {
            // Setup audio source
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();
                
            audioSource.playOnAwake = false;
            audioSource.volume = 0.7f;
        }
        
        protected virtual void SetupPuzzle()
        {
            // Override in derived classes for specific setup
        }
        
        protected virtual void Update()
        {
            if (puzzleCompleted) return;
            
            CheckPlayerProximity();
            UpdatePuzzleState();
            HandleInput();
        }
        
        protected virtual void CheckPlayerProximity()
        {
            // Find players if not already found
            if (player1Object == null)
                player1Object = GameObject.Find("Player1_Jovan") ?? GameObject.Find("Player1");
            if (player2Object == null)
                player2Object = GameObject.Find("Player2_Jovan") ?? GameObject.Find("Player2");
            
            // Check distances
            player1InRange = player1Object != null && Vector3.Distance(transform.position, player1Object.transform.position) <= activationRange;
            player2InRange = player2Object != null && Vector3.Distance(transform.position, player2Object.transform.position) <= activationRange;
        }
        
        protected virtual void UpdatePuzzleState()
        {
            bool shouldBeActive = requiresBothPlayers ? BothPlayersPresent : (player1InRange || player2InRange);
            
            if (shouldBeActive && !puzzleActive)
            {
                ActivatePuzzle();
            }
            else if (!shouldBeActive && puzzleActive)
            {
                DeactivatePuzzle();
            }
        }
        
        protected virtual void ActivatePuzzle()
        {
            if (puzzleCompleted) return;
            
            puzzleActive = true;
            OnPuzzleActivated?.Invoke(this);
            
            PlaySound(activationSound);
            ShowActivationFeedback();
            
            if (debugMode)
                UnityEngine.Debug.Log($"[{GetType().Name}] Puzzle activated");
        }
        
        protected virtual void DeactivatePuzzle()
        {
            puzzleActive = false;
            OnPuzzleDeactivated?.Invoke(this);
            
            HideActivationFeedback();
            
            if (debugMode)
                UnityEngine.Debug.Log($"[{GetType().Name}] Puzzle deactivated");
        }
        
        protected virtual void HandleInput()
        {
            if (!puzzleActive) return;
            
            // Check for interaction inputs
            bool player1Interact = Input.GetKeyDown(KeyCode.E);
            bool player2Interact = Input.GetKeyDown(KeyCode.RightControl);
            
            if (player1Interact || player2Interact)
            {
                ProcessInput(player1Interact ? 1 : 2);
            }
        }
        
        protected abstract void ProcessInput(int playerNumber);
        
        protected virtual void CompletePuzzle()
        {
            if (puzzleCompleted) return;
            
            puzzleCompleted = true;
            puzzleActive = false;
            
            PlaySound(successSound);
            ShowCompletionEffect();
            
            OnPuzzleCompleted?.Invoke(this);
            
            // Notify story manager
            Story.StoryManager storyManager = FindFirstObjectByType<Story.StoryManager>();
            if (storyManager != null)
            {
                storyManager.PlayDialogue(GetCompletionDialogueId());
            }
            
            if (debugMode)
                UnityEngine.Debug.Log($"[{GetType().Name}] Puzzle completed!");
        }
        
        protected virtual void FailPuzzle()
        {
            PlaySound(failureSound);
            ShowFailureFeedback();
            
            if (debugMode)
                UnityEngine.Debug.Log($"[{GetType().Name}] Puzzle failed");
        }
        
        protected virtual void ResetPuzzle()
        {
            // Override in derived classes for specific reset logic
        }
        
        protected virtual void PlaySound(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.clip = clip;
                audioSource.Play();
            }
        }
        
        protected virtual void ShowActivationFeedback()
        {
            // Override in derived classes for visual feedback
        }
        
        protected virtual void HideActivationFeedback()
        {
            // Override in derived classes
        }
        
        protected virtual void ShowCompletionEffect()
        {
            if (completionEffect != null)
            {
                GameObject effect = Instantiate(completionEffect, transform.position, Quaternion.identity);
                Destroy(effect, 5f);
            }
        }
        
        protected virtual void ShowFailureFeedback()
        {
            StartCoroutine(FlashColor(inactiveColor, 0.5f));
        }
        
        protected IEnumerator FlashColor(Color flashColor, float duration)
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            Color[] originalColors = new Color[renderers.Length];
            
            // Store original colors
            for (int i = 0; i < renderers.Length; i++)
            {
                originalColors[i] = renderers[i].material.color;
            }
            
            // Flash to new color
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].material.color = flashColor;
            }
            
            yield return new WaitForSeconds(duration);
            
            // Restore original colors
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].material.color = originalColors[i];
            }
        }
        
        protected abstract string GetCompletionDialogueId();
        
        // Public interface methods
        public void ForceActivate()
        {
            ActivatePuzzle();
        }
        
        public void ForceComplete()
        {
            CompletePuzzle();
        }
        
        public void ForceReset()
        {
            puzzleCompleted = false;
            puzzleActive = false;
            ResetPuzzle();
        }
        
        // Debug visualization
        protected virtual void OnDrawGizmosSelected()
        {
            // Draw activation range
            Gizmos.color = puzzleActive ? activeColor : inactiveColor;
            if (puzzleCompleted) Gizmos.color = completedColor;
            
            Gizmos.DrawWireSphere(transform.position, activationRange);
            
            // Draw lines to players if in range
            if (player1InRange && player1Object != null)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawLine(transform.position, player1Object.transform.position);
            }
            
            if (player2InRange && player2Object != null)
            {
                Gizmos.color = Color.orange;
                Gizmos.DrawLine(transform.position, player2Object.transform.position);
            }
        }
        
        protected virtual void OnValidate()
        {
            activationRange = Mathf.Max(0.5f, activationRange);
        }
    }
}