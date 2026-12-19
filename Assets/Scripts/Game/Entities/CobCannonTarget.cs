using UnityEngine;

public class CobCannonTarget : MonoBehaviour
{
    public CobCannon cobCannon;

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

    private FocusLines focusLines;

    private enum MobileState { None, Selected, Aiming }
    private MobileState mobileState = MobileState.None;

    private bool wasPressed;

    private void OnEnable()
    {
        focusLines = new FocusLines();
        mobileState = MobileState.None;
        wasPressed = false;
    }

    private void Update()
    {
        if (this == null || gameObject == null)
            return;

        if (MobileMode)
            UpdateMobile();
        else
            UpdatePC();
    }

    private void UpdateMobile()
    {
        bool pressed = PointerInput.Pressed;
        bool releasedThisFrame = wasPressed && !pressed;

        // 持续更新目标位置（任何状态下都跟随指针，保证 Selected 时位置也对）
        UpdateTargetPosition();

        switch (mobileState)
        {
            case MobileState.None:
                if (releasedThisFrame)
                {
                    mobileState = MobileState.Selected;
                    UpdateFocusLines();
                }
                break;

            case MobileState.Selected:
                if (PointerInput.PressedThisFrame)
                {
                    mobileState = MobileState.Aiming;
                }
                break;

            case MobileState.Aiming:
                if (pressed)
                {
                    UpdateFocusLines();
                }
                // 松手 → 释放
                else if (releasedThisFrame)
                {
                    ReleaseOrCancel();
                }
                break;
        }

        wasPressed = pressed;
    }

    // 更新预测线显示
    private void UpdateFocusLines()
    {
        Vector3Int cellPosition = GridManager.grid.WorldToCell(transform.position);
        if (GridManager.Instance.CheckLegalGrid(cellPosition))
            focusLines.Show(cellPosition);
        else
            focusLines.Hide();
    }

    // 松手释放或取消
    private void ReleaseOrCancel()
    {
        mobileState = MobileState.None;

        Vector3Int cellPosition = GridManager.grid.WorldToCell(transform.position);
        if (!GridManager.Instance.CheckLegalGrid(cellPosition))
        {
            focusLines.Hide();
            cobCannon.CancelTarget();
            focusLines.Dispose();
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
            return;
        }

        if (cobCannon == null)
        {
            focusLines.Dispose();
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
            return;
        }

        cobCannon.Action(transform.position);
        focusLines.Dispose();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void UpdatePC()
    {
        UpdateTargetPosition();

        if (PointerInput.PressedThisFrame)
        {
            if (cobCannon == null)
                return;

            cobCannon.Action(transform.position);
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
    }

    // 根据指针位置更新目标世界坐标
    private void UpdateTargetPosition()
    {
        Vector3 mousePosition = PointerInput.Position;
        Vector3 targetPos = MainCamera.ScreenToWorldPoint(mousePosition);
        targetPos.z = 0;
        transform.position = targetPos;
    }
}
