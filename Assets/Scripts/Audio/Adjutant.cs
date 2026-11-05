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

    private void OnEnable()
    {
        GameEvents.OnGameOver += GameOver;
    }

    private void OnDisable()
    {
        GameEvents.OnGameOver -= GameOver;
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

        if (!AudioManager.Instance.audioDict.TryGetValue(TheWholeSound.ToString(), out var clip))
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
