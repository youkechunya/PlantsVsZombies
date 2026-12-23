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
    private Vector2 pressStartScreen;
    private bool dragged;

    private void OnEnable()
    {
        focusLines = new FocusLines();
        mobileState = MobileState.None;
        wasPressed = PointerInput.Pressed;
        pressStartScreen = PointerInput.Position;
        dragged = false;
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

        // 持续更新目标位置（任何状态下都跟随指针）
        UpdateTargetPosition();

        switch (mobileState)
        {
            case MobileState.None:
                if (pressed)
                {
                    // 刚按下记一下起点，用来区分“点击”和“拖动”
                    if (!wasPressed)
                    {
                        pressStartScreen = PointerInput.Position;
                        dragged = false;
                    }
                    float threshold = Screen.width * 0.02f;
                    if ((PointerInput.Position - pressStartScreen).sqrMagnitude > threshold * threshold)
                        dragged = true;

                    UpdateFocusLines();
                }
                else if (releasedThisFrame)
                {
                    if (dragged)
                    {
                        // 从玉米炮上拖过来，松手直接发射
                        ReleaseOrCancel();
                    }
                    else
                    {
                        // 只是点了一下，松手先选中，不发射
                        mobileState = MobileState.Selected;
                        UpdateFocusLines();
                    }
                }
                break;

            case MobileState.Selected:
                // 选中后线跟着指针走；再按一下就进入瞄准
                if (PointerInput.PressedThisFrame)
                    mobileState = MobileState.Aiming;

                UpdateFocusLines();
                break;

            case MobileState.Aiming:
                if (pressed)
                {
                    UpdateFocusLines();
                }
                else if (releasedThisFrame)
                {
                    // 松手这一帧先画线再发射，保证能看到落点
                    UpdateFocusLines();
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

        if (cobCannon == null)
        {
            focusLines.Hide();
            focusLines.Dispose();
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
            return;
        }

        Vector3Int cellPosition = GridManager.grid.WorldToCell(transform.position);
        if (!GridManager.Instance.CheckLegalGrid(cellPosition))
        {
            focusLines.Hide();
            cobCannon.CancelTarget();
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
