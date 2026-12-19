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

    private BGMType[] bgmList;

    private Coroutine ContinuousPlayMusicCoroutine;

    private void OnEnable()
    {
        GameEvents.OnGamePause += Pause;
        GameEvents.OnGameUnPause += UnPause;
        GameEvents.OnGameOver += Pause;
        GameEvents.OnBGMPlay += PlayMusic;
        GameEvents.OnReturnToMenu += ReturnToMenu;
    }

    private void OnDisable()
    {
        GameEvents.OnGamePause -= Pause;
        GameEvents.OnGameUnPause -= UnPause;
        GameEvents.OnGameOver -= Pause;
        GameEvents.OnBGMPlay -= PlayMusic;
        GameEvents.OnReturnToMenu -= ReturnToMenu;
    }

    public void PlayMusic(BGMType clips, bool loop = true, bool restart = false)
    {
        if (!TryGetBGMClip(clips.ToString(), out AudioClip clip)) return;

        if (!restart && bgm.clip == clip && bgm.isPlaying)
        {
            bgm.loop = loop;
            return;
        }

        StopAllCoroutines();
        bgm.Stop();

        bgm.clip = clip;
        bgm.volume = AudioManager.Instance.BGMVolume;
        bgm.Play();
        bgm.loop = loop;
    }

    private void PlayMusic(BGMType[] bgms)
    {
        if (bgms == null || bgms.Length == 0) return;
        if (!TryGetBGMClip(bgms[0].ToString(), out AudioClip clip)) return;

        bgmList = bgms;
        StopAllCoroutines();
        bgm.Stop();

        bgm.clip = clip;
        bgm.volume = AudioManager.Instance.BGMVolume;
        bgm.Play();
        if (ContinuousPlayMusicCoroutine != null)
            StopCoroutine(ContinuousPlayMusicCoroutine);
        ContinuousPlayMusicCoroutine= StartCoroutine(PlayMusicIEnumerator(bgmList, 0));
    }

    private void RandomPlayMusic(BGMType[] bgms, int lastMusicIndex)
    {
        if (bgms == null || bgms.Length == 0)
            return;

        int random = 0;
        if (bgms.Length > 1)
        {
            do
            {
                random = Random.Range(0, bgms.Length);
            } while (random == lastMusicIndex);
        }

        if (!TryGetBGMClip(bgms[random].ToString(), out AudioClip clip))
            return;

        bgm.clip = clip;
        bgm.volume = AudioManager.Instance.BGMVolume;
        bgm.loop = false;
        bgm.Play();

        StartCoroutine(PlayMusicIEnumerator(bgms, random));
    }

    private IEnumerator PlayMusicIEnumerator(BGMType[] list, int lastMusicIndex)
    {  
        // 让出一帧，保证不会在同一个调用栈上递归
        yield return null;

        while (bgm.isPlaying)
        {
            yield return null;
        }
        RandomPlayMusic(list, lastMusicIndex);
    }

    /// <summary>
    /// 停止播放
    /// </summary>
    public void StopMusic()
    {
        StopAllCoroutines();
        bgm.Stop();
    }

    /// <summary>
    /// 暂停
    /// </summary>
    private void Pause()
    {
        StopAllCoroutines();
        bgm.Pause();
    }

    private void ReturnToMenu()
    {
        PlayMusic(BGMType.Title);
    }

    /// <summary>
    /// 继续播放
    /// </summary>
    private void UnPause()
    {
        bgm.UnPause();
        if (ContinuousPlayMusicCoroutine != null)
            StopCoroutine(ContinuousPlayMusicCoroutine);
        ContinuousPlayMusicCoroutine = StartCoroutine(PlayMusicIEnumerator(bgmList, 0));
    }

    /// <summary>
    /// 设置音量
    /// </summary>
    /// <param name="volume"></param>
    public void SetVolume(float volume) => bgm.volume = volume;

    /// <summary>
    /// 安全从字典提取音频，找不到就警告，不崩溃
    /// </summary>
    private bool TryGetBGMClip(string key, out AudioClip clip)
    {
        clip = null;
        if (AudioManager.Instance == null || AudioManager.Instance.audioDict == null)
        {
            Debug.LogError("AudioManager 或 audioDict 尚未初始化！");
            return false;
        }

        if (AudioManager.Instance.audioDict.TryGetValue(key, out clip) && clip != null)
            return true;

        Debug.LogError($"[BGMPlayer] 找不到名为 {key} 的背景音乐！请检查音频文件是否叫这个名字。");
        return false;
    }
}
