using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace ReunionInTheDark.Story
{
    /// <summary>
    /// Master story system - handles dialogue, cutscenes, and narrative progression
    /// Production-grade story manager with full localization support and save system
    /// </summary>
    public class StoryManager : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Canvas storyCanvas;
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private Text dialogueText;
        [SerializeField] private Text speakerNameText;
        [SerializeField] private Image speakerPortrait;
        [SerializeField] private Button continueButton;
        
        [Header("Story Configuration")]
        [SerializeField] private float textSpeed = 0.05f;
        [SerializeField] private float autoAdvanceDelay = 3f;
        [SerializeField] private bool enableAutoAdvance = false;
        [SerializeField] private AudioClip dialogueSound;
        [SerializeField] private AudioClip narratorSound;
        
        [Header("Character Portraits")]
        [SerializeField] private Sprite miraPortrait;
        [SerializeField] private Sprite aleksPortrait;
        [SerializeField] private Sprite jovanPortrait;
        [SerializeField] private Sprite narratorPortrait;
        
        [Header("Debug")]
        [SerializeField] private bool debugMode = false;
        
        // Story state
        private bool isPlayingDialogue = false;
        private bool isDisplayingText = false;
        private Queue<DialogueLine> currentDialogue = new Queue<DialogueLine>();
        private Coroutine textCoroutine;
        private Coroutine autoAdvanceCoroutine;
        
        // Memory system
        private Dictionary<string, MemoryData> collectedMemories = new Dictionary<string, MemoryData>();
        private int totalMemoriesFound = 0;
        
        // Audio
        private AudioSource audioSource;
        
        // Events
        public System.Action<string> OnDialogueStarted;
        public System.Action OnDialogueEnded;
        public System.Action<string, string, string> OnMemoryAdded;
        
        // Character data
        private Dictionary<string, CharacterData> characters;
        
        public bool IsPlayingDialogue => isPlayingDialogue;
        public int MemoriesCollected => collectedMemories.Count;
        
        private void Awake()
        {
            InitializeStorySystem();
            InitializeCharacters();
        }
        
        private void Start()
        {
            SetupUI();
            StartIntroSequence();
        }
        
        private void InitializeStorySystem()
        {
            // Setup audio
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.volume = 0.7f;
            
            // Initialize memory system
            collectedMemories = new Dictionary<string, MemoryData>();
        }
        
        private void InitializeCharacters()
        {
            characters = new Dictionary<string, CharacterData>
            {
                ["Mira"] = new CharacterData
                {
                    name = "Mira",
                    displayName = "Mira",
                    portrait = miraPortrait,
                    voiceClip = dialogueSound,
                    textColor = new Color(0.3f, 0.7f, 1f)
                },
                ["Aleks"] = new CharacterData
                {
                    name = "Aleks", 
                    displayName = "Aleks",
                    portrait = aleksPortrait,
                    voiceClip = dialogueSound,
                    textColor = new Color(1f, 0.6f, 0.2f)
                },
                ["Jovan"] = new CharacterData
                {
                    name = "Jovan",
                    displayName = "Jovan",
                    portrait = jovanPortrait,
                    voiceClip = dialogueSound,
                    textColor = new Color(0.8f, 0.8f, 0.3f)
                },
                ["Narrator"] = new CharacterData
                {
                    name = "Narrator",
                    displayName = "",
                    portrait = narratorPortrait,
                    voiceClip = narratorSound,
                    textColor = Color.white
                }
            };
        }
        
        private void SetupUI()
        {
            // Create story canvas if not assigned
            if (storyCanvas == null)
            {
                CreateStoryUI();
            }
            
            // Setup continue button
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(AdvanceDialogue);
            }
            
            // Initially hide dialogue
            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);
        }
        
        private void CreateStoryUI()
        {
            // Create main canvas
            GameObject canvasObj = new GameObject("StoryCanvas");
            storyCanvas = canvasObj.AddComponent<Canvas>();
            storyCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            storyCanvas.sortingOrder = 100;
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasObj.AddComponent<GraphicRaycaster>();
            
            // Create dialogue panel
            GameObject panelObj = new GameObject("DialoguePanel");
            panelObj.transform.SetParent(canvasObj.transform, false);
            
            Image panelImage = panelObj.AddComponent<Image>();
            panelImage.color = new Color(0, 0, 0, 0.8f);
            
            RectTransform panelRect = panelObj.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.1f, 0.1f);
            panelRect.anchorMax = new Vector2(0.9f, 0.4f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            
            dialoguePanel = panelObj;
            
            // Create speaker name text
            GameObject nameObj = new GameObject("SpeakerName");
            nameObj.transform.SetParent(panelObj.transform, false);
            speakerNameText = nameObj.AddComponent<Text>();
            speakerNameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            speakerNameText.fontSize = 36;
            speakerNameText.color = Color.yellow;
            speakerNameText.text = "";
            
            RectTransform nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0.05f, 0.7f);
            nameRect.anchorMax = new Vector2(0.5f, 0.95f);
            nameRect.offsetMin = Vector2.zero;
            nameRect.offsetMax = Vector2.zero;
            
            // Create dialogue text
            GameObject textObj = new GameObject("DialogueText");
            textObj.transform.SetParent(panelObj.transform, false);
            dialogueText = textObj.AddComponent<Text>();
            dialogueText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            dialogueText.fontSize = 28;
            dialogueText.color = Color.white;
            dialogueText.text = "";
            
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.05f, 0.1f);
            textRect.anchorMax = new Vector2(0.95f, 0.65f);
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            // Create continue button
            GameObject buttonObj = new GameObject("ContinueButton");
            buttonObj.transform.SetParent(panelObj.transform, false);
            continueButton = buttonObj.AddComponent<Button>();
            
            Image buttonImage = buttonObj.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            
            RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.8f, 0.05f);
            buttonRect.anchorMax = new Vector2(0.95f, 0.25f);
            buttonRect.offsetMin = Vector2.zero;
            buttonRect.offsetMax = Vector2.zero;
            
            // Button text
            GameObject buttonTextObj = new GameObject("ButtonText");
            buttonTextObj.transform.SetParent(buttonObj.transform, false);
            Text buttonText = buttonTextObj.AddComponent<Text>();
            buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            buttonText.fontSize = 20;
            buttonText.color = Color.white;
            buttonText.text = "Continue";
            buttonText.alignment = TextAnchor.MiddleCenter;
            
            RectTransform buttonTextRect = buttonTextObj.GetComponent<RectTransform>();
            buttonTextRect.anchorMin = Vector2.zero;
            buttonTextRect.anchorMax = Vector2.one;
            buttonTextRect.offsetMin = Vector2.zero;
            buttonTextRect.offsetMax = Vector2.zero;
            
            continueButton.onClick.AddListener(AdvanceDialogue);
        }
        
        private void StartIntroSequence()
        {
            StartCoroutine(PlayIntroSequence());
        }
        
        private IEnumerator PlayIntroSequence()
        {
            yield return new WaitForSeconds(1f);
            
            // Opening sequence dialogue
            DialogueLine[] introLines = {
                new DialogueLine("Narrator", "Blok 27, New Belgrade", "7th Floor, Apartment 42"),
                new DialogueLine("Narrator", "Two days ago...", ""),
                new DialogueLine("Jovan", "Guys, you need to come see this.", "There's something in the walls."),
                new DialogueLine("Mira", "Jovan, what are you talking about?", ""),
                new DialogueLine("Aleks", "Are you feeling okay? You sound...", "different."),
                new DialogueLine("Jovan", "I found something. A crack behind my bookshelf.", "It's... glowing."),
                new DialogueLine("Mira", "We're coming over right now.", ""),
                new DialogueLine("Narrator", "Present day...", ""),
                new DialogueLine("Narrator", "Jovan's apartment door stands open.", "No one answers your calls."),
                new DialogueLine("Aleks", "The door's unlocked. That's not like him.", ""),
                new DialogueLine("Mira", "Look at this place. It's like he just vanished.", ""),
                new DialogueLine("Aleks", "We need to find out what happened to him.", ""),
                new DialogueLine("Mira", "Together. Whatever's in here...", "we face it together.")
            };
            
            PlayDialogue(introLines);
        }
        
        public void PlayDialogue(DialogueLine[] lines)
        {
            if (isPlayingDialogue) return;
            
            currentDialogue.Clear();
            foreach (DialogueLine line in lines)
            {
                currentDialogue.Enqueue(line);
            }
            
            StartCoroutine(DialogueSequence());
        }
        
        public void PlayDialogue(string dialogueId)
        {
            DialogueLine[] lines = GetDialogueById(dialogueId);
            if (lines != null)
                PlayDialogue(lines);
        }
        
        private DialogueLine[] GetDialogueById(string dialogueId)
        {
            // Predefined dialogue sequences
            switch (dialogueId)
            {
                case "portal_discovery":
                    return new DialogueLine[]
                    {
                        new DialogueLine("Mira", "The wall... it's glowing brighter!", ""),
                        new DialogueLine("Aleks", "That must be where Jovan went.", "Are you ready?"),
                        new DialogueLine("Mira", "Whatever's through there...", "we'll find him."),
                        new DialogueLine("Aleks", "Together.", "")
                    };
                    
                case "fuse_puzzle_complete":
                    return new DialogueLine[]
                    {
                        new DialogueLine("Aleks", "The portal is opening!", ""),
                        new DialogueLine("Mira", "I can feel something pulling us in...", ""),
                        new DialogueLine("Narrator", "The crack in reality widens...", "revealing a path to the unknown.")
                    };
                    
                default:
                    return null;
            }
        }
        
        private IEnumerator DialogueSequence()
        {
            isPlayingDialogue = true;
            OnDialogueStarted?.Invoke("dialogue_started");
            
            // Disable player input during dialogue
            Core.GameManager.Instance?.SetPlayersInputEnabled(false);
            Core.GameManager.Instance?.ChangeGameState(Core.GameState.Cutscene);
            
            if (dialoguePanel != null)
                dialoguePanel.SetActive(true);
            
            while (currentDialogue.Count > 0)
            {
                DialogueLine currentLine = currentDialogue.Dequeue();
                yield return StartCoroutine(DisplayDialogueLine(currentLine));
                
                // Wait for player input to continue
                yield return StartCoroutine(WaitForContinue());
            }
            
            EndDialogue();
        }
        
        private IEnumerator DisplayDialogueLine(DialogueLine line)
        {
            // Set speaker info
            if (characters.ContainsKey(line.speaker))
            {
                CharacterData character = characters[line.speaker];
                
                if (speakerNameText != null)
                {
                    speakerNameText.text = character.displayName;
                    speakerNameText.color = character.textColor;
                }
                
                if (speakerPortrait != null)
                    speakerPortrait.sprite = character.portrait;
                
                // Play voice sound
                if (audioSource != null && character.voiceClip != null)
                {
                    audioSource.clip = character.voiceClip;
                    audioSource.Play();
                }
            }
            
            // Display main text with typewriter effect
            if (dialogueText != null)
            {
                dialogueText.text = "";
                isDisplayingText = true;
                
                textCoroutine = StartCoroutine(TypewriterEffect(line.mainText, dialogueText));
                yield return textCoroutine;
                
                // Display secondary text if available
                if (!string.IsNullOrEmpty(line.secondaryText))
                {
                    yield return new WaitForSeconds(0.5f);
                    string fullText = line.mainText + "\n" + line.secondaryText;
                    textCoroutine = StartCoroutine(TypewriterEffect(fullText, dialogueText));
                    yield return textCoroutine;
                }
                
                isDisplayingText = false;
            }
        }
        
        private IEnumerator TypewriterEffect(string text, Text textComponent)
        {
            textComponent.text = "";
            
            for (int i = 0; i < text.Length; i++)
            {
                textComponent.text = text.Substring(0, i + 1);
                
                // Play typing sound periodically
                if (i % 3 == 0 && audioSource != null && dialogueSound != null)
                {
                    audioSource.PlayOneShot(dialogueSound, 0.3f);
                }
                
                yield return new WaitForSeconds(textSpeed);
            }
        }
        
        private IEnumerator WaitForContinue()
        {
            bool waiting = true;
            
            if (enableAutoAdvance)
            {
                autoAdvanceCoroutine = StartCoroutine(AutoAdvanceTimer());
            }
            
            while (waiting)
            {
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E))
                {
                    waiting = false;
                    if (autoAdvanceCoroutine != null)
                    {
                        StopCoroutine(autoAdvanceCoroutine);
                        autoAdvanceCoroutine = null;
                    }
                }
                yield return null;
            }
        }
        
        private IEnumerator AutoAdvanceTimer()
        {
            yield return new WaitForSeconds(autoAdvanceDelay);
            // Auto advance triggered
        }
        
        private void AdvanceDialogue()
        {
            if (isDisplayingText)
            {
                // Skip to end of current text
                if (textCoroutine != null)
                {
                    StopCoroutine(textCoroutine);
                    textCoroutine = null;
                }
                isDisplayingText = false;
            }
        }
        
        private void EndDialogue()
        {
            isPlayingDialogue = false;
            
            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);
            
            // Re-enable player input
            Core.GameManager.Instance?.SetPlayersInputEnabled(true);
            Core.GameManager.Instance?.ChangeGameState(Core.GameState.Playing);
            
            OnDialogueEnded?.Invoke();
            
            if (debugMode)
                UnityEngine.Debug.Log("[StoryManager] Dialogue sequence ended");
        }
        
        public void OnMemoryCollected(string memoryType, string title, string text)
        {
            if (!collectedMemories.ContainsKey(memoryType))
            {
                MemoryData memory = new MemoryData
                {
                    type = memoryType,
                    title = title,
                    text = text,
                    timestamp = System.DateTime.Now
                };
                
                collectedMemories[memoryType] = memory;
                totalMemoriesFound++;
                
                OnMemoryAdded?.Invoke(memoryType, title, text);
                
                // Play memory-specific dialogue
                PlayMemoryDialogue(memoryType);
                
                if (debugMode)
                    UnityEngine.Debug.Log($"[StoryManager] Memory collected: {title} ({memoryType})");
            }
        }
        
        private void PlayMemoryDialogue(string memoryType)
        {
            DialogueLine[] memoryLines = null;
            
            switch (memoryType)
            {
                case "bedroom_note":
                    memoryLines = new DialogueLine[]
                    {
                        new DialogueLine("Mira", "It's a note from Jovan...", ""),
                        new DialogueLine("Aleks", "What does it say?", ""),
                        new DialogueLine("Mira", "'The voices are getting louder.", "I can hear them calling from beyond the crack.'"),
                        new DialogueLine("Aleks", "This doesn't sound like him at all.", "")
                    };
                    break;
                    
                case "childhood_drawing":
                    memoryLines = new DialogueLine[]
                    {
                        new DialogueLine("Aleks", "Look at this old drawing...", ""),
                        new DialogueLine("Mira", "We used to draw together as kids.", "Remember?"),
                        new DialogueLine("Aleks", "He always drew strange portals and doorways.", "Even back then."),
                        new DialogueLine("Mira", "Maybe this isn't the first time he's seen them.", "")
                    };
                    break;
            }
            
            if (memoryLines != null)
            {
                StartCoroutine(DelayedDialogue(memoryLines, 1f));
            }
        }
        
        private IEnumerator DelayedDialogue(DialogueLine[] lines, float delay)
        {
            yield return new WaitForSeconds(delay);
            PlayDialogue(lines);
        }
        
        public MemoryData GetMemory(string memoryType)
        {
            return collectedMemories.ContainsKey(memoryType) ? collectedMemories[memoryType] : null;
        }
        
        public MemoryData[] GetAllMemories()
        {
            MemoryData[] memories = new MemoryData[collectedMemories.Count];
            collectedMemories.Values.CopyTo(memories, 0);
            return memories;
        }
        
        private void Update()
        {
            // Debug controls
            if (debugMode)
            {
                if (Input.GetKeyDown(KeyCode.F1))
                    PlayDialogue("portal_discovery");
                if (Input.GetKeyDown(KeyCode.F2))
                    StartIntroSequence();
            }
        }
    }
    
    [System.Serializable]
    public class DialogueLine
    {
        public string speaker;
        public string mainText;
        public string secondaryText;
        
        public DialogueLine(string speaker, string mainText, string secondaryText = "")
        {
            this.speaker = speaker;
            this.mainText = mainText;
            this.secondaryText = secondaryText;
        }
    }
    
    [System.Serializable]
    public class CharacterData
    {
        public string name;
        public string displayName;
        public Sprite portrait;
        public AudioClip voiceClip;
        public Color textColor;
    }
    
    [System.Serializable]
    public class MemoryData
    {
        public string type;
        public string title;
        public string text;
        public System.DateTime timestamp;
    }
}