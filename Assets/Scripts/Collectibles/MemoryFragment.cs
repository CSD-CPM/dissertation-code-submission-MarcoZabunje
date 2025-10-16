using UnityEngine;
using System.Collections;

namespace ReunionInTheDark.Collectibles
{
    /// <summary>
    /// Interactive memory fragments that reveal Jovan's story
    /// Production-quality collectible with smooth animations and audio feedback
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class MemoryFragment : MonoBehaviour
    {
        [Header("Memory Data")]
        [SerializeField] private string memoryTitle = "Memory Fragment";
        [SerializeField] private string memoryText = "A fragment of the past...";
        [SerializeField] private string memoryType = "general";
        [SerializeField] private Sprite memoryIcon;
        
        [Header("Visual Effects")]
        [SerializeField] private Color glowColor = new Color(1f, 0.8f, 0.3f);
        [SerializeField] private float glowIntensity = 2f;
        [SerializeField] private float pulseSpeed = 2f;
        [SerializeField] private float collectRange = 2f;
        
        [Header("Audio")]
        [SerializeField] private AudioClip collectSound;
        [SerializeField] private AudioClip ambientHum;
        [SerializeField] private float ambientVolume = 0.3f;
        
        [Header("Interaction")]
        [SerializeField] private bool requiresBothPlayers = false;
        [SerializeField] private bool isCollected = false;
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        
        // Component references
        private SpriteRenderer spriteRenderer;
        private Collider2D fragmentCollider;
        private Light memoryLight;
        private AudioSource audioSource;
        private ParticleSystem collectEffect;
        
        // State variables
        private bool playerInRange = false;
        private bool player1InRange = false;
        private bool player2InRange = false;
        private float originalAlpha;
        private Vector3 originalScale;
        private Coroutine pulseCoroutine;
        
        // UI elements
        private GameObject interactionPrompt;
        private Canvas worldCanvas;
        
        public bool IsCollected => isCollected;
        public string MemoryType => memoryType;
        public string MemoryTitle => memoryTitle;
        public string MemoryText => memoryText;
        
        // Events
        public System.Action<MemoryFragment> OnMemoryCollected;
        
        private void Awake()
        {
            InitializeComponents();
        }
        
        private void Start()
        {
            SetupMemoryFragment();
            StartVisualEffects();
        }
        
        private void InitializeComponents()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            fragmentCollider = GetComponent<Collider2D>();
            
            if (spriteRenderer == null)
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
                
            // Setup collider as trigger
            fragmentCollider.isTrigger = true;
            
            // Add light component for glow effect
            memoryLight = gameObject.AddComponent<Light>();
            memoryLight.type = LightType.Point;
            memoryLight.color = glowColor;
            memoryLight.intensity = glowIntensity;
            memoryLight.range = 3f;
            
            // Setup audio
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.volume = ambientVolume;
            audioSource.loop = true;
            audioSource.spatialBlend = 1f; // 3D sound
            
            // Store original values
            originalScale = transform.localScale;
            if (spriteRenderer.color.a > 0)
                originalAlpha = spriteRenderer.color.a;
            else
                originalAlpha = 1f;
        }
        
        private void SetupMemoryFragment()
        {
            // Create default sprite if none assigned
            if (spriteRenderer.sprite == null)
            {
                spriteRenderer.sprite = CreateMemorySprite();
            }
            
            // Set up glow material
            Material glowMaterial = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default"));
            glowMaterial.EnableKeyword("_EMISSION");
            glowMaterial.SetColor("_EmissionColor", glowColor * glowIntensity);
            spriteRenderer.material = glowMaterial;
            
            // Create interaction prompt
            CreateInteractionPrompt();
            
            // Start ambient sound
            if (ambientHum != null)
            {
                audioSource.clip = ambientHum;
                audioSource.Play();
            }
        }
        
        private Sprite CreateMemorySprite()
        {
            // Create a simple crystalline memory fragment sprite
            Texture2D texture = new Texture2D(64, 64);
            Color[] pixels = new Color[64 * 64];
            
            Vector2 center = new Vector2(32, 32);
            
            for (int x = 0; x < 64; x++)
            {
                for (int y = 0; y < 64; y++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    
                    if (distance < 20f)
                    {
                        float alpha = 1f - (distance / 20f);
                        pixels[y * 64 + x] = new Color(glowColor.r, glowColor.g, glowColor.b, alpha * 0.8f);
                    }
                    else
                    {
                        pixels[y * 64 + x] = Color.clear;
                    }
                }
            }
            
            texture.SetPixels(pixels);
            texture.Apply();
            
            return Sprite.Create(texture, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
        }
        
        private void CreateInteractionPrompt()
        {
            // Create world space canvas for interaction UI
            GameObject canvasObj = new GameObject("InteractionCanvas");
            canvasObj.transform.SetParent(transform);
            canvasObj.transform.localPosition = Vector3.up * 1.5f;
            
            worldCanvas = canvasObj.AddComponent<Canvas>();
            worldCanvas.renderMode = RenderMode.WorldSpace;
            worldCanvas.worldCamera = Camera.main;
            
            // Scale the canvas appropriately
            RectTransform canvasRect = worldCanvas.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(2f, 0.5f);
            canvasRect.localScale = Vector3.one * 0.01f; // Small world space scale
            
            // Create interaction text
            GameObject textObj = new GameObject("InteractionText");
            textObj.transform.SetParent(canvasObj.transform);
            
            UnityEngine.UI.Text interactionText = textObj.AddComponent<UnityEngine.UI.Text>();
            interactionText.text = requiresBothPlayers ? "Both players needed" : "Press E to collect";
            interactionText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            interactionText.fontSize = 36;
            interactionText.color = Color.white;
            interactionText.alignment = TextAnchor.MiddleCenter;
            
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            interactionPrompt = canvasObj;
            interactionPrompt.SetActive(false);
        }
        
        private void StartVisualEffects()
        {
            pulseCoroutine = StartCoroutine(PulseEffect());
        }
        
        private IEnumerator PulseEffect()
        {
            while (!isCollected)
            {
                float pulseValue = Mathf.Sin(Time.time * pulseSpeed) * 0.5f + 0.5f;
                
                // Scale pulsing
                float scaleMultiplier = 1f + (pulseValue * 0.2f);
                transform.localScale = originalScale * scaleMultiplier;
                
                // Light intensity pulsing
                memoryLight.intensity = glowIntensity * (0.8f + pulseValue * 0.4f);
                
                // Alpha pulsing
                Color spriteColor = spriteRenderer.color;
                spriteColor.a = originalAlpha * (0.7f + pulseValue * 0.3f);
                spriteRenderer.color = spriteColor;
                
                yield return null;
            }
        }
        
        private void Update()
        {
            if (isCollected) return;
            
            CheckForInteraction();
            UpdateInteractionPrompt();
        }
        
        private void CheckForInteraction()
        {
            bool canCollect = false;
            
            if (requiresBothPlayers)
            {
                canCollect = player1InRange && player2InRange;
            }
            else
            {
                canCollect = playerInRange;
            }
            
            if (canCollect && (Input.GetKeyDown(interactKey) || Input.GetKeyDown(KeyCode.RightControl)))
            {
                CollectMemory();
            }
        }
        
        private void UpdateInteractionPrompt()
        {
            bool shouldShow = false;
            
            if (requiresBothPlayers)
            {
                shouldShow = player1InRange || player2InRange;
                
                if (interactionPrompt != null)
                {
                    UnityEngine.UI.Text text = interactionPrompt.GetComponentInChildren<UnityEngine.UI.Text>();
                    if (text != null)
                    {
                        if (player1InRange && player2InRange)
                        {
                            text.text = "Press E to collect";
                            text.color = Color.green;
                        }
                        else
                        {
                            text.text = "Both players needed";
                            text.color = Color.yellow;
                        }
                    }
                }
            }
            else
            {
                shouldShow = playerInRange;
            }
            
            if (interactionPrompt != null)
                interactionPrompt.SetActive(shouldShow);
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isCollected) return;
            
            if (other.CompareTag("Player"))
            {
                playerInRange = true;
                
                // Determine which player
                Player.PlayerController playerController = other.GetComponent<Player.PlayerController>();
                if (playerController != null)
                {
                    if (playerController.PlayerNumber == 1)
                        player1InRange = true;
                    else if (playerController.PlayerNumber == 2)
                        player2InRange = true;
                }
                
                // Play proximity sound effect
                if (audioSource != null && !audioSource.isPlaying && ambientHum != null)
                {
                    audioSource.volume = ambientVolume * 1.5f;
                }
            }
        }
        
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                Player.PlayerController playerController = other.GetComponent<Player.PlayerController>();
                if (playerController != null)
                {
                    if (playerController.PlayerNumber == 1)
                        player1InRange = false;
                    else if (playerController.PlayerNumber == 2)
                        player2InRange = false;
                }
                
                playerInRange = player1InRange || player2InRange;
                
                // Lower ambient sound when no players nearby
                if (!playerInRange && audioSource != null)
                {
                    audioSource.volume = ambientVolume;
                }
            }
        }
        
        private void CollectMemory()
        {
            if (isCollected) return;
            
            isCollected = true;
            
            StartCoroutine(CollectionSequence());
        }
        
        private IEnumerator CollectionSequence()
        {
            // Stop pulsing
            if (pulseCoroutine != null)
            {
                StopCoroutine(pulseCoroutine);
                pulseCoroutine = null;
            }
            
            // Play collection sound
            if (collectSound != null && audioSource != null)
            {
                audioSource.clip = collectSound;
                audioSource.loop = false;
                audioSource.volume = 0.8f;
                audioSource.Play();
            }
            
            // Collection animation
            float animationTime = 1f;
            float elapsed = 0f;
            Vector3 startScale = transform.localScale;
            Vector3 startPosition = transform.position;
            Color startColor = spriteRenderer.color;
            
            while (elapsed < animationTime)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / animationTime;
                
                // Scale up then fade
                float scaleMultiplier = 1f + (progress * 2f);
                transform.localScale = startScale * scaleMultiplier;
                
                // Rise up
                transform.position = startPosition + Vector3.up * (progress * 2f);
                
                // Fade out
                Color currentColor = startColor;
                currentColor.a = startColor.a * (1f - progress);
                spriteRenderer.color = currentColor;
                
                // Light fade
                memoryLight.intensity = glowIntensity * (1f - progress);
                
                yield return null;
            }
            
            // Hide interaction prompt
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
            
            // Trigger collection event
            OnMemoryCollected?.Invoke(this);
            
            // Register with story manager
            Story.StoryManager storyManager = FindFirstObjectByType<Story.StoryManager>();
            if (storyManager != null)
            {
                storyManager.OnMemoryCollected(memoryType, memoryTitle, memoryText);
            }
            
            UnityEngine.Debug.Log($"[MemoryFragment] Collected: {memoryTitle}");
            
            // Disable the fragment
            gameObject.SetActive(false);
        }
        
        public void SetMemoryType(string type)
        {
            memoryType = type;
        }
        
        public void SetMemoryData(string title, string text, string type)
        {
            memoryTitle = title;
            memoryText = text;
            memoryType = type;
        }
        
        // Debug visualization
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = glowColor;
            Gizmos.DrawWireSphere(transform.position, collectRange);
        }
    }
}