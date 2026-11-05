using System.Collections.Generic;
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

        audioLoader = GetComponent<AudioLoader>();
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

    private AudioLoader audioLoader;

    /// <summary>
    /// 音效字典（用于通过名字快速查找对应音效）
    /// </summary>
    public readonly Dictionary<string, AudioClip> audioDict = new();

    private void OnEnable()
    {
        RefreshUI();
    }

    public void InitializedAudio(IList<AudioClip> loadedClips)
    {
        // 清空旧数据（防止重复初始化时叠加）
        audioDict.Clear();

        // 将所有音效存入字典
        for (int i = 0; i < loadedClips.Count; i++)
        {
            AudioClip clip = loadedClips[i];
            if (!audioDict.TryAdd(clip.name, clip))
            {
                Debug.LogWarning($"重复音效名称: {clip.name}");
            }
        }

        Debug.Log($"AudioManager 初始化完成，共注册 {audioDict.Count} 个音效。");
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
