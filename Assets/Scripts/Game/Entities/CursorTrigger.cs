using UnityEngine;

public class CursorTrigger : MonoBehaviour
{
    private Camera mainCamera;
    private Collider2D cursorCollider;

    private void Start()
    {
        mainCamera = Camera.main;
        cursorCollider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (Application.isMobilePlatform && !PointerInput.Pressed)
        {
            SetPointerActive(false);
            return;
        }

        SetPointerActive(true);

        Vector3 world = mainCamera.ScreenToWorldPoint(PointerInput.Position);
        world.z = 0f;
        transform.position = world;
    }

    private void SetPointerActive(bool active)
    {
        if (cursorCollider != null)
            cursorCollider.enabled = active;
    }
}
