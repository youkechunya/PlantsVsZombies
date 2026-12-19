using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 统一的指针输入。手机上锁定第一根手指，避免多指来回跳。
/// </summary>
public static class PointerInput
{
    /// <summary>
    /// 当前生效的手指 ID
    /// </summary>
    private static int activeTouchId = -1;

    /// <summary>
    /// 屏幕坐标
    /// </summary>
    public static Vector2 Position { get; private set; }

    /// <summary>
    /// 当前是否按着
    /// </summary>
    public static bool Pressed { get; private set; }

    /// <summary>
    /// 这一帧是不是刚按下
    /// </summary>
    public static bool PressedThisFrame { get; private set; }

    private static bool pressConsumed;

    public static void Tick()
    {
        bool wasPressed = Pressed;

        if (Application.isMobilePlatform)
            TickTouch();
        else
            TickPointer();

        PressedThisFrame = Pressed && !wasPressed && !pressConsumed;
        pressConsumed = false;
    }

    /// <summary>
    /// 指针是不是正指着 target
    /// 按下那一帧用它做判定，不用等物理帧产生触发器事件。
    /// </summary>
    public static bool IsPointerOver(Transform target)
    {
        if (target == null)
            return false;

        Camera cam = Camera.main;
        if (cam == null)
            return false;

        Vector2 world = cam.ScreenToWorldPoint(Position);
        Collider2D[] hits = Physics2D.OverlapPointAll(world);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] != null && hits[i].transform.IsChildOf(target))
                return true;
        }

        return false;
    }

    private static void TickPointer()
    {
        // InputSystem 的鼠标指针
        Pointer pointer = Pointer.current;
        if (pointer == null)
        {
            Pressed = false;
            return;
        }

        Position = pointer.position.ReadValue();
        Pressed = pointer.press.isPressed;
    }

    private static void TickTouch()
    {
        // InputSystem 的触屏
        Touchscreen screen = Touchscreen.current;
        if (screen == null)
        {
            Pressed = false;
            return;
        }

        // 没有锁定手指时，只认刚按下的那根
        if (activeTouchId < 0)
        {
            foreach (var touch in screen.touches)
            {
                if (touch.press.wasPressedThisFrame)
                {
                    activeTouchId = touch.touchId.ReadValue();
                    break;
                }
            }

            if (activeTouchId < 0)
            {
                Pressed = false;
                return;
            }
        }

        foreach (var touch in screen.touches)
        {
            if (!touch.press.isPressed)
                continue;

            if (touch.touchId.ReadValue() != activeTouchId)
                continue;
            
            Position = touch.position.ReadValue();
            Pressed = true;
            return;
        }

        activeTouchId = -1;
        Pressed = false;
    }

    public static void Reset()
    {
        activeTouchId = -1;
        Pressed = false;
        PressedThisFrame = false;
    }

    /// <summary>
    /// 这次按下已经被别的交互消费掉（选道具、移动植物等），
    /// 这一帧不要再让植物/僵尸把它当成点击
    /// </summary>
    public static void ConsumePress()
    {
        pressConsumed = true;
        PressedThisFrame = false;
    }
}
