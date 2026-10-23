using UnityEngine;

/// <summary>
/// 用于管理 Sprite 的碰撞
/// </summary>
public class CursorTrigger : MonoBehaviour
{
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        transform.position = mainCamera.ScreenToWorldPoint(Input.mousePosition);
    }
}
