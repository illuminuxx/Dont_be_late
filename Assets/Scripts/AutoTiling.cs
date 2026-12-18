using UnityEngine;

[ExecuteAlways]
public class AutoTiling : MonoBehaviour
{
    public enum Surface { Wall, Floor }
    public Surface surface;
    public float tileSize = 3f;

    void OnEnable() => Apply();
    void OnValidate() => Apply();

    void Apply()
    {
        var rend = GetComponent<Renderer>();
        if (!rend) return;

        Vector3 s = transform.lossyScale;
        Vector2 size = surface == Surface.Wall
            ? new Vector2(Mathf.Max(s.x, s.z), s.y)
            : new Vector2(s.x, s.z);

        var block = new MaterialPropertyBlock();
        block.SetVector("_BaseMap_ST",
            new Vector4(size.x / tileSize, size.y / tileSize, 0f, 0f));
        rend.SetPropertyBlock(block);
    }
}