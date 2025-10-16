using UnityEngine;
using UnityEditor;

namespace ReunionInTheDark.Core
{
    /// <summary>
    /// Simple scene setup to test Jovan character movement in the apartment
    /// </summary>
    public class SimpleSceneSetup : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private GameObject apartmentBackground;
        [SerializeField] private GameObject jovanPlayer;
        
        #if UNITY_EDITOR
        [MenuItem("Reunion/Quick Setup/Create Test Scene")]
        public static void CreateTestScene()
        {
            // Create apartment background
            GameObject background = new GameObject("ApartmentBackground");
            SpriteRenderer bgRenderer = background.AddComponent<SpriteRenderer>();
            
            // Load the bedroom sprite
            Texture2D bedroomTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Creatives/Bedroom_1_NoDoor.jpg");
            if (bedroomTexture != null)
            {
                // Configure texture as sprite if needed
                string path = AssetDatabase.GetAssetPath(bedroomTexture);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null && importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePivot = new Vector2(0.5f, 0.5f);
                    importer.spritePixelsPerUnit = 100f;
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                    bedroomTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                }
                
                // Create sprite and apply
                Sprite bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (bgSprite == null)
                {
                    bgSprite = Sprite.Create(bedroomTexture, 
                        new Rect(0, 0, bedroomTexture.width, bedroomTexture.height), 
                        new Vector2(0.5f, 0.5f), 100f);
                }
                bgRenderer.sprite = bgSprite;
            }
            
            background.transform.position = Vector3.zero;
            background.transform.localScale = Vector3.one * 0.01f; // Scale down for proper size
            bgRenderer.sortingOrder = -10; // Behind everything
            
            // Create floor collider
            GameObject floor = new GameObject("Floor");
            floor.transform.position = new Vector3(0, -3.5f, 0);
            BoxCollider2D floorCollider = floor.AddComponent<BoxCollider2D>();
            floorCollider.size = new Vector2(20f, 1f);
            floor.layer = LayerMask.NameToLayer("Default");
            
            // Create walls
            CreateWall("LeftWall", new Vector3(-7f, 0f, 0f), new Vector2(1f, 10f));
            CreateWall("RightWall", new Vector3(7f, 0f, 0f), new Vector2(1f, 10f));
            
            // Create Jovan player
            CreateJovanPlayer();
            
            // Setup camera
            SetupCamera();
            
            UnityEngine.Debug.Log("✅ Test scene created! Press Play to test movement.");
            UnityEngine.Debug.Log("Controls: A/D or Arrow Keys to move, Space to jump");
        }
        
        private static void CreateWall(string name, Vector3 position, Vector2 size)
        {
            GameObject wall = new GameObject(name);
            wall.transform.position = position;
            BoxCollider2D wallCollider = wall.AddComponent<BoxCollider2D>();
            wallCollider.size = size;
            wall.layer = LayerMask.NameToLayer("Default");
        }
        
        private static void CreateJovanPlayer()
        {
            GameObject player = new GameObject("JovanPlayer");
            player.transform.position = new Vector3(0, -2f, 0);
            player.tag = "Player";
            
            // Add sprite renderer
            SpriteRenderer spriteRenderer = player.AddComponent<SpriteRenderer>();
            
            // Load Jovan sprite
            Texture2D jovanTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Creatives/Jovan.png");
            if (jovanTexture != null)
            {
                // Configure as sprite
                string path = AssetDatabase.GetAssetPath(jovanTexture);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null && importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePivot = new Vector2(0.5f, 0f);
                    importer.spritePixelsPerUnit = 150f;
                    importer.filterMode = FilterMode.Point;
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
                
                Sprite jovanSprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (jovanSprite != null)
                {
                    spriteRenderer.sprite = jovanSprite;
                }
            }
            
            spriteRenderer.sortingOrder = 10;
            
            // Add physics
            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.linearDamping = 0f;
            rb.freezeRotation = true;
            
            // Add collider
            CapsuleCollider2D collider = player.AddComponent<CapsuleCollider2D>();
            collider.size = new Vector2(0.5f, 1.2f);
            collider.offset = new Vector2(0f, 0.6f);
            
            // Add simple movement script
            player.AddComponent<SimplePlayerMovement>();
            
            UnityEngine.Debug.Log("Jovan player created!");
        }
        
        private static void SetupCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                cam = camObj.AddComponent<Camera>();
                camObj.tag = "MainCamera";
            }
            
            cam.orthographic = true;
            cam.orthographicSize = 4f;
            cam.transform.position = new Vector3(0, 0, -10f);
            cam.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
            
            // Add audio listener if missing
            if (cam.GetComponent<AudioListener>() == null)
                cam.gameObject.AddComponent<AudioListener>();
        }
        #endif
    }
    
    /// <summary>
    /// Very simple movement for testing
    /// </summary>
    public class SimplePlayerMovement : MonoBehaviour
    {
        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float jumpForce = 8f;
        private bool isGrounded = false;
        private float horizontalInput;
        
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        
        void Update()
        {
            // Get input
            horizontalInput = Input.GetAxisRaw("Horizontal");
            
            // Jump
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            
            // Flip sprite based on direction
            if (horizontalInput > 0)
                spriteRenderer.flipX = false;
            else if (horizontalInput < 0)
                spriteRenderer.flipX = true;
        }
        
        void FixedUpdate()
        {
            // Move horizontally
            rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
        }
        
        void OnCollisionEnter2D(Collision2D collision)
        {
            // Simple ground check
            if (collision.contacts[0].normal.y > 0.5f)
            {
                isGrounded = true;
            }
        }
        
        void OnCollisionExit2D(Collision2D collision)
        {
            isGrounded = false;
        }
    }
}