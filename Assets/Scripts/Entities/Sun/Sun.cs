using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Sun : MonoBehaviour
{
    [SerializeField] private int sunValue;
    public int SunValue
    {
        get { return sunValue; }
        set
        {
            sunValue = value;
            if (sunValue == 15)
                transform.localScale = Vector3.one * 0.4f;
            else 
                transform.localScale = Vector3.one * 0.8f;
            StartCoroutine(AutoCollector());
        }
    }

    private void OnEnable()
    {
        if (SunValue == 0) SunValue = 25;
    }

    IEnumerator AutoCollector()
    {
        yield return new WaitForSeconds(0.1f);
        Collect();
    }

    private void Collect()
    {
        AudioManager.Instance.sfxPool.PlaySFX("points");
        transform.DOMove(SunManager.Instance.BankCollectorPos, 1f).OnComplete(() =>
        {
            SunManager.Instance.Sun += sunValue;
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        });
        transform.DOScale(new Vector3(0, 0, 0), 1f);
    }

    /// <summary>
    /// 开始产出动画 - 从植物位置抛物线飞出
    /// </summary>
    public void StartSpawn(Vector3 plantPosition, Vector3 targetPosition)
    {
        transform.position = plantPosition;

        // 计算抛物线中点（上方偏移）
        Vector3 midPoint = (plantPosition + targetPosition) / 2;
        float yOffset = Random.Range(0.2f, 0.5f);
        midPoint.y += yOffset;

        // 创建曲线路径
        Vector3[] path = new Vector3[] { plantPosition, midPoint, targetPosition };

        // 抛物线飞出
        transform.DOPath(path, 0.75f, PathType.CatmullRom)
            .SetEase(Ease.OutQuad);
    }
}
