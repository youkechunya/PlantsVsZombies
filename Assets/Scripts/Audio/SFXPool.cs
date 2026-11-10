using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class SFXPool : MonoBehaviour
{
    /// <summary>
    /// 音效池
    /// </summary>
    private readonly Queue<AudioSource> audioSourcePool = new();
    /// <summary>
    /// 当前正在使用的音效
    /// </summary>
    private readonly List<AudioSource> activeAudioSources = new();

    [SerializeField] private List<AudioClip> nonRepeatClips = new();

    private readonly List<AudioSource> pausedSources = new();

    private void OnEnable()
    {
        GameEvents.OnGamePause += Pause;
        GameEvents.OnGameUnPause += UnPause;
        GameEvents.OnGameOver += GameOver;
        GameEvents.OnReturnToMenu += ReturnToMenu;
    }

    private void Start()
    {
        // 初始化音效池
        for (int i = 0; i < 20; i++)
        {
            AudioSource audio = gameObject.AddComponent<AudioSource>();
            audioSourcePool.Enqueue(audio);
        }
    }

    private void OnDisable()
    {
        GameEvents.OnGamePause -= Pause;
        GameEvents.OnGameUnPause -= UnPause;
        GameEvents.OnGameOver -= GameOver;
        GameEvents.OnReturnToMenu -= ReturnToMenu;
    }

    /// <summary>
    /// 播放音效
    /// </summary>
    /// <param name="clipName"></param>
    /// <param name="pitchVariation"></param>
    public void PlaySFX(string clipName, float pitchVariation = 0, bool loop = false)
    {
        if (!AudioLoader.IsReady)
            return;

        // 如果当前可用音效池为空则直接跳过
        if (audioSourcePool.Count == 0)
            return;

        if (!AudioManager.Instance.audioDict.TryGetValue(clipName, out var clip))
        {
            Debug.LogError($"未找到音效: {clipName}");
            return;
        }
        // 如果被标记为不可同时播放的音频且当前正在播放该音频就跳过
        if (nonRepeatClips.Exists(item => item.name == clipName) &&
            activeAudioSources.Exists(item => item.clip.name == clipName))
            return;

        // 从音效池中取出播放器
        AudioSource audio = audioSourcePool.Dequeue();
        audio.clip = clip;
        audio.loop = loop;
        audio.volume = AudioManager.Instance.SFXVolume;

        // 如果该音效需要修改音调
        if (pitchVariation > 0)
        {
            // 随机修改音调
            audio.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        }
        audio.Play();
        activeAudioSources.Add(audio);
        // 等音效播放完就返回音效池
        if (!loop)
            StartCoroutine(ReturnToPool(audio, audio.clip.length));
    }

    /// <summary>
    /// 将播放器延迟返回音效池
    /// </summary>
    /// <param name="source"></param>
    /// <param name="returnDelay"></param>
    /// <returns></returns>
    private IEnumerator ReturnToPool(AudioSource source, float returnDelay)
    {
        yield return new WaitForSeconds(returnDelay);
        audioSourcePool.Enqueue(source);
        activeAudioSources.Remove(source);
    }

    private void Pause()
    {
        // 先把已经在播的音效全部冻结
        pausedSources.Clear();
        foreach (var source in activeAudioSources)
        {
            if (source == null || !source.isPlaying)
                continue;

            source.Pause();
            pausedSources.Add(source);
        }

        // 再播暂停音效（新取一个源，上面没冻它，所以能正常响）
        PlaySFX(SfxType.pause);
    }

    private void UnPause()
    {
        foreach (var source in pausedSources)
        {
            if (source != null)
                source.UnPause();
        }
        pausedSources.Clear();

        PlaySFX(SfxType.buttonClick);
    }

    private void ReturnToMenu()
    {
        PlaySFX(SfxType.graveButton);
        foreach (var audio in activeAudioSources)
        {
            audio.Stop();
            audio.loop = false;
            audio.clip = null;
            audioSourcePool.Enqueue(audio);
        }
        activeAudioSources.Clear();
    }

    private void GameOver()
    {
        PlaySFX(SfxType.gameover); ;
    }

    /// <summary>
    /// 设置音量
    /// </summary>
    /// <param name="volume"></param>
    public void SetVolume(float volume)
    {
        foreach (var source in activeAudioSources)
        {
            source.volume = volume;
        }
    }

    public void FadeOutAndStop(string clipName, float fadeDuration)
    {
        AudioSource target = activeAudioSources.Find(
            s => s.clip != null && s.clip.name == clipName);

        if (target == null)
            return;

        StartCoroutine(FadeOutCoroutine(target, fadeDuration));
    }

    private IEnumerator FadeOutCoroutine(AudioSource audio, float duration)
    {
        float startVolume = audio.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            // 把音量从 startVolume 线性插值到 0
            audio.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
            yield return null;
        }

        audio.volume = 0f;
        audio.Stop(); // 音量归零后再真正停止
        audio.volume = startVolume; // 恢复原音量，方便下次复用


        activeAudioSources.Remove(audio);
        audioSourcePool.Enqueue(audio);
    }
}
