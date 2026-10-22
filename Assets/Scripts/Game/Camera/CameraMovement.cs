using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    [Range(0f, 0.5f)]
    public float edgeSize = 0.05f;

    public float moveSpeed = 10f;
    public float fastMoveSpeed = 20f;

    public float dragSensitivity = 1.5f;
    public float dragDeadZone = 5f;

    public float edgeX = 10f;
    public float edgeY = -10f;

    public Camera mainCamera;
    private bool isDragging = false;
    private Vector2 dragStartMousePos;

    private float currentMoveSpeed;

    public bool movable;

    void Start()
    {
        mainCamera = GetComponent<Camera>();
        if (mainCamera == null)
        {
            Debug.LogError("请将此脚本挂载到 Camera 组件上");
            return;
        }

        currentMoveSpeed = moveSpeed;

        InputManager.Instance.gameInput.GamePlay.CameraSpeedUp.performed += SpeedUp;
        InputManager.Instance.gameInput.GamePlay.CameraSpeedUp.canceled += SpeedReset;
    }

    void Update()
    {
        if (mainCamera == null) return;

        if (!GlobalManager.Instance.InTheGame || !movable)
            return;

        CheckRightMouseDrag();

        HandleEdgeScroll();
    }

    public void Initialized(GridConfig map)
    {
        movable = map.cameraMovable;
        edgeX = 0.79f * map.grids[0].bottomRightCorner.y - 7.1f;
        edgeY = -1.25f * map.grids[0].bottomRightCorner.x + 8.1f;
    }

    private void HandleEdgeScroll()
    {
        Vector3 moveDirection = Vector3.zero;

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

        if (moveDirection != Vector3.zero)
        {
            moveDirection.Normalize();

            float edgeDistanceX = 0f;
            float edgeDistanceY = 0f;

            if (mousePos.x < edgeSize)
                edgeDistanceX = 1 - (mousePos.x / edgeSize);
            else if (mousePos.x > 1 - edgeSize)
                edgeDistanceX = 1 - ((1 - mousePos.x) / edgeSize);

            if (mousePos.y < edgeSize)
                edgeDistanceY = 1 - (mousePos.y / edgeSize);
            else if (mousePos.y > 1 - edgeSize)
                edgeDistanceY = 1 - ((1 - mousePos.y) / edgeSize);

            float edgeFactor = Mathf.Max(edgeDistanceX, edgeDistanceY);
            edgeFactor = Mathf.Clamp(edgeFactor, 0.3f, 1f);

            float speed = currentMoveSpeed * mainCamera.orthographicSize * 0.2f * edgeFactor;

            Vector3 targetPos = transform.position + speed * Time.deltaTime * moveDirection;
            targetPos.x = Mathf.Clamp(targetPos.x, 0, edgeX);
            targetPos.y = Mathf.Clamp(targetPos.y, edgeY, 0);
            transform.position = targetPos;
        }
    }

    private void CheckRightMouseDrag()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            dragStartMousePos = Input.mousePosition;
            isDragging = true;
        }

        if (isDragging && Mouse.current.rightButton.isPressed)
        {
            Vector2 currentMousePos = Input.mousePosition;

            Vector2 totalOffset = currentMousePos - dragStartMousePos;

            if (totalOffset.magnitude < dragDeadZone)
                return;

            Vector3 moveDirection = Vector3.zero;

            if (Mathf.Abs(totalOffset.x) > dragDeadZone)
            {
                moveDirection += totalOffset.x > 0 ? Vector3.right : Vector3.left;
            }

            if (Mathf.Abs(totalOffset.y) > dragDeadZone)
            {
                moveDirection += totalOffset.y > 0 ? Vector3.up : Vector3.down;
            }

            if (moveDirection != Vector3.zero)
            {
                moveDirection.Normalize();

                float distanceFactor = Mathf.Clamp01(totalOffset.magnitude / 100f);
                float speedFactor = Mathf.Lerp(0.5f, 1.5f, distanceFactor);

                float speed = currentMoveSpeed * mainCamera.orthographicSize * 0.2f * speedFactor;

                Vector3 targetPos = transform.position + speed * Time.deltaTime * moveDirection;
                targetPos.x = Mathf.Clamp(targetPos.x, 0, edgeX);
                targetPos.y = Mathf.Clamp(targetPos.y, edgeY, 0);
                transform.position = targetPos;
            }
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }
    }

    private void OnDestroy()
    {
        InputManager.Instance.gameInput.GamePlay.CameraSpeedUp.performed -= SpeedUp;
        InputManager.Instance.gameInput.GamePlay.CameraSpeedUp.canceled -= SpeedReset;
    }

    private void SpeedUp(InputAction.CallbackContext ctx)
    {
        currentMoveSpeed = fastMoveSpeed;
    }

    private void SpeedReset(InputAction.CallbackContext ctx)
    {
        currentMoveSpeed = moveSpeed;
    }
}