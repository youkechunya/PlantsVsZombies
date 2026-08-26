using UnityEngine;
using UnityEngine.EventSystems;

public class MiniMap : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler
{
    public Camera miniMapCamera;

    private Camera mainCamera;
    private CameraMovement cameraMovement;
    private bool isDragging = false;

    private void Start()
    {
        cameraMovement = FindAnyObjectByType<CameraMovement>();
        if (cameraMovement != null)
        {
            mainCamera = cameraMovement.mainCamera;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (mainCamera == null || cameraMovement == null || !GlobalManager.Instance.InTheGame || !cameraMovement.movable)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint);

        MoveCameraToLocalPoint(localPoint);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (mainCamera == null || cameraMovement == null || !isDragging || !GlobalManager.Instance.InTheGame || !cameraMovement.movable)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint);

        MoveCameraToLocalPoint(localPoint);
    }

    private void MoveCameraToLocalPoint(Vector2 localPoint)
    {
        Rect rect = (transform as RectTransform).rect;
        Vector2 uv = new(
            (localPoint.x - rect.x) / rect.width,
            (localPoint.y - rect.y) / rect.height);

        uv.x = Mathf.Clamp01(uv.x);
        uv.y = Mathf.Clamp01(uv.y);

        Vector3 viewport = (Vector3)uv;
        Ray ray = miniMapCamera.ViewportPointToRay(viewport);
        Vector3 worldPos = ray.origin;

        worldPos.z = mainCamera.transform.position.z;

        worldPos.x = Mathf.Clamp(worldPos.x, 0, cameraMovement.edgeX);
        worldPos.y = Mathf.Clamp(worldPos.y, cameraMovement.edgeY, 0);

        mainCamera.transform.position = worldPos;
    }

    private void OnDestroy()
    {
        isDragging = false;
    }
}