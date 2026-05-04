using UnityEngine;

public class CameraFixScreen : MonoBehaviour
{
    private Camera cam;

    [Header("基准设置")]
    public float baseOrthographicSize = 3f;      // 1920×1080时的 orthographicSize
    public float baseWidth = 1920f;              // 基准宽度
    public float baseHeight = 1080f;             // 基准高度

    private float constantHalfWidth;              // 恒定横向半宽
    private int lastScreenWidth;
    private int lastScreenHeight;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (cam.orthographic)
        {
            float baseAspect = baseWidth / baseHeight;
            constantHalfWidth = baseOrthographicSize * baseAspect;
            UpdateCameraSize();
        }
    }

    void Update()
    {
        if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
        {
            UpdateCameraSize();
        }
    }

    void UpdateCameraSize()
    {
        if (!cam.orthographic || Screen.height == 0) return;

        float currentAspect = (float)Screen.width / Screen.height;
        cam.orthographicSize = constantHalfWidth / currentAspect;

        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;
    }
}