using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CameraEvents : MonoBehaviour
{
    public static CameraEvents Instance { get; private set; }

    public static Action OnSelectSeed;

    public static Action OnReturnToOriginPosition;

    public static Action OnResetCameraPosition;

    [SerializeField] private Image colorImage;
    private Color currentColor;

    private Coroutine colorCoroutine;
    private Tween currentMoveTween;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        OnSelectSeed += SelectedSeedMoving;
        OnReturnToOriginPosition += ReturnToOriginPosition;
        OnResetCameraPosition += ResetCameraPosition;
    }

    private void OnDisable()
    {
        OnSelectSeed -= SelectedSeedMoving;
        OnReturnToOriginPosition -= ReturnToOriginPosition;
        OnResetCameraPosition -= ResetCameraPosition;
    }

    private void SelectedSeedMoving()
    {
        currentMoveTween.Kill();
        currentMoveTween = transform.DOMoveX(4, 1.5f).SetEase(Ease.InQuad);
    }

    private void ReturnToOriginPosition()
    {
        currentMoveTween.Kill();
        currentMoveTween = transform.DOMoveX(0, 1f).SetEase(Ease.InQuad);
    }

    private void ResetCameraPosition()
    {
        StopAllCoroutines();
        currentMoveTween.Kill();
        currentMoveTween = null;
        transform.position = new Vector3(0, 0, -10);
    }

    public void ColorScreen(Color color)
    {
        if (colorCoroutine != null)
            StopCoroutine(colorCoroutine);
        colorCoroutine = StartCoroutine(ColorRelease(color));
    }

    private IEnumerator ColorRelease(Color color)
    {
        float intensity = 0.6f;

        while (intensity > 0)
        {
            intensity -= Time.deltaTime;
            currentColor = color;
            currentColor.a = intensity;
            colorImage.color = currentColor;
            yield return null;
        }
        currentColor.a = 0;
        colorImage.color = currentColor;
    }
}
