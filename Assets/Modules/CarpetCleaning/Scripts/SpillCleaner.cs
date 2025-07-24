using UnityEngine;

/// <summary>
/// Handles spill cleaning logic using a dynamic mask texture.
/// </summary>
public class SpillCleaner : MonoBehaviour
{
    [Header("Spill Settings")]
    public Renderer spillRenderer;
    public int maskResolution = 256;
    public float cleanRadius = 0.5f; // In world units

    private Texture2D maskTex;
    private Color32[] maskPixels;
    private Vector3 spillSize;

    // For visual debugging
    private Vector3? lastCleanWorldPos = null;
    private float lastCleanRadius = 0f;

    void Awake()
    {
        // Initialize mask: all dirty (visible)
        maskTex = new Texture2D(maskResolution, maskResolution, TextureFormat.Alpha8, false);
        maskPixels = new Color32[maskResolution * maskResolution];
        for (int i = 0; i < maskPixels.Length; i++)
            maskPixels[i] = new Color32(255, 255, 255, 255); // Dirty (visible)
        maskTex.SetPixels32(maskPixels);
        maskTex.Apply();
        spillRenderer.material.SetTexture("_MaskTex", maskTex);

        // Get spill plane bounds for radius calculation
        var mf = spillRenderer.GetComponent<MeshFilter>();
        spillSize = mf.mesh.bounds.size;
        Debug.Log($"Spill size: {spillSize}");
    }

    /// <summary>
    /// Cleans the spill at the mop tip using UV mapping.
    /// </summary>
    public void CleanAtMopTip(Transform mopTip, LayerMask spillLayerMask)
    {
        if (maskTex == null || maskPixels == null) {
            Debug.LogError("[SpillCleaner] Mask texture or pixels not initialized!");
            return;
        }

        Vector3 rayOrigin = mopTip.position;
        Vector3 rayDir = -Vector3.up;
        Debug.Log($"[SpillCleaner] Raycast from {rayOrigin} dir {rayDir} with layerMask {spillLayerMask}");

        if (Physics.Raycast(rayOrigin, rayDir, out RaycastHit hit, 2f, spillLayerMask))
        {
            Debug.Log($"[SpillCleaner] Raycast hit: {hit.collider.gameObject.name} at {hit.point}, UV: {hit.textureCoord}");
            Vector2 uv = hit.textureCoord;
            int x = Mathf.RoundToInt(uv.x * (maskResolution - 1));
            int y = Mathf.RoundToInt(uv.y * (maskResolution - 1));
            Debug.Log($"[SpillCleaner] Mask coords: x={x}, y={y}, maskResolution={maskResolution}");

            // Use a single radius for both axes to get a circular effect
            float avgSize = (spillSize.x + spillSize.z) * 0.5f;
            int radius = Mathf.Max(2, Mathf.RoundToInt(cleanRadius / avgSize * maskResolution));
            Debug.Log($"[SpillCleaner] Cleaning radius: radius={radius}");

            // Visual debug
            lastCleanWorldPos = hit.point;
            lastCleanRadius = cleanRadius;

            int cleaned = 0;
            for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -radius; dy <= radius; dy++)
                {
                    int px = x + dx;
                    int py = y + dy;
                    if (px >= 0 && px < maskResolution && py >= 0 && py < maskResolution)
                    {
                        float dist = Mathf.Sqrt(
                            (dx * dx + dy * dy) / (float)(radius * radius)
                        );
                        if (dist <= 1f) {
                            maskPixels[py * maskResolution + px] = new Color32(255, 255, 255, 0); // Clean (transparent)
                            cleaned++;
                        }
                    }
                }
            maskTex.SetPixels32(maskPixels);
            maskTex.Apply();
            Debug.Log($"[SpillCleaner] Cleaned {cleaned} pixels at mop tip position {mopTip.position}");
        } else {
            Debug.LogWarning("[SpillCleaner] Raycast did not hit any spill object.");
        }
    }

    /// <summary>
    /// Returns the percentage of the spill that is clean (alpha <= 128).
    /// </summary>
    public float GetCleanPercent()
    {
        int clean = 0;
        foreach (var px in maskPixels)
            if (px.a <= 128) clean++;
        float percent = (float)clean / maskPixels.Length;
        Debug.Log($"GetCleanPercent: clean={clean}, percent={percent:P2}");
        return percent;
    }

    // Draw gizmos in the editor to visualize the last cleaned area
    private void OnDrawGizmos()
    {
        if (lastCleanWorldPos.HasValue)
        {
            Gizmos.color = new Color(0f, 1f, 1f, 0.6f); // Cyan, semi-transparent
            Gizmos.DrawSphere(lastCleanWorldPos.Value, lastCleanRadius);
        }
    }
}


// public void CleanAtWorldPosition(Vector3 worldPos)
//     {
//         if (maskTex == null || maskPixels == null)
//         {
//             Debug.LogError("SpillCleaner: Mask texture or pixels not initialized!");
//             return;
//         }
//         if (spillRenderer == null)
//         {
//             Debug.LogError("SpillCleaner: spillRenderer is not assigned!");
//             return;
//         }
//         // Convert worldPos to mask coordinates
//         Vector3 local = spillRenderer.transform.InverseTransformPoint(worldPos) + spillSize * 0.5f;
//         int x = Mathf.RoundToInt(local.x / spillSize.x * maskResolution);
//         float sizeZ = spillSize.z != 0 ? spillSize.z : 1f; // fallback to 1 to avoid div by zero
//         int y = Mathf.RoundToInt(local.z / sizeZ * maskResolution);

//         int radiusX = Mathf.Max(1, Mathf.RoundToInt(cleanRadius / spillSize.x * maskResolution));
//         int radiusY = Mathf.Max(1, Mathf.RoundToInt(cleanRadius / sizeZ * maskResolution));

//         // Store for gizmo drawing
//         lastCleanWorldPos = worldPos;

//         for (int dx = -radiusX; dx <= radiusX; dx++)
//         for (int dy = -radiusY; dy <= radiusY; dy++)
//         {
//             int px = x + dx;
//             int py = y + dy;
//             if (px >= 0 && px < maskResolution && py >= 0 && py < maskResolution)
//             {
//                 float dist = Mathf.Sqrt(
//                     Mathf.Pow(dx / (float)radiusX, 2) +
//                     Mathf.Pow(dy / (float)radiusY, 2)
//                 );
//                 if (dist <= 1f)
//                     maskPixels[py * maskResolution + px] = new Color32(255,255,255,0); // Clean (transparent)
//             }
//         }
//         maskTex.SetPixels32(maskPixels);
//         maskTex.Apply();
//         Debug.Log($"Mask updated at world position {worldPos}");
//         Debug.Log(maskPixels[0]);
//         Debug.Log($"CleanAtWorldPosition: x={x}, y={y}, radiusX={radiusX}, radiusY={radiusY}");
//     }