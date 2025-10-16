using UnityEngine;

/// <summary>
/// Automatically removes duplicate AudioListeners on scene start
/// Place this on any GameObject in your scene
/// </summary>
public class AudioListenerCleanup : MonoBehaviour
{
    void Awake()
    {
        AudioListener[] listeners = FindObjectsOfType<AudioListener>();
        
        if (listeners.Length > 1)
        {
            Debug.LogWarning($"Found {listeners.Length} AudioListeners. Removing extras...");
            
            // Keep the first one (usually on the main gameplay camera)
            // Prefer the one on "RegularCamera" if it exists
            AudioListener keepListener = null;
            
            foreach (var listener in listeners)
            {
                if (listener.gameObject.name == "RegularCamera")
                {
                    keepListener = listener;
                    break;
                }
            }
            
            // If no RegularCamera found, just keep the first one
            if (keepListener == null)
            {
                keepListener = listeners[0];
            }
            
            // Destroy all others
            foreach (var listener in listeners)
            {
                if (listener != keepListener)
                {
                    Debug.Log($"Removing AudioListener from {listener.gameObject.name}");
                    DestroyImmediate(listener);
                }
            }
            
            Debug.Log($"✅ Kept AudioListener on {keepListener.gameObject.name}");
        }
    }
}
