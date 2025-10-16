using UnityEngine;
using System.Collections.Generic;

namespace ReunionInTheDark.Core
{
    /// <summary>
    /// Smooth camera controller for 2-player cooperative gameplay
    /// Automatically tracks both players with smart framing and smooth transitions
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Follow Settings")]
        [SerializeField] private float followSpeed = 2f;
        [SerializeField] private float lookAheadDistance = 2f;
        [SerializeField] private float smoothTime = 0.3f;
        
        [Header("Zoom Settings")]
        [SerializeField] private float minZoom = 3f;
        [SerializeField] private float maxZoom = 8f;
        [SerializeField] private float zoomPadding = 2f;
        [SerializeField] private float zoomSpeed = 1f;
        
        [Header("Bounds")]
        [SerializeField] private bool useBounds = true;
        [SerializeField] private Vector2 minBounds = new Vector2(-20f, -10f);
        [SerializeField] private Vector2 maxBounds = new Vector2(20f, 10f);
        
        [Header("Debug")]
        [SerializeField] private bool showGizmos = false;
        
        // Internal variables
        private Camera cam;
        private Vector3 targetPosition;
        private float targetZoom;
        private Vector3 velocity = Vector3.zero;
        private float zoomVelocity = 0f;
        
        // Player tracking
        private List<Transform> players = new List<Transform>();
        private Vector3 centroid;
        private float maxDistance;
        
        private void Awake()
        {
            cam = GetComponent<Camera>();
            if (cam == null)
            {
                cam = gameObject.AddComponent<Camera>();
            }
            
            // Ensure orthographic for 2D
            cam.orthographic = true;
            targetZoom = cam.orthographicSize;
        }
        
        private void Start()
        {
            FindPlayers();
            InitializePosition();
        }
        
        private void LateUpdate()
        {
            UpdatePlayerList();
            
            if (players.Count > 0)
            {
                CalculateTargetPosition();
                CalculateTargetZoom();
                UpdateCameraPosition();
                UpdateCameraZoom();
            }
        }
        
        private void FindPlayers()
        {
            // Find all player objects
            GameObject[] playerObjects = GameObject.FindGameObjectsWithTag("Player");
            
            players.Clear();
            foreach (GameObject playerObj in playerObjects)
            {
                if (playerObj != null)
                    players.Add(playerObj.transform);
            }
            
            // Fallback: search by name
            if (players.Count == 0)
            {
                for (int i = 1; i <= 2; i++)
                {
                    GameObject player = GameObject.Find($"Player{i}");
                    if (player != null)
                        players.Add(player.transform);
                }
            }
            
            UnityEngine.Debug.Log($"[CameraController] Found {players.Count} players to track");
        }
        
        private void UpdatePlayerList()
        {
            // Remove null references
            players.RemoveAll(p => p == null);
            
            // Try to find players again if list is empty
            if (players.Count == 0)
            {
                FindPlayers();
            }
        }
        
        private void CalculateTargetPosition()
        {
            if (players.Count == 0) return;
            
            // Calculate centroid of all players
            centroid = Vector3.zero;
            foreach (Transform player in players)
            {
                centroid += player.position;
            }
            centroid /= players.Count;
            
            // Add look-ahead based on average player movement
            Vector3 averageVelocity = Vector3.zero;
            int validPlayers = 0;
            
            foreach (Transform player in players)
            {
                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    averageVelocity += (Vector3)rb.linearVelocity;
                    validPlayers++;
                }
            }
            
            if (validPlayers > 0)
            {
                averageVelocity /= validPlayers;
                Vector3 lookAhead = averageVelocity.normalized * lookAheadDistance;
                centroid += lookAhead;
            }
            
            // Set target position (keep current Z)
            targetPosition = new Vector3(centroid.x, centroid.y, transform.position.z);
            
            // Apply bounds
            if (useBounds)
            {
                targetPosition.x = Mathf.Clamp(targetPosition.x, minBounds.x, maxBounds.x);
                targetPosition.y = Mathf.Clamp(targetPosition.y, minBounds.y, maxBounds.y);
            }
        }
        
        private void CalculateTargetZoom()
        {
            if (players.Count <= 1)
            {
                targetZoom = (minZoom + maxZoom) / 2f;
                return;
            }
            
            // Find the maximum distance between any two players
            maxDistance = 0f;
            for (int i = 0; i < players.Count; i++)
            {
                for (int j = i + 1; j < players.Count; j++)
                {
                    float distance = Vector3.Distance(players[i].position, players[j].position);
                    if (distance > maxDistance)
                        maxDistance = distance;
                }
            }
            
            // Calculate required zoom to fit both players
            float requiredZoom = (maxDistance / 2f) + zoomPadding;
            targetZoom = Mathf.Clamp(requiredZoom, minZoom, maxZoom);
        }
        
        private void UpdateCameraPosition()
        {
            // Smooth movement to target position
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
        }
        
        private void UpdateCameraZoom()
        {
            // Smooth zoom to target size
            float currentZoom = cam.orthographicSize;
            cam.orthographicSize = Mathf.SmoothDamp(currentZoom, targetZoom, ref zoomVelocity, smoothTime * zoomSpeed);
        }
        
        private void InitializePosition()
        {
            if (players.Count > 0)
            {
                // Set initial position immediately without smoothing
                CalculateTargetPosition();
                CalculateTargetZoom();
                transform.position = targetPosition;
                cam.orthographicSize = targetZoom;
            }
        }
        
        // Public methods for external control
        public void AddPlayer(Transform playerTransform)
        {
            if (!players.Contains(playerTransform))
            {
                players.Add(playerTransform);
            }
        }
        
        public void RemovePlayer(Transform playerTransform)
        {
            players.Remove(playerTransform);
        }
        
        public void SetBounds(Vector2 min, Vector2 max)
        {
            minBounds = min;
            maxBounds = max;
            useBounds = true;
        }
        
        public void DisableBounds()
        {
            useBounds = false;
        }
        
        public void SetZoomLimits(float min, float max)
        {
            minZoom = min;
            maxZoom = max;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }
        
        public void FocusOnPosition(Vector3 position, float zoom = -1f)
        {
            targetPosition = new Vector3(position.x, position.y, transform.position.z);
            if (zoom > 0f)
            {
                targetZoom = Mathf.Clamp(zoom, minZoom, maxZoom);
            }
        }
        
        // Debug visualization
        private void OnDrawGizmosSelected()
        {
            if (!showGizmos) return;
            
            // Draw bounds
            if (useBounds)
            {
                Gizmos.color = Color.yellow;
                Vector3 boundsCenter = new Vector3((minBounds.x + maxBounds.x) / 2f, (minBounds.y + maxBounds.y) / 2f, 0f);
                Vector3 boundsSize = new Vector3(maxBounds.x - minBounds.x, maxBounds.y - minBounds.y, 1f);
                Gizmos.DrawWireCube(boundsCenter, boundsSize);
            }
            
            // Draw target position
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(targetPosition, 0.5f);
            
            // Draw player connections
            if (players.Count > 1)
            {
                Gizmos.color = Color.red;
                for (int i = 0; i < players.Count; i++)
                {
                    for (int j = i + 1; j < players.Count; j++)
                    {
                        if (players[i] != null && players[j] != null)
                        {
                            Gizmos.DrawLine(players[i].position, players[j].position);
                        }
                    }
                }
            }
            
            // Draw centroid
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(centroid, 0.3f);
        }
        
        private void OnValidate()
        {
            // Ensure reasonable values
            followSpeed = Mathf.Max(0.1f, followSpeed);
            smoothTime = Mathf.Max(0.1f, smoothTime);
            minZoom = Mathf.Max(0.1f, minZoom);
            maxZoom = Mathf.Max(minZoom, maxZoom);
            zoomPadding = Mathf.Max(0f, zoomPadding);
        }
    }
}