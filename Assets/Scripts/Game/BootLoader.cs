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

        loadingSlider.minValue = 0f;
        loadingSlider.maxValue = 1f;
        loadingSlider.value = 0f;

        yield return audioLoader.LoadAllAudio();

        AudioManager.Instance.bgmPlayer.PlayMusic(BGMType.Title);
        loadingSlider.value = 1f;
        text.SetActive(true);

        yield return LoadSceneAsync(LoadingManager.START_MENU);
    }

    IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;      // 先不让它激活，慢慢加载

        // 前 90% 是加载场景，最后 10% 留给激活
        while (op.progress < 0.9f)
        {
            loadingSlider.value = Mathf.Clamp01(op.progress / 0.9f);
            yield return null;
        }

        loadingSlider.value = 1f;

        // 让进度条至少完整显示一小会儿，别一闪就切
        yield return new WaitForSecondsRealtime(0.5f);

        // 真正切换（这一帧仍然会有开销，但只剩激活那一步）
        op.allowSceneActivation = true;

        while (!op.isDone)
            yield return null;
    }
}
