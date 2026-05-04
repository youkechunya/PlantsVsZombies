using UnityEngine;

/// <summary>
/// 有些物体只能靠动画返回对象池
/// </summary>
public class ReturnToPoolByAnimator : MonoBehaviour
{
    [SerializeField] private bool needReturn;
    [SerializeField] private float returnDuration;
    [SerializeField] private float currentTime;

    private void OnEnable()
    {
        currentTime = 0;
    }

    private void Update()
    {
        if (!needReturn)
            return;

        currentTime += Time.deltaTime;

        if (currentTime > returnDuration)
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public void Return()
    {
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void OnDisable()
    {
        Return();
    }
}
