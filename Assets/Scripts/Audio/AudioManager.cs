using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
            Destroy(gameObject);

        if (bgmPlayer == null)
        {
            Debug.LogError("BGMPlayer 未赋值！！！这个要自己手动赋值的！");
            return;
        }
        if (sfxPool == null)
        {
            Debug.LogError("SFXPool 未赋值！！！这个要自己手动赋值的！");
            return;
        }
        if (adjutant == null)
        {
            Debug.LogError("你的副官语言未赋值！！！这个要自己手动赋值的！");
            return;
        }
    }

    /// <summary>
    /// 音乐大小
    /// </summary>
    [Range(0, 1)][SerializeField] private float bgmVolume = 1f;
    public float BGMVolume
    {
        get => bgmVolume;
        set
        {
            bgmVolume = value;
            bgmPlayer.SetVolume(BGMVolume);
            UpdateBGMVolumeUI();
        }
    }
    /// <summary>
    /// 音效大小
    /// </summary>
    [Range(0, 1)][SerializeField] private float sfxVolume = 1f;
    public float SFXVolume
    {
        get => sfxVolume;
        set
        {
            sfxVolume = value;
            sfxPool.SetVolume(SFXVolume);
            UpdateSFXVolumeUI();
        }
    }

    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    // 滑块
    [SerializeField] private RectTransform bgmKnob;
    [SerializeField] private RectTransform sfxKnob;

    public BGMPlayer bgmPlayer;
    public SFXPool sfxPool;
    public Adjutant adjutant;

    private void OnEnable()
    {
        RefreshUI();
    }

    /// <summary>
    /// 当音乐滑块被滑动时
    /// </summary>
    public void OnBGMSoundChanged()
    {
        BGMVolume = bgmSlider.value;
    }

    /// <summary>
    /// 当音效滑块被滑动时
    /// </summary>
    public void OnSFXSoundChanged()
    {
        SFXVolume = sfxSlider.value;
    }

    private void RefreshUI()
    {
        UpdateBGMVolumeUI();
        UpdateSFXVolumeUI();
    }

    private void UpdateBGMVolumeUI()
    {
        float knobPos = Mathf.Lerp(-68f, 68f, BGMVolume);
        bgmKnob.anchoredPosition = new Vector3(knobPos, 1);
    }

    private void UpdateSFXVolumeUI()
    {
        float knobPos = Mathf.Lerp(-68f, 68f, SFXVolume);
        sfxKnob.anchoredPosition = new Vector3(knobPos, 1);
    }
}
