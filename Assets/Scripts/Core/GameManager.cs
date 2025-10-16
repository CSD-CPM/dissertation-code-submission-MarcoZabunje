using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace ReunionInTheDark.Core
{
    /// <summary>
    /// Master game manager - handles game state, scene transitions, and core systems
    /// Production-level singleton with proper lifecycle management
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Game Configuration")]
        [SerializeField] private bool debugMode = false;
        [SerializeField] private float sceneTransitionDuration = 1.0f;
        
        [Header("Player Configuration")]
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private Transform[] spawnPoints;
        
        // Singleton instance
        public static GameManager Instance { get; private set; }
        
        // Game state
        public GameState CurrentState { get; private set; } = GameState.Menu;
        public bool IsGamePaused { get; private set; } = false;
        
        // Player references
        public Player.PlayerController Player1 { get; private set; }
        public Player.PlayerController Player2 { get; private set; }
        
        // Events
        public System.Action<GameState> OnGameStateChanged;
        public System.Action OnGamePaused;
        public System.Action OnGameResumed;
        
        private void Awake()
        {
            // Singleton pattern with proper cleanup
            if (Instance != null && Instance != this)
            {
                UnityEngine.Debug.LogWarning("Multiple GameManager instances detected. Destroying duplicate.");
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            InitializeCore();
        }
        
        private void Start()
        {
            InitializeGame();
        }
        
        private void InitializeCore()
        {
            // Set target frame rate for consistent performance
            Application.targetFrameRate = 60;
            
            // Initialize audio listener
            if (FindFirstObjectByType<AudioListener>() == null)
            {
                Camera.main?.gameObject.AddComponent<AudioListener>();
            }
            
            if (debugMode)
                UnityEngine.Debug.Log("[GameManager] Core systems initialized");
        }
        
        private void InitializeGame()
        {
            ChangeGameState(GameState.Menu);
            
            // Setup input handling
            SetupInputSystem();
            
            if (debugMode)
                UnityEngine.Debug.Log("[GameManager] Game initialized successfully");
        }
        
        private void SetupInputSystem()
        {
            // Ensure we can handle both old and new input systems
            #if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
                UnityEngine.Debug.LogWarning("Game requires legacy input for co-op controls. Enable 'Both' in Player Settings.");
            #endif
        }
        
        public void ChangeGameState(GameState newState)
        {
            if (CurrentState == newState) return;
            
            GameState previousState = CurrentState;
            CurrentState = newState;
            
            OnGameStateChanged?.Invoke(newState);
            
            HandleGameStateChange(previousState, newState);
            
            if (debugMode)
                UnityEngine.Debug.Log($"[GameManager] State changed: {previousState} → {newState}");
        }
        
        private void HandleGameStateChange(GameState from, GameState to)
        {
            switch (to)
            {
                case GameState.Menu:
                    Time.timeScale = 1f;
                    break;
                    
                case GameState.Playing:
                    Time.timeScale = 1f;
                    IsGamePaused = false;
                    break;
                    
                case GameState.Paused:
                    Time.timeScale = 0f;
                    IsGamePaused = true;
                    OnGamePaused?.Invoke();
                    break;
                    
                case GameState.GameOver:
                    // Handle game over logic
                    break;
                    
                case GameState.Cutscene:
                    // Disable player input during cutscenes
                    SetPlayersInputEnabled(false);
                    break;
            }
        }
        
        public void PauseGame()
        {
            if (CurrentState == GameState.Playing)
            {
                ChangeGameState(GameState.Paused);
            }
        }
        
        public void ResumeGame()
        {
            if (CurrentState == GameState.Paused)
            {
                ChangeGameState(GameState.Playing);
                OnGameResumed?.Invoke();
            }
        }
        
        public void StartNewGame()
        {
            StartCoroutine(LoadSceneAsync("JovanApartment"));
        }
        
        public void LoadScene(string sceneName)
        {
            StartCoroutine(LoadSceneAsync(sceneName));
        }
        
        private IEnumerator LoadSceneAsync(string sceneName)
        {
            ChangeGameState(GameState.Loading);
            
            // Add fade effect here if needed
            yield return new WaitForSeconds(0.5f);
            
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            
            while (!asyncLoad.isDone)
            {
                yield return null;
            }
            
            // Initialize players in new scene
            yield return new WaitForSeconds(0.1f);
            InitializePlayersInScene();
            
            ChangeGameState(GameState.Playing);
        }
        
        private void InitializePlayersInScene()
        {
            // Find spawn points in the scene
            GameObject[] spawns = GameObject.FindGameObjectsWithTag("PlayerSpawn");
            
            if (spawns.Length >= 2)
            {
                SpawnPlayer(1, spawns[0].transform.position);
                SpawnPlayer(2, spawns[1].transform.position);
            }
            else
            {
                // Default spawn positions
                SpawnPlayer(1, new Vector3(-2f, 0f, 0f));
                SpawnPlayer(2, new Vector3(2f, 0f, 0f));
            }
        }
        
        private void SpawnPlayer(int playerNumber, Vector3 position)
        {
            if (playerPrefab == null)
            {
                UnityEngine.Debug.LogError("[GameManager] Player prefab not assigned!");
                return;
            }
            
            GameObject playerObj = Instantiate(playerPrefab, position, Quaternion.identity);
            playerObj.name = $"Player{playerNumber}";
            
            Player.PlayerController controller = playerObj.GetComponent<Player.PlayerController>();
            if (controller != null)
            {
                controller.SetPlayerNumber(playerNumber);
                
                if (playerNumber == 1)
                    Player1 = controller;
                else
                    Player2 = controller;
            }
        }
        
        public void SetPlayersInputEnabled(bool enabled)
        {
            if (Player1 != null) Player1.SetInputEnabled(enabled);
            if (Player2 != null) Player2.SetInputEnabled(enabled);
        }
        
        public void GameOver()
        {
            ChangeGameState(GameState.GameOver);
        }
        
        public void QuitGame()
        {
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        // Debug helpers
        private void Update()
        {
            if (debugMode)
            {
                HandleDebugInput();
            }
        }
        
        private void HandleDebugInput()
        {
            if (Input.GetKeyDown(KeyCode.P))
                PauseGame();
            if (Input.GetKeyDown(KeyCode.R))
                ResumeGame();
            if (Input.GetKeyDown(KeyCode.Escape))
                QuitGame();
        }
    }
    
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        Loading,
        Cutscene,
        GameOver
    }
}