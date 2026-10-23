using UnityEngine;

public class CobCannonTarget : MonoBehaviour
{
    public CobCannon cobCannon;
    private bool firstClick = false;

    private Camera mainCamera;

    private void OnEnable()
    {
        firstClick = false;
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (this != null && gameObject != null)
        {
            Vector3 mousePosition = Input.mousePosition;
            Vector3 targetPos = mainCamera.ScreenToWorldPoint(mousePosition);
            targetPos.z = 0;
            transform.position = targetPos;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (!firstClick)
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
