using UnityEngine;

public class CobCannonTarget : MonoBehaviour
{
    public CobCannon cobCannon;
    private bool firstClick = false;

    private Camera mainCamera;
    private Camera MainCamera
    {
        get
        {
            if (mainCamera == null)
                mainCamera = Camera.main;
            return mainCamera;
        }
    }

    protected static readonly bool MobileMode = Application.isMobilePlatform;

    private void OnEnable()
    {
        firstClick = false;
    }

    private void Update()
    {
        if (this != null && gameObject != null)
        {
            Vector3 mousePosition = PointerInput.Position;
            Vector3 targetPos = MainCamera.ScreenToWorldPoint(mousePosition);
            targetPos.z = 0;
            transform.position = targetPos;
        }

        if (PointerInput.PressedThisFrame)
        {
            if (!firstClick && MobileMode)
            {
                firstClick = true;
                return;
            }
            if (cobCannon == null)
                return;

            cobCannon.Action(transform.position);

            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
    }
}
