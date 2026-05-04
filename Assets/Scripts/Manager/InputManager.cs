using UnityEngine;

[DefaultExecutionOrder(-100)]
public class InputManager : MonoBehaviour
{
    /// <summary>
    /// 只用于唯一性的事件注册（如时缓按键），不要为其注册放置等事件！
    /// </summary>
    public static Game gameInput;

    private void Awake()
    {
        gameInput = new Game();
        gameInput.Enable();
    }
}
