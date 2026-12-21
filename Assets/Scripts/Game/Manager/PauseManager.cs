using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        if (speedSlider == null)
        {
            Debug.LogError("忘记挂 speedSlider 组件啦！");
            return;
        }
        if (speedKnob == null)
        {
            Debug.LogError("忘记挂 speedKnob 组件啦！");
            return;
        }
    }

    private float gameSpeed = 1.0f;
    public float GameSpeed
    {
        get { return gameSpeed; }
        set
        {
            gameSpeed = value;

            // 非暂停状态才更新速度
            if (isPause)
                return;

            Time.timeScale = gameSpeed;
        }
    }
    [SerializeField] private Slider speedSlider;
    [SerializeField] private RectTransform speedKnob;

    /// <summary>
    /// 时间状态：1为减速，2为正常，3为中速，4为快速
    /// </summary>
    [SerializeField] private TimeState currentState;
    public TimeState CurrentState
    {
        get { return currentState; }
        set
        {
            currentState = value;

            if (!initialized)
            {
                initialized = true;
                SetTimeState(currentState);
            }
        }
    }
    public TimeState lastState = TimeState.Normal;

    [SerializeField] private float[] speedValues = { 0.3f, 1f, 2f, 3f };

    /// <summary>
    /// 判断当前是否暂停
    /// </summary>
    public bool isPause;

    private bool initialized;

    public TMP_Text timeDecelerationText;

    private void OnEnable()
    {
        GameEvents.OnGamePause += Pause;
        GameEvents.OnGameUnPause += UnPause;
        GameEvents.OnGameOver += Pause;
        GameEvents.OnReturnToMenu += ReturnToMenu;
        GameEvents.OnRestartGame += UnPause;
        InputManager.Instance.gameInput.GamePlay.SpeedDeceleration.performed += SpeedDeceleration;
        initialized = false;
    }

    private void OnDisable()
    {
        GameEvents.OnGamePause -= Pause;
        GameEvents.OnGameUnPause -= UnPause;
        GameEvents.OnGameOver -= Pause;
        GameEvents.OnReturnToMenu -= ReturnToMenu;
        InputManager.Instance.gameInput.GamePlay.SpeedDeceleration.performed -= SpeedDeceleration;
    }

    private void Pause()
    {
        if (isPause) return;

        isPause = true;
        Time.timeScale = 0.0f;
    }

    private void UnPause()
    {
        if (!isPause) return;

        isPause = false;
        Time.timeScale = CurrentState == TimeState.Decelerated ? speedValues[0] : GameSpeed;
    }

    /// <summary>
    /// 设置当前速度
    /// </summary>
    /// <param name="newState"></param>
    private void SetTimeState(TimeState newState)
    {
        if (newState == TimeState.Decelerated)
        {
            // 记录当前速度状态
            lastState = CurrentState;
        }
        // 更新当前速度状态
        CurrentState = newState;
        // 获取当前速度状态的值
        float newSpeed = speedValues[(int)newState - 1];
        // 如果当前状态是时缓
        if (newState == TimeState.Decelerated)
        {
            // 直接设置速度而不需要更新 UI
            Time.timeScale = newSpeed;
            if (timeDecelerationText != null)
                timeDecelerationText.color = Color.blue;
        }
        else
        {
            // 设置速度且更新 UI
            GameSpeed = newSpeed;
            if (timeDecelerationText != null)
                timeDecelerationText.color = Color.green;
            UpdateSpeedUI();
        }
    }

    /// <summary>
    /// 通过 UI 修改游戏速度
    /// </summary>
    public void OnChangeGameSpeed()
    {
        SetTimeState((TimeState)speedSlider.value);
    }

    /// <summary>
    /// 更新滑块 UI
    /// </summary>
    private void UpdateSpeedUI()
    {
        float knobPos = Mathf.Lerp(-68f, 68f, (gameSpeed - 1) / 2);
        speedKnob.anchoredPosition = new Vector3(knobPos, 1);
    }

    /// <summary>
    /// 对于时缓的处理
    /// </summary>
    public void ToggleTimeDeceleration()
    {
        if (!GlobalManager.Instance.InTheGame || isPause)
            return;

        // 如果当前为时缓状态就切回正常状态
        if (CurrentState == TimeState.Decelerated)
            SetTimeState(lastState);
        // 否则就进入时缓状态
        else
            SetTimeState(TimeState.Decelerated);
    }

    private void SpeedDeceleration(InputAction.CallbackContext ctx) => ToggleTimeDeceleration();

    private void ReturnToMenu()
    {
        if (CurrentState == TimeState.Decelerated)
            SetTimeState(lastState);
    }
}
