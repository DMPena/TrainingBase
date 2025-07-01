using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Highlightable : MonoBehaviour
{
    [Header("Highlight Settings")]
    [SerializeField] private Material highlightMaterial;
    [SerializeField] private Material outlineMaterial;
    [SerializeField] private bool useOutlineOnly = false;

    // Add these fields
    [SerializeField] private bool pulseHighlight = false;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private Color pulseColor = Color.yellow;

    private Material[] defaultMaterials;
    private Renderer rend;

    private bool isPulsing = false;
    private float pulseTime = 0f;

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        defaultMaterials = rend.sharedMaterials;
    }

    private void Update()
    {
        if (isPulsing && highlightMaterial != null)
        {
            pulseTime += Time.deltaTime * pulseSpeed;
            float emission = (Mathf.Sin(pulseTime) + 1f) * 0.5f; // 0 to 1
            Color finalColor = pulseColor * Mathf.LinearToGammaSpace(emission);
            highlightMaterial.SetColor("_EmissionColor", finalColor);
        }
    }

    public void Highlight(bool highlight, bool pulse = false)
    {
        if (highlight)
        {
            isPulsing = pulse;
            pulseTime = 0f;
            if (useOutlineOnly && outlineMaterial != null)
            {
                // Set only the outline material (assuming outline shader overlays original)
                Material[] mats = new Material[defaultMaterials.Length + 1];
                defaultMaterials.CopyTo(mats, 0);
                mats[mats.Length - 1] = outlineMaterial;
                rend.materials = mats;
            }
            else if (highlightMaterial != null)
            {
                // Replace all materials with the highlight material
                Material[] mats = new Material[defaultMaterials.Length];
                for (int i = 0; i < mats.Length; i++)
                    mats[i] = highlightMaterial;
                rend.materials = mats;
            }
        }
        else
        {
            isPulsing = false;
            // Restore original materials
            rend.materials = defaultMaterials;
        }
    }

    public void SetUseOutlineOnly(bool value)
    {
        useOutlineOnly = value;
    }
}