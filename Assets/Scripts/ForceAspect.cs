using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ForceAspect : MonoBehaviour
{
    Camera cam;

    void Awake() => cam = GetComponent<Camera>();

    void Update()
    {
        float k = (4f / 3f) / ((float)Screen.width / Screen.height);
        cam.rect = k <= 1f
            ? new Rect((1f - k) / 2f, 0f, k, 1f)
            : new Rect(0f, (1f - 1f / k) / 2f, 1f, 1f / k);
    }
}