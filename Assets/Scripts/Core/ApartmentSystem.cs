using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

namespace ReunionInTheDark.Core
{
    /// <summary>
    /// Advanced apartment room system for modular level construction
    /// Creates interactive rooms with proper collision, lighting, and atmosphere
    /// </summary>
    public class ApartmentSystem : MonoBehaviour
    {
        [Header("Room Configuration")]
        [SerializeField] private RoomData[] availableRooms;
        [SerializeField] private Material roomMaterial;
        [SerializeField] private bool generateColliders = true;
        
        [Header("Lighting System")]
        [SerializeField] private GameObject lightPrefab;
        [SerializeField] private Color ambientLightColor = new Color(0.2f, 0.25f, 0.3f);
        [SerializeField] private float ambientLightIntensity = 0.5f;
        
        [Header("Interactive Elements")]
        [SerializeField] private LayerMask interactiveLayerMask = -1;
        [SerializeField] private Material highlightMaterial;
        
        // Internal references
        private Camera mainCamera;
        private List<ApartmentRoom> loadedRooms = new List<ApartmentRoom>();
        private Dictionary<string, GameObject> roomObjects = new Dictionary<string, GameObject>();
        
        private void Awake()
        {
            InitializeSystem();
        }
        
        private void Start()
        {
            SetupBasicApartment();
        }
        
        private void InitializeSystem()
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                GameObject cameraObj = new GameObject("Main Camera");
                mainCamera = cameraObj.AddComponent<Camera>();
                cameraObj.AddComponent<AudioListener>();
                cameraObj.tag = "MainCamera";
            }
            
            SetupLighting();
        }
        
        private void SetupLighting()
        {
            // Configure 2D lighting for atmospheric apartment feel
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambientLightColor;
            RenderSettings.ambientIntensity = ambientLightIntensity;
        }
        
        public void SetupBasicApartment()
        {
            CreateJovanBedroom();
            CreateHallway();
            SetupCamera();
            
            UnityEngine.Debug.Log("[ApartmentSystem] Basic apartment layout created");
        }
        
        private void CreateJovanBedroom()
        {
            // Create the main bedroom using the provided apartment design
            GameObject bedroom = new GameObject("JovanBedroom");
            bedroom.transform.SetParent(transform);
            
            // Background sprite (using the bedroom image)
            CreateRoomBackground(bedroom, "Bedroom_1_NoDoor", Vector3.zero, new Vector3(12f, 8f, 1f));
            
            // Create interactive elements based on the room design
            CreateBed(bedroom, new Vector3(-4f, -2f, 0f));
            CreateDesk(bedroom, new Vector3(3f, -1.5f, 0f));
            CreateWindow(bedroom, new Vector3(0f, 1f, 0f));
            CreateBookshelf(bedroom, new Vector3(-5.5f, -1f, 0f));
            CreatePosters(bedroom);
            
            // Invisible walls for boundaries
            CreateRoomBoundaries(bedroom, new Vector3(0f, 0f, 0f), new Vector3(12f, 8f, 1f));
            
            // Atmospheric lighting
            CreateRoomLighting(bedroom, new Vector3(0f, 2f, -1f), new Color(1f, 0.9f, 0.7f), 3f);
            CreateRoomLighting(bedroom, new Vector3(3f, 0f, -1f), new Color(1f, 0.95f, 0.8f), 2f); // Desk lamp
            
            roomObjects["JovanBedroom"] = bedroom;
        }
        
        private void CreateRoomBackground(GameObject parent, string spriteName, Vector3 position, Vector3 scale)
        {
            GameObject background = new GameObject("Background");
            background.transform.SetParent(parent.transform);
            background.transform.position = position;
            background.transform.localScale = scale;
            
            SpriteRenderer renderer = background.AddComponent<SpriteRenderer>();
            
            // Load the bedroom sprite
            Texture2D bedroomTexture = Resources.Load<Texture2D>($"Creatives/{spriteName}");
            if (bedroomTexture == null)
            {
                // Try loading from Assets/Creatives
                string path = $"Assets/Creatives/{spriteName}.jpg";
                #if UNITY_EDITOR
                bedroomTexture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                #endif
            }
            
            if (bedroomTexture != null)
            {
                Sprite bedroomSprite = Sprite.Create(bedroomTexture, 
                    new Rect(0, 0, bedroomTexture.width, bedroomTexture.height), 
                    new Vector2(0.5f, 0.5f), 100f);
                renderer.sprite = bedroomSprite;
            }
            else
            {
                // Fallback: Create a colored background
                renderer.color = new Color(0.3f, 0.35f, 0.4f);
                renderer.sprite = CreateColorSprite(Color.white);
            }
            
            renderer.sortingLayerName = "Background";
            renderer.sortingOrder = -10;
        }
        
        private Sprite CreateColorSprite(Color color)
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        }
        
        private void CreateBed(GameObject parent, Vector3 position)
        {
            GameObject bed = CreateInteractiveObject(parent, "Bed", position, new Vector3(2f, 1f, 1f), new Color(0.4f, 0.3f, 0.2f));
            
            // Add memory fragment on the bed
            GameObject note = CreateInteractiveObject(bed, "JovanNote", position + new Vector3(0.5f, 0.5f, 0f), new Vector3(0.3f, 0.1f, 0.1f), new Color(1f, 1f, 0.8f));
            note.AddComponent<Collectibles.MemoryFragment>().SetMemoryType("bedroom_note");
        }
        
        private void CreateDesk(GameObject parent, Vector3 position)
        {
            GameObject desk = CreateInteractiveObject(parent, "Desk", position, new Vector3(1.5f, 0.8f, 0.8f), new Color(0.6f, 0.4f, 0.2f));
            
            // Add drawing on desk
            GameObject drawing = CreateInteractiveObject(desk, "JovanDrawing", position + new Vector3(0f, 0.5f, 0f), new Vector3(0.4f, 0.1f, 0.3f), new Color(0.9f, 0.9f, 0.9f));
            drawing.AddComponent<Collectibles.MemoryFragment>().SetMemoryType("childhood_drawing");
        }
        
        private void CreateWindow(GameObject parent, Vector3 position)
        {
            GameObject window = CreateInteractiveObject(parent, "Window", position, new Vector3(2.5f, 2f, 0.2f), new Color(0.7f, 0.9f, 1f, 0.3f));
            
            // Window view effect
            GameObject windowGlow = new GameObject("WindowGlow");
            windowGlow.transform.SetParent(window.transform);
            windowGlow.transform.position = position + new Vector3(0f, 0f, -0.5f);
            
            Light windowLight = windowGlow.AddComponent<Light>();
            windowLight.type = LightType.Point;
            windowLight.color = new Color(0.7f, 0.8f, 1f);
            windowLight.intensity = 1.5f;
            windowLight.range = 8f;
        }
        
        private void CreateBookshelf(GameObject parent, Vector3 position)
        {
            GameObject bookshelf = CreateInteractiveObject(parent, "Bookshelf", position, new Vector3(0.5f, 2.5f, 0.3f), new Color(0.5f, 0.3f, 0.2f));
            
            // Add books as small interactive elements
            for (int i = 0; i < 3; i++)
            {
                GameObject book = CreateInteractiveObject(bookshelf, $"Book_{i}", 
                    position + new Vector3(0f, -0.8f + i * 0.8f, 0.2f), 
                    new Vector3(0.3f, 0.1f, 0.2f), 
                    new Color(0.2f + i * 0.2f, 0.1f, 0.3f));
            }
        }
        
        private void CreatePosters(GameObject parent)
        {
            // Create posters on the walls (based on the bedroom image)
            Vector3[] posterPositions = {
                new Vector3(-5f, 1f, 0.1f),  // Left wall
                new Vector3(5f, 1f, 0.1f),   // Right wall
            };
            
            string[] posterTexts = { "ARTISTE", "BLUBO" }; // Serbian poster references
            
            for (int i = 0; i < posterPositions.Length; i++)
            {
                GameObject poster = CreateInteractiveObject(parent, $"Poster_{i}", posterPositions[i], new Vector3(0.8f, 1.2f, 0.1f), new Color(0.8f, 0.2f, 0.2f));
                
                // Add text to poster
                GameObject textObj = new GameObject("PosterText");
                textObj.transform.SetParent(poster.transform);
                textObj.transform.position = posterPositions[i] + new Vector3(0f, 0f, -0.1f);
                
                TextMesh textMesh = textObj.AddComponent<TextMesh>();
                textMesh.text = posterTexts[i];
                textMesh.fontSize = 20;
                textMesh.color = Color.white;
                textMesh.anchor = TextAnchor.MiddleCenter;
            }
        }
        
        private GameObject CreateInteractiveObject(GameObject parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent.transform);
            obj.transform.position = position;
            obj.transform.localScale = scale;
            
            Renderer renderer = obj.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default"));
            mat.color = color;
            renderer.material = mat;
            
            // Add collider for interaction
            if (generateColliders)
            {
                BoxCollider collider = obj.GetComponent<BoxCollider>();
                if (collider != null)
                    collider.isTrigger = false;
            }
            
            return obj;
        }
        
        private void CreateRoomBoundaries(GameObject parent, Vector3 center, Vector3 size)
        {
            // Create invisible walls for room boundaries
            Vector3[] wallPositions = {
                center + new Vector3(-size.x/2, 0, 0),  // Left wall
                center + new Vector3(size.x/2, 0, 0),   // Right wall
                center + new Vector3(0, -size.y/2, 0),  // Floor
                center + new Vector3(0, size.y/2, 0)    // Ceiling
            };
            
            Vector3[] wallScales = {
                new Vector3(0.2f, size.y, 1f),   // Left wall
                new Vector3(0.2f, size.y, 1f),   // Right wall
                new Vector3(size.x, 0.2f, 1f),   // Floor
                new Vector3(size.x, 0.2f, 1f)    // Ceiling
            };
            
            for (int i = 0; i < wallPositions.Length; i++)
            {
                GameObject wall = new GameObject($"Wall_{i}");
                wall.transform.SetParent(parent.transform);
                wall.transform.position = wallPositions[i];
                wall.transform.localScale = wallScales[i];
                
                BoxCollider wallCollider = wall.AddComponent<BoxCollider>();
                wallCollider.isTrigger = false;
                
                // Make walls invisible
                Renderer wallRenderer = wall.AddComponent<MeshRenderer>();
                wallRenderer.enabled = false;
                
                wall.layer = LayerMask.NameToLayer("Ground");
                if (wall.layer == -1) wall.layer = 0; // Default layer if Ground doesn't exist
            }
        }
        
        private void CreateRoomLighting(GameObject parent, Vector3 position, Color lightColor, float intensity)
        {
            GameObject lightObj = new GameObject($"RoomLight");
            lightObj.transform.SetParent(parent.transform);
            lightObj.transform.position = position;
            
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = lightColor;
            light.intensity = intensity;
            light.range = 10f;
            light.shadows = LightShadows.Soft;
        }
        
        private void CreateHallway()
        {
            GameObject hallway = new GameObject("Hallway");
            hallway.transform.SetParent(transform);
            hallway.transform.position = new Vector3(-15f, 0f, 0f);
            
            // Simple hallway background
            CreateRoomBackground(hallway, "Hallway", Vector3.zero, new Vector3(8f, 6f, 1f));
            CreateRoomBoundaries(hallway, Vector3.zero, new Vector3(8f, 6f, 1f));
            
            // Hallway lighting (cooler, fluorescent feel)
            CreateRoomLighting(hallway, new Vector3(0f, 2f, -1f), new Color(0.9f, 0.95f, 1f), 2.5f);
            
            roomObjects["Hallway"] = hallway;
        }
        
        private void SetupCamera()
        {
            if (mainCamera != null)
            {
                mainCamera.transform.position = new Vector3(0f, 0f, -10f);
                mainCamera.orthographic = true;
                mainCamera.orthographicSize = 5f;
                
                // Add camera controller for smooth following
                CameraController cameraController = mainCamera.gameObject.AddComponent<CameraController>();
            }
        }
        
        public GameObject GetRoom(string roomName)
        {
            return roomObjects.ContainsKey(roomName) ? roomObjects[roomName] : null;
        }
        
        public void ActivateRoom(string roomName)
        {
            foreach (var room in roomObjects)
            {
                room.Value.SetActive(room.Key == roomName);
            }
        }
        
        public void ShowAllRooms()
        {
            foreach (var room in roomObjects)
            {
                room.Value.SetActive(true);
            }
        }
    }
    
    [System.Serializable]
    public class RoomData
    {
        public string roomName;
        public Sprite backgroundSprite;
        public Vector3 roomSize;
        public InteractiveElement[] interactiveElements;
    }
    
    [System.Serializable]
    public class InteractiveElement
    {
        public string elementName;
        public Vector3 position;
        public Vector3 scale;
        public Color color;
        public bool isCollectible;
    }
    
    public class ApartmentRoom
    {
        public string name;
        public GameObject roomObject;
        public List<GameObject> interactiveElements;
        public bool isActive;
        
        public ApartmentRoom(string roomName, GameObject roomObj)
        {
            name = roomName;
            roomObject = roomObj;
            interactiveElements = new List<GameObject>();
            isActive = true;
        }
    }
}