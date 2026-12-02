using UnityEngine;
using UnityEngine.InputSystem;

public abstract class LevelMechanism : MonoBehaviour
{
    [Header("是否为关卡初始机制")]
    [SerializeField] protected bool originActive;

    [Header("机制出现的波次")]
    [SerializeField] protected int changeWave;

    private void Start()
    {
        if (originActive)
            MechanismEvent();
        else
            ZombieSpawner.Instance.OnWaveChanged += ArrivalWave;
    }

    private void OnDisable()
    {
        if (!originActive)
            ZombieSpawner.Instance.OnWaveChanged -= ArrivalWave;
    }

    protected abstract void MechanismEvent();

    protected void ArrivalWave()
    {
        if (ZombieSpawner.Instance.Wave == changeWave)
        {
            MechanismEvent();
            ZombieSpawner.Instance.OnWaveChanged -= ArrivalWave;
        }
    }

    private void OnApplicationPause(bool pause)
    {
        if (!pause)
            RecoverFromBackground();
    }

    private void OnApplicationFocus(bool focus)
    {
        if (focus)
            RecoverFromBackground();
    }

    private void RecoverFromBackground()
    {
        Debug.Log($"[切屏恢复] timeScale={Time.timeScale} pause={PauseManager.Instance.isPause}");

        // 时间被冻住（暂停状态没配对）
        if (!PauseManager.Instance.isPause)
            Time.timeScale = PauseManager.Instance.GameSpeed;

        // 音频被系统静音
        AudioListener.pause = false;

        // 触摸设备被 Input System 后台禁用
        if (Touchscreen.current != null)
            InputSystem.ResetDevice(Touchscreen.current, true);

        if (Mouse.current != null)
            InputSystem.ResetDevice(Mouse.current, true);

        // 自己缓存的指针状态
        PointerInput.Reset();
    }
}
