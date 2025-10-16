using UnityEngine;

public class SimpleGameSetup : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Setting up Jovan in apartment!");
        SetupGame();
    }
    
    void SetupGame()
    {
        // Setup camera
        SetupCamera();
        
        // Create apartment background
        CreateBackground();
        
        // Create floor for walking
        CreateFloor();
        
        // Create Jovan player
        CreateJovan();
        
        Debug.Log("Game ready! Use A/D or Arrow Keys to move, Space to jump!");
    }
    
    void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
            camObj.AddComponent<AudioListener>();
        }
        
        cam.orthographic = true;
        cam.orthographicSize = 4f;
        cam.transform.position = new Vector3(0, 0, -10f);
        cam.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
    }
    
    void CreateBackground()
    {
        GameObject bg = GameObject.CreatePrimitive(PrimitiveType.Quad);
        bg.name = "ApartmentBackground";
        bg.transform.position = new Vector3(0, 0, 1f);
        bg.transform.localScale = new Vector3(15f, 8f, 1f);
        
        Renderer renderer = bg.GetComponent<Renderer>();
        renderer.material.color = new Color(0.3f, 0.3f, 0.35f); // Gray apartment color
        
        // Destroy the collider so it's just visual
        Destroy(bg.GetComponent<Collider>());
    }
    
    void CreateFloor()
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor";
        floor.transform.position = new Vector3(0, -3f, 0);
        floor.transform.localScale = new Vector3(15f, 0.5f, 1f);
        
        // Convert to 2D collider
        Destroy(floor.GetComponent<BoxCollider>());
        floor.AddComponent<BoxCollider2D>();
        
        // Make it dark gray
        floor.GetComponent<Renderer>().material.color = new Color(0.2f, 0.2f, 0.2f);
    }
    
    void CreateJovan()
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Jovan";
        player.transform.position = new Vector3(0, -1.5f, 0);
        player.transform.localScale = new Vector3(0.5f, 1f, 0.5f);
        
        // Make Jovan blue-ish (placeholder for actual sprite)
        player.GetComponent<Renderer>().material.color = new Color(0.3f, 0.4f, 0.8f);
        
        // Convert to 2D physics
        Destroy(player.GetComponent<CapsuleCollider>());
        CapsuleCollider2D col2D = player.AddComponent<CapsuleCollider2D>();
        
        // Add Rigidbody2D for physics
        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        
        // Add movement script
        player.AddComponent<JovanMovement>();
    }
}

// Simple movement for Jovan
public class JovanMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isGrounded = false;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        // Horizontal movement
        float moveX = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            moveX = -5f;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            moveX = 5f;
        
        rb.linearVelocity = new Vector2(moveX, rb.linearVelocity.y);
        
        // Jump
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 8f);
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Floor")
            isGrounded = true;
    }
    
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Floor")
            isGrounded = false;
    }
}