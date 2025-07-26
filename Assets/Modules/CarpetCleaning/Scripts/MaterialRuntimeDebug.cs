using UnityEngine;

public class MaterialRuntimeDebug : MonoBehaviour
{
    public Renderer targetRenderer;
    public string textureProperty = "_MaskTex";

    void Start()
    {
        if (targetRenderer == null)
        {
            Debug.LogError("[MaterialRuntimeDebug] No targetRenderer assigned.");
            return;
        }
        var mat = targetRenderer.material;
        Debug.Log($"[MaterialRuntimeDebug] Material name: {mat.name}");
        Debug.Log($"[MaterialRuntimeDebug] Shader: {mat.shader.name}");
        if (mat.HasProperty(textureProperty))
        {
            var tex = mat.GetTexture(textureProperty);
            Debug.Log($"[MaterialRuntimeDebug] Property '{textureProperty}' found. Texture: {tex}");
        }
        else
        {
            Debug.LogWarning($"[MaterialRuntimeDebug] Property '{textureProperty}' NOT found on material.");
        }
    }
}
