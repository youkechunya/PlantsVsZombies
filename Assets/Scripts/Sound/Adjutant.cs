using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Adjutant : MonoBehaviour
{
    /// <summary>
    /// 播放源
    /// </summary>
    [SerializeField] private AudioSource adjutant;

    /// <summary>
    /// 副官索引（1.盟军   2.苏军）
    /// </summary>
    public int adjutantIndex;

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
    /// <param name="clipName"></param>
    /// <param name="pitchVariation"></param>
    public void PlaySound(string clipName)
    {
        if (adjutantIndex == 1) clipName = clipName.Insert(0, "ceva");
        else if (adjutantIndex == 2) clipName = clipName.Insert(0, "csof");

        if (!audioDict.TryGetValue(clipName, out var clip))
        {
            Debug.LogError($"未找到音效: {clipName}");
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
        PlaySound("missionfail");
    }
}
