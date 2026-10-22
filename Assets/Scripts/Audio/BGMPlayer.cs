using System.Collections;
using UnityEngine;

/// <summary>
/// 音乐播放器
/// </summary>
public class BGMPlayer : MonoBehaviour
{
    /// <summary>
    /// 播放源
    /// </summary>
    [SerializeField] private AudioSource bgm;

    private void OnEnable()
    {
        GameEvents.OnGamePause += Pause;
        GameEvents.OnGameUnPause += UnPause;
        GameEvents.OnGameOver += Pause;
        GameEvents.OnBGMPlay += PlayMusic;
        GameEvents.OnReturnToMenu += StopMusic;
    }

    private void OnDisable()
    {
        GameEvents.OnGamePause -= Pause;
        GameEvents.OnGameUnPause -= UnPause;
        GameEvents.OnGameOver -= Pause;
        GameEvents.OnBGMPlay -= PlayMusic;
        GameEvents.OnReturnToMenu -= StopMusic;
    }

    public void PlayMusic(AudioClip clips, bool loop = true)
    {
        bgm.clip = clips;
        bgm.volume = AudioManager.Instance.BGMVolume;
        bgm.Play();
        bgm.loop = loop;
    }

    private void PlayMusic(AudioClip[] clips)
    {
        bgm.clip = clips[0];
        bgm.volume = AudioManager.Instance.BGMVolume;
        bgm.Play();
        StartCoroutine(PlayMusicIEnumerator(clips[0], clips, 0));
    }

    private void RandomPlayMusic(AudioClip[] clips, int lastMusicIndex)
    {
        int random;
        if (clips.Length != 1)
        {
            do
            {
                random = Random.Range(0, clips.Length);
            } while (random == lastMusicIndex);
            StartCoroutine(PlayMusicIEnumerator(clips[random], clips, random));
        }
        else
        {
            StartCoroutine(PlayMusicIEnumerator(clips[0], clips, 0));
        }
    }

    private IEnumerator PlayMusicIEnumerator(AudioClip clip, AudioClip[] list, int lastMusicIndex)
    {
        yield return new WaitForSeconds(clip.length);
        RandomPlayMusic(list, lastMusicIndex);
    }

    /// <summary>
    /// 停止播放
    /// </summary>
    private void StopMusic() => bgm.Stop();

    /// <summary>
    /// 暂停
    /// </summary>
    private void Pause() => bgm.Pause();

    /// <summary>
    /// 继续播放
    /// </summary>
    private void UnPause() => bgm.UnPause();

    /// <summary>
    /// 设置音量
    /// </summary>
    /// <param name="volume"></param>
    public void SetVolume(float volume) => bgm.volume = volume;
}
