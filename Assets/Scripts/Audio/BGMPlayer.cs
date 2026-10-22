using System.Collections;
using UnityEngine;

/// <summary>
/// “Ù¿÷≤•∑≈∆˜
/// </summary>
public class BGMPlayer : MonoBehaviour
{
    /// <summary>
    /// ≤•∑≈‘¥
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
    /// Õ£÷π≤•∑≈
    /// </summary>
    private void StopMusic() => bgm.Stop();

    /// <summary>
    /// ‘›Õ£
    /// </summary>
    private void Pause() => bgm.Pause();

    /// <summary>
    /// ºÃ–¯≤•∑≈
    /// </summary>
    private void UnPause() => bgm.UnPause();

    /// <summary>
    /// …Ë÷√“Ù¡ø
    /// </summary>
    /// <param name="volume"></param>
    public void SetVolume(float volume) => bgm.volume = volume;
}
