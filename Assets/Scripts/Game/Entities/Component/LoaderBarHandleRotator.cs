using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class LoaderBarHandleRotator : MonoBehaviour
{
    [SerializeField] private RectTransform handle;
    [SerializeField] private float minAngle = 0f;
    [SerializeField] private float maxAngle = 360f;

    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
        if (handle == null && slider.handleRect != null)
            handle = slider.handleRect;

        slider.onValueChanged.AddListener(OnValueChanged);
        OnValueChanged(slider.value);
    }

    void OnValueChanged(float value)
    {
        if (handle == null) return;

        float t = Mathf.InverseLerp(slider.minValue, slider.maxValue, value);
        float angle = Mathf.Lerp(minAngle, maxAngle, t);
        handle.localRotation = Quaternion.Euler(0f, 0f, -angle * 2);
        handle.localScale = (1 - value) * 1.5f * Vector3.one;
    }
}
