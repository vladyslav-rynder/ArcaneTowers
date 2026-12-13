using UnityEngine;

[ExecuteAlways]
public class CameraAspect : MonoBehaviour
{
    public float targetWidth = 10.8f;
    public float targetHeight = 19.2f;
    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        Adjust();
    }

    private void Update()
    {
        Adjust();
    }

    public void Adjust()
    {
        if (cam == null) cam = GetComponent<Camera>();
        if (cam == null) return;

        float targetAspect = targetWidth / targetHeight;
        float windowAspect = (float)Screen.width / Mathf.Max(1, Screen.height);

        if (windowAspect > targetAspect)
        {
            float inset = 1f - (targetAspect / windowAspect);
            cam.rect = new Rect(inset * 0.5f, 0f, 1f - inset, 1f);
        }
        else
        {
            float inset = 1f - (windowAspect / targetAspect);
            cam.rect = new Rect(0f, inset * 0.5f, 1f, 1f - inset);
        }

        cam.orthographicSize = targetHeight * 0.5f;
    }
}
