using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BootLoader : MonoBehaviour
{
    [SerializeField] private AudioLoader audioLoader;

    [SerializeField] private RectTransform logo;
    [SerializeField] private Slider loadingSlider;
    [SerializeField] private GameObject text;

    private bool loadingCompleted = false;
    private Coroutine loadingCoroutine;

    private void OnEnable()
    {
        if (loadingCoroutine != null)
            StopCoroutine(loadingCoroutine);
        loadingCoroutine = StartCoroutine(Loading());
    }

    IEnumerator Loading()
    {
        logo.anchoredPosition = new Vector2(0, 800f);
        logo.DOLocalMoveY(200, 2f);
        RectTransform sliderTransform = loadingSlider.GetComponent<RectTransform>();
        sliderTransform.anchoredPosition = new Vector2(0, -700);
        sliderTransform.DOLocalMoveY(-400, 2f);
        text.SetActive(false);

        if (loadingSlider != null)
        {
            loadingSlider.minValue = 0f;
            loadingSlider.maxValue = 1f;
            loadingSlider.value = 0f;
        }

        Coroutine loadRoutine = StartCoroutine(audioLoader.LoadAllAudio());

        // 加载期间每帧刷新 Slider
        while (!audioLoader.IsDone)
        {
            if (loadingSlider != null)
                loadingSlider.value = audioLoader.Progress;
            yield return null;
        }

        if (loadingSlider != null)
            loadingSlider.value = 1f;

        yield return loadRoutine;

        loadingCompleted = true;
        text.SetActive(true);
    }

    private void Update()
    {
        if (!loadingCompleted)
            return;

        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
            SceneManager.LoadScene(LoadingManager.START_MENU);
    }
}
