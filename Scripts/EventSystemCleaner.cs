using UnityEngine;
using UnityEngine.EventSystems;

// Ensures there is exactly one EventSystem at runtime.
[DefaultExecutionOrder(-1000)]
public class EventSystemCleaner : MonoBehaviour
{
    void Awake()
    {
        // Find all EventSystem instances in the scene (including inactive)
        EventSystem[] systems = Resources.FindObjectsOfTypeAll<EventSystem>();

        if (systems == null || systems.Length <= 1) return;

        // Keep the first one and destroy any others to avoid duplicate EventSystem warnings
        bool keptOne = false;
        foreach (var s in systems)
        {
            if (s == null) continue;
            // Skip EventSystems that belong to prefabs not in scene (editor-only)
            if (s.gameObject.scene.rootCount == 0) continue;

            if (!keptOne)
            {
                keptOne = true;
                continue;
            }

            // Destroy duplicates
            Debug.Log("EventSystemCleaner: Destroying duplicate EventSystem: " + s.gameObject.name);
            Destroy(s.gameObject);
        }
    }
}
