using UnityEngine;
using UnityEditor;

namespace ReunionInTheDark.Player
{
    /// <summary>
    /// Sets up Jovan character sprite and creates animation-ready prefab
    /// Automatically processes the provided sprite and creates appropriate components
    /// </summary>
    public class JovanCharacterSetup : MonoBehaviour
    {
        [Header("Sprite Configuration")]
        [SerializeField] private string jovanSpritePath = "Assets/Creatives/Jovan.png";
        [SerializeField] private int pixelsPerUnit = 100;
        [SerializeField] private Vector2 characterPivot = new Vector2(0.5f, 0f);
        
        [Header("Animation Settings")]
        [SerializeField] private bool createAnimationController = true;
        [SerializeField] private float frameRate = 8f;
        
        [Header("Player Setup")]
        [SerializeField] private bool setupAsPlayer1 = true;
        [SerializeField] private bool setupAsPlayer2 = true;
        
        public static GameObject CreateJovanPlayer(int playerNumber, Vector3 spawnPosition)
        {
            // Create base player object
            GameObject player = new GameObject($"Player{playerNumber}_Jovan");
            player.transform.position = spawnPosition;
            player.tag = "Player";
            
            // Setup sprite renderer with Jovan sprite
            SpriteRenderer spriteRenderer = player.AddComponent<SpriteRenderer>();
            Sprite jovanSprite = LoadJovanSprite();
            
            if (jovanSprite != null)
            {
                spriteRenderer.sprite = jovanSprite;
            }
            else
            {
                // Fallback: create a colored capsule sprite
                spriteRenderer.sprite = CreateFallbackSprite(playerNumber == 1 ? Color.blue : Color.orange);
            }
            
            spriteRenderer.sortingLayerName = "Characters";
            spriteRenderer.sortingOrder = 10;
            
            // Add physics components
            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 2.5f;
            rb.linearDamping = 5f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            
            // Add collider (sized appropriately for pixel character)
            CapsuleCollider2D collider = player.AddComponent<CapsuleCollider2D>();
            collider.size = new Vector2(0.6f, 1.8f); // Sized for Jovan's proportions
            collider.offset = new Vector2(0f, 0.9f);
            
            // Add player controller
            PlayerController playerController = player.AddComponent<PlayerController>();
            playerController.SetPlayerNumber(playerNumber);
            
            // Setup animator
            SetupJovanAnimator(player);
            
            // Create ground check
            CreateGroundCheck(player);
            
            UnityEngine.Debug.Log($"[JovanCharacterSetup] Created Player{playerNumber} with Jovan sprite at {spawnPosition}");
            
            return player;
        }
        
        private static Sprite LoadJovanSprite()
        {
            // Try to load the Jovan sprite
            Texture2D jovanTexture = null;
            
            #if UNITY_EDITOR
            jovanTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Creatives/Jovan.png");
            
            if (jovanTexture != null)
            {
                // Configure the texture as a sprite if not already done
                string texturePath = AssetDatabase.GetAssetPath(jovanTexture);
                TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
                
                if (importer != null && importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePivot = new Vector2(0.5f, 0f);
                    importer.spritePixelsPerUnit = 100f;
                    importer.filterMode = FilterMode.Point; // Pixel perfect
                    
                    AssetDatabase.ImportAsset(texturePath, ImportAssetOptions.ForceUpdate);
                    jovanTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
                }
            }
            #endif
            
            if (jovanTexture != null)
            {
                // Get the sprite from the texture
                Object[] assets = Resources.LoadAll("Creatives/Jovan");
                foreach (Object asset in assets)
                {
                    if (asset is Sprite sprite)
                        return sprite;
                }
                
                // If no sprite found, create one
                return Sprite.Create(jovanTexture, 
                    new Rect(0, 0, jovanTexture.width, jovanTexture.height), 
                    new Vector2(0.5f, 0f), 100f);
            }
            
            return null;
        }
        
        private static Sprite CreateFallbackSprite(Color color)
        {
            // Create a simple colored rectangle as fallback
            Texture2D texture = new Texture2D(32, 64);
            Color[] pixels = new Color[32 * 64];
            
            // Create a simple character silhouette
            for (int x = 0; x < 32; x++)
            {
                for (int y = 0; y < 64; y++)
                {
                    // Head area
                    if (y > 45 && y < 60)
                    {
                        if (x > 10 && x < 22)
                            pixels[y * 32 + x] = color;
                        else
                            pixels[y * 32 + x] = Color.clear;
                    }
                    // Body area
                    else if (y > 20 && y <= 45)
                    {
                        if (x > 8 && x < 24)
                            pixels[y * 32 + x] = color * 0.8f;
                        else
                            pixels[y * 32 + x] = Color.clear;
                    }
                    // Legs area
                    else if (y <= 20)
                    {
                        if ((x > 10 && x < 16) || (x > 18 && x < 24))
                            pixels[y * 32 + x] = color * 0.6f;
                        else
                            pixels[y * 32 + x] = Color.clear;
                    }
                    else
                    {
                        pixels[y * 32 + x] = Color.clear;
                    }
                }
            }
            
            texture.SetPixels(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;
            
            return Sprite.Create(texture, new Rect(0, 0, 32, 64), new Vector2(0.5f, 0f), 100f);
        }
        
        private static void SetupJovanAnimator(GameObject player)
        {
            Animator animator = player.AddComponent<Animator>();
            
            #if UNITY_EDITOR
            // Create animator controller
            UnityEditor.Animations.AnimatorController controller = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath("Assets/Art/Animations/JovanAnimController.controller");
            
            // Create parameters
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("VelocityY", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
            
            // Create states
            var rootStateMachine = controller.layers[0].stateMachine;
            
            // Idle state
            var idleState = rootStateMachine.AddState("Idle");
            rootStateMachine.defaultState = idleState;
            
            // Walking state
            var walkState = rootStateMachine.AddState("Walk");
            
            // Jumping state
            var jumpState = rootStateMachine.AddState("Jump");
            
            // Falling state
            var fallState = rootStateMachine.AddState("Fall");
            
            // Add transitions
            var idleToWalk = idleState.AddTransition(walkState);
            idleToWalk.AddCondition(UnityEditor.Animations.AnimatorConditionMode.Greater, 0.1f, "Speed");
            
            var walkToIdle = walkState.AddTransition(idleState);
            walkToIdle.AddCondition(UnityEditor.Animations.AnimatorConditionMode.Less, 0.1f, "Speed");
            
            var idleToJump = idleState.AddTransition(jumpState);
            idleToJump.AddCondition(UnityEditor.Animations.AnimatorConditionMode.Greater, 0.1f, "VelocityY");
            idleToJump.AddCondition(UnityEditor.Animations.AnimatorConditionMode.If, 0, "IsGrounded");
            
            var jumpToFall = jumpState.AddTransition(fallState);
            jumpToFall.AddCondition(UnityEditor.Animations.AnimatorConditionMode.Less, 0f, "VelocityY");
            
            var fallToIdle = fallState.AddTransition(idleState);
            fallToIdle.AddCondition(UnityEditor.Animations.AnimatorConditionMode.If, 0, "IsGrounded");
            
            animator.runtimeAnimatorController = controller;
            
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            #endif
        }
        
        private static void CreateGroundCheck(GameObject player)
        {
            GameObject groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(player.transform);
            groundCheck.transform.localPosition = new Vector3(0f, -0.9f, 0f); // Bottom of character
            
            // Add to player controller
            PlayerController controller = player.GetComponent<PlayerController>();
            if (controller != null)
            {
                // Use reflection to set the private groundCheck field
                var field = typeof(PlayerController).GetField("groundCheck", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (field != null)
                {
                    field.SetValue(controller, groundCheck.transform);
                }
            }
        }
        
        [ContextMenu("Setup Jovan Characters")]
        public void SetupJovanCharacters()
        {
            if (setupAsPlayer1)
            {
                GameObject player1 = CreateJovanPlayer(1, new Vector3(-2f, 0f, 0f));
                UnityEngine.Debug.Log("Player 1 (Jovan) created successfully!");
            }
            
            if (setupAsPlayer2)
            {
                GameObject player2 = CreateJovanPlayer(2, new Vector3(2f, 0f, 0f));
                UnityEngine.Debug.Log("Player 2 (Jovan) created successfully!");
            }
        }
        
        #if UNITY_EDITOR
        [MenuItem("Reunion/Setup Jovan Players")]
        public static void SetupJovanPlayersMenuItem()
        {
            CreateJovanPlayer(1, new Vector3(-2f, 0f, 0f));
            CreateJovanPlayer(2, new Vector3(2f, 0f, 0f));
            
            UnityEngine.Debug.Log("Both Jovan players created successfully!");
        }
        
        [MenuItem("Reunion/Create Jovan Prefab")]
        public static void CreateJovanPrefab()
        {
            GameObject jovanPrefab = CreateJovanPlayer(1, Vector3.zero);
            
            // Create prefab directory if it doesn't exist
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
                AssetDatabase.CreateFolder("Assets", "Prefabs");
                
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Characters"))
                AssetDatabase.CreateFolder("Assets/Prefabs", "Characters");
            
            // Save as prefab
            string prefabPath = "Assets/Prefabs/Characters/JovanPlayer.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(jovanPrefab, prefabPath);
            
            // Clean up the scene instance
            DestroyImmediate(jovanPrefab);
            
            // Select the prefab
            Selection.activeObject = prefab;
            EditorGUIUtility.PingObject(prefab);
            
            UnityEngine.Debug.Log($"Jovan prefab created at: {prefabPath}");
        }
        #endif
    }
}