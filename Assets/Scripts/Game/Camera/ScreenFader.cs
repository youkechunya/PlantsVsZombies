using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    [SerializeField] private Image image;
    [SerializeField] private float fadeDuration = 1f;

    private Coroutine routine;

    // 音效
    private float volumeScale = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SetAlpha(0f);
    }

    public void FadeToBlack(Action onComplete = null)
    {
        // 记录玩家的音效大小
        if (AudioListener.volume > 0f)
            volumeScale = AudioListener.volume;

        Play(1f, onComplete);
    }

    public void FadeFromBlack(Action onComplete = null)
    {
        Play(0f, onComplete);
    }

    public void SetAlpha(float alpha)
    {
        if (image == null)
            return;

        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    private void Play(float target, Action onComplete)
    {
        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(Fade(target, onComplete));
    }

    private IEnumerator Fade(float target, Action onComplete)
    {
        if (image == null)
            yield break;

        float start = image.color.a;
        float time = 0f;
        float eachTick = (target - start) / fadeDuration * Time.deltaTime;

        float startVolume = AudioListener.volume;
        float targetVolume = Mathf.Lerp(0f, volumeScale, 1f - target);

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float k = time / fadeDuration;
            SetAlpha(image.color.a + eachTick);
            AudioListener.volume = Mathf.Lerp(startVolume, targetVolume, k);
            yield return null;
        }

        SetAlpha(target);
        AudioListener.volume = targetVolume;
        routine = null;
        onComplete?.Invoke();
    }
}
