using UnityEngine;
using Unity.Cinemachine;

public class CameraLensZone : MonoBehaviour
{
    [Header("Camera Settings")]
    public CinemachineCamera cinemachineCamera;
    public float targetLensSize = 25f;
    public float transitionSpeed = 2f;
    public float originalLensSize = 40f;

    private bool isPlayerInZone = false;
    private float currentTargetSize;

    void Start()
    {
        if (cinemachineCamera == null)
        {
            cinemachineCamera = FindObjectOfType<CinemachineCamera>();
        }

        if (cinemachineCamera != null)
        {
            currentTargetSize = cinemachineCamera.Lens.OrthographicSize;
            originalLensSize = cinemachineCamera.Lens.OrthographicSize;
        }
    }

    void Update()
    {
        if (cinemachineCamera != null)
        {
            // Smoothly interpolate to target size
            var lens = cinemachineCamera.Lens;
            lens.OrthographicSize = Mathf.Lerp(
                lens.OrthographicSize,
                currentTargetSize,
                Time.deltaTime * transitionSpeed
            );
            cinemachineCamera.Lens = lens;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isPlayerInZone)
        {
            isPlayerInZone = true;
            currentTargetSize = targetLensSize;
            Debug.Log("Camera zoom changed to: " + targetLensSize);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInZone = false;
            currentTargetSize = originalLensSize;
            Debug.Log("Camera zoom reset to: " + originalLensSize);
        }
    }
}