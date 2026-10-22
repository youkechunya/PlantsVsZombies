using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Adjutant : MonoBehaviour
{
    /// <summary>
    /// 播放源
    /// </summary>
    [SerializeField] private AudioSource adjutant;

    /// <summary>
    /// 副官
    /// </summary>
    public AdjutantType adjutantIndex;

    /// <summary>
    /// 音效库
    /// </summary>
    [SerializeField] private List<AudioClip> allClips = new();

    /// <summary>
    /// 音效字典（用于通过名字快速查找对应音效）
    /// </summary>
    private readonly Dictionary<string, AudioClip> audioDict = new();

    private void OnEnable()
    {
        GameEvents.OnGameOver += GameOver;
    }

    private void OnDisable()
    {
        GameEvents.OnGameOver -= GameOver;
    }

    private void Start()
    {
        // 将所有音效存入字典
        for (int i = 0; i < allClips.Count; i++)
        {
            if (!audioDict.TryAdd(allClips[i].name, allClips[i]))
            {
                Debug.LogWarning($"重复音效名称: {allClips[i].name}");
            }
        }
    }

    /// <summary>
    /// 播放音效
    /// </summary>
    /// <param name="sound"></param>
    public void PlaySound(AdjutantSound sound)
    {
        StringBuilder TheWholeSound = new();
        // 盟军
        if (adjutantIndex == AdjutantType.Eva) TheWholeSound.Append("ceva");
        // 苏军
        else if (adjutantIndex == AdjutantType.Sofia) TheWholeSound.Append("csof");
        // 尤里
        else if (adjutantIndex == AdjutantType.Yuri) TheWholeSound.Append("cyur");
        // 无副官
        else return;

        int soundToInt = (int)sound;
        string soundId = soundToInt.ToString("D3");
        TheWholeSound.Append(soundId);

        if (!audioDict.TryGetValue(TheWholeSound.ToString(), out var clip))
        {
            Debug.LogError($"未找到音效: {TheWholeSound}");
            return;
        }
        if (adjutant.isPlaying)
            return;
        adjutant.clip = clip;
        adjutant.volume = AudioManager.Instance.SFXVolume;
        adjutant.Play();
    }

    private void GameOver()
    {
        PlaySound(AdjutantSound.MissionFailed);
    }
}
