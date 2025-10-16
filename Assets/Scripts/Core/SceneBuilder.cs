using UnityEngine;

namespace ReunionInTheDark.Core
{
    /// <summary>
    /// Simple scene builder - attach to any GameObject and click Build Scene in Inspector
    /// </summary>
    public class SceneBuilder : MonoBehaviour
    {
        [Header("Build Controls")]
        [SerializeField] private bool buildOnStart = true;
        
        [Header("Asset References")]
        [SerializeField] private Texture2D bedroomTexture;
        [SerializeField] private Texture2D jovanTexture;
        
        void Start()
        {
            if (buildOnStart)
            {
                BuildScene();
            }
        }
        
        [ContextMenu("Build Scene")]
        public void BuildScene()
        {
            SetupCamera();
            CreateApartmentBackground();
            CreateFloorAndWalls();
            CreateJovanPlayer();
            
            Debug.Log("Scene built! Use A/D to move, Space to jump.");
        }
        
        void SetupCamera()
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.orthographic = true;
                cam.orthographicSize = 4f;
                cam.transform.position = new Vector3(0, 0, -10f);
                cam.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
            }
        }
        
        void CreateApartmentBackground()
        {
            GameObject existing = GameObject.Find("ApartmentBackground");
            if (existing != null) return;
            
            GameObject bg = new GameObject("ApartmentBackground");
            SpriteRenderer sr = bg.AddComponent<SpriteRenderer>();
            sr.sortingOrder = -10;
            
            // Load the bedroom texture from Resources or use the one assigned in Inspector
            if (bedroomTexture == null)
            {
                // Try to load from Resources folder
                bedroomTexture = Resources.Load<Texture2D>("Creatives/Bedroom_1_NoDoor");
            }
            
            if (bedroomTexture != null)
            {
                // Create sprite from bedroom texture
                Sprite bgSprite = Sprite.Create(bedroomTexture, 
                    new Rect(0, 0, bedroomTexture.width, bedroomTexture.height), 
                    new Vector2(0.5f, 0.5f), 100f);
                sr.sprite = bgSprite;
                
                // Scale it appropriately for the scene
                bg.transform.localScale = new Vector3(0.015f, 0.015f, 1f);
            }
            else
            {
                // Fallback if texture not found
                sr.color = new Color(0.3f, 0.3f, 0.4f);
                bg.transform.localScale = new Vector3(20f, 10f, 1f);
                Debug.LogWarning("Bedroom texture not found! Please assign it in the Inspector or move Bedroom_1_NoDoor.jpg to Assets/Resources/Creatives/");
            }
        }
        
        void CreateFloorAndWalls()
        {
            // Floor
            if (GameObject.Find("Floor") == null)
            {
                GameObject floor = new GameObject("Floor");
                floor.transform.position = new Vector3(0, -3.5f, 0);
                BoxCollider2D floorCol = floor.AddComponent<BoxCollider2D>();
                floorCol.size = new Vector2(20f, 1f);
            }
            
            // Left Wall
            if (GameObject.Find("LeftWall") == null)
            {
                GameObject leftWall = new GameObject("LeftWall");
                leftWall.transform.position = new Vector3(-7f, 0f, 0f);
                BoxCollider2D leftCol = leftWall.AddComponent<BoxCollider2D>();
                leftCol.size = new Vector2(1f, 10f);
            }
            
            // Right Wall
            if (GameObject.Find("RightWall") == null)
            {
                GameObject rightWall = new GameObject("RightWall");
                rightWall.transform.position = new Vector3(7f, 0f, 0f);
                BoxCollider2D rightCol = rightWall.AddComponent<BoxCollider2D>();
                rightCol.size = new Vector2(1f, 10f);
            }
        }
        
        void CreateJovanPlayer()
        {
            GameObject existing = GameObject.Find("JovanPlayer");
            if (existing != null) return;
            
            GameObject player = new GameObject("JovanPlayer");
            player.transform.position = new Vector3(0, -2f, 0);
            player.tag = "Player";
            
            // Sprite
            SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 10;
            
            // Load Jovan texture from Resources or use the one assigned in Inspector
            if (jovanTexture == null)
            {
                // Try to load from Resources folder
                jovanTexture = Resources.Load<Texture2D>("Creatives/Jovan");
            }
            
            if (jovanTexture != null)
            {
                // Create sprite from Jovan texture
                Sprite jovanSprite = Sprite.Create(jovanTexture, 
                    new Rect(0, 0, jovanTexture.width, jovanTexture.height), 
                    new Vector2(0.5f, 0f), 150f); // Pivot at bottom center
                sr.sprite = jovanSprite;
            }
            else
            {
                // Fallback - create a simple colored sprite
                sr.color = Color.blue;
                Texture2D tex = new Texture2D(32, 64);
                Color[] pixels = new Color[32 * 64];
                for (int i = 0; i < pixels.Length; i++)
                    pixels[i] = Color.white;
                tex.SetPixels(pixels);
                tex.Apply();
                
                Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 32, 64), new Vector2(0.5f, 0f), 100f);
                sr.sprite = sprite;
                
                Debug.LogWarning("Jovan texture not found! Please assign it in the Inspector or move Jovan.png to Assets/Resources/Creatives/");
            }
            
            // Physics
            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.freezeRotation = true;
            
            // Collider
            CapsuleCollider2D col = player.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(0.5f, 1.2f);
            col.offset = new Vector2(0f, 0.6f);
            
            // Movement
            player.AddComponent<BasicMovement>();
        }
    }
    
    /// <summary>
    /// Very basic movement controller
    /// </summary>
    public class BasicMovement : MonoBehaviour
    {
        private Rigidbody2D rb;
        private SpriteRenderer sr;
        private bool grounded;
        
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            sr = GetComponent<SpriteRenderer>();
        }
        
        void Update()
        {
            // Horizontal movement
            float move = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                move = -1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                move = 1f;
            
            rb.linearVelocity = new Vector2(move * 5f, rb.linearVelocity.y);
            
            // Flip sprite
            if (move != 0 && sr != null)
                sr.flipX = move < 0;
            
            // Jump
            if (Input.GetKeyDown(KeyCode.Space) && grounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 8f);
            }
        }
        
        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.contacts.Length > 0 && col.contacts[0].normal.y > 0.5f)
                grounded = true;
        }
        
        void OnCollisionExit2D(Collision2D col)
        {
            grounded = false;
        }
    }
}