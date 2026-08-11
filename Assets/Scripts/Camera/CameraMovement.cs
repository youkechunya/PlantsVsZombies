using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [Header("边界触发区域（屏幕百分比）")]
    [Range(0f, 0.5f)]
    public float edgeSize = 0.05f;

    public float moveSpeed = 10f;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = GetComponent<Camera>();
        if (mainCamera == null)
        {
            Debug.LogError("请将此脚本挂载到 Camera 组件上");
            return;
        }
    }

    void Update()
    {
        if (mainCamera == null) return;



        Vector3 moveDirection = Vector3.zero;

        // 获取鼠标在屏幕上的归一化位置（0~1）
        Vector2 mousePos = new(
            Input.mousePosition.x / Screen.width,
            Input.mousePosition.y / Screen.height
        );

        if (mousePos.x < edgeSize)
            moveDirection += Vector3.left;
        else if (mousePos.x > 1 - edgeSize)
            moveDirection += Vector3.right;

        if (mousePos.y < edgeSize)
            moveDirection += Vector3.down;
        else if (mousePos.y > 1 - edgeSize)
            moveDirection += Vector3.up;

        // 如果有方向输入，移动相机
        if (moveDirection != Vector3.zero)
        {
            // 归一化避免斜向移动速度过快
            moveDirection.Normalize();

            float speed = moveSpeed * mainCamera.orthographicSize * 0.2f;

            // 移动相机
            Vector3 targetPos = transform.position + speed * Time.deltaTime * moveDirection;

            transform.position = targetPos;
        }
    }
}
