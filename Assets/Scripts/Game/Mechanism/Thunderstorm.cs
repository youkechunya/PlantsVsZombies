using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Thunderstorm : LevelMechanism
{
    protected Coroutine coroutine;

    protected float minLightingDuration = 7f;
    protected float maxLightingDuration = 12f;

    [SerializeField] protected Canvas canvas;
    [SerializeField] protected Image dark;

    [Header("闪光")]
    private Color flashColor = new(1f, 1f, 1f, 0.1f);
    private readonly float flashDuration = 2f;
    private readonly float doubleFlashDelay = 0.25f;

    private Color darkColor;
    private bool hasDarkColor;

    protected override void MechanismEvent()
    {
        canvas.worldCamera = Camera.main;
        canvas.sortingLayerName = "UI";
        canvas.planeDistance = 10;
        if (coroutine != null)
            StopCoroutine(coroutine);
        coroutine = StartCoroutine(ThunderstormCoroutine());
    }

    private void OnDisable()
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
            coroutine = null;
        }

        if (dark != null && hasDarkColor)
            dark.color = darkColor;
    }

    protected IEnumerator ThunderstormCoroutine()
    {
        if (dark != null)
        {
            darkColor = dark.color;
            hasDarkColor = true;
        }

        while (true)
        {
            yield return Flash();
            yield return new WaitForSeconds(doubleFlashDelay);
            yield return Flash();
            float randomDuration = Random.Range(minLightingDuration, maxLightingDuration);
            yield return new WaitForSeconds(randomDuration);
        }
    }

    private IEnumerator Flash()
    {
        float time = 0f;

        AudioManager.Instance.sfxPool.PlaySFX("thunder");

        while (time < flashDuration)
        {
            time += Time.deltaTime;
            float k = 1f - Mathf.Clamp01(time / flashDuration);

            if (dark != null)
                dark.color = Color.Lerp(darkColor, flashColor, k);

            yield return null;
        }

        if (dark != null)
            dark.color = darkColor;
    }
}
