using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialSun : MonoBehaviour
{
    protected HashSet<BaseZombie> affectedZombies = new();
    private GameObject spawner;
    public GameObject Spawner
    {
        get { return spawner; }
        set
        {
            spawner = value;
            if (effectTime != 0)
                StartCoroutine(Effect());
        }
    }

    protected float effectTime;
    public float EffectTime
    {
        get => effectTime;
        set
        {
            effectTime = value;
            if (spawner != null)
                StartCoroutine(Effect());
        }
    }

    float rotation = 0;
    [SerializeField] private LayerMask zombieLayer;

    protected virtual void OnEnable()
    {
        rotation = 0;
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }

    protected virtual void Update()
    {
        rotation += Time.deltaTime * 200;
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }

    protected virtual IEnumerator Effect()
    {
        yield return null;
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
