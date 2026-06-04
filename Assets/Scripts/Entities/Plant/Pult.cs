using System.Collections.Generic;
using UnityEngine;

public class Pult : BasePlant
{
    /// <summary>
    /// 可发射子弹
    /// </summary>
    [SerializeField] protected GameObject[] projectile;
    /// <summary>
    /// 子弹
    /// </summary>
    [SerializeField] protected GameObject currentProjectile;
    /// <summary>
    /// 发射点
    /// </summary>
    [SerializeField] protected Transform shootPoint;
    /// <summary>
    /// 下次射击间隔
    /// </summary>
    [SerializeField] protected float shootDuration = 2.8f;
    protected readonly float shootDurationMin = 2.86f;
    protected readonly float shootDurationMax = 3f;
    protected bool shootCompleted = true;
    protected float shootSpeed = 1.0f;

    [SerializeField] protected AudioClip[] shootSound;

    private GameObject targetObj;

    protected override void OnEnable()
    {
        base.OnEnable();
        Initial();
        OnFearEvent += OnFear;
        OnFearReliefEvent += OnFearRelief;
    }

    protected override void Update()
    {
        base.Update();
        if (shootCompleted)
            shootDuration -= Time.deltaTime;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        OnFearEvent -= OnFear;
        OnFearReliefEvent -= OnFearRelief;
    }

    protected virtual void Initial()
    {
        shootSpeed = 1.0f;
        currentProjectile = projectile[0];
    }

    public virtual void Attack()
    {
        GameObject bullet = ObjectPool.Instance.GetFromPool(currentProjectile.name);
        BaseProjectile projectile = bullet.GetComponentInChildren<BaseProjectile>(true);
        if (projectile != null)
        {
            projectile.penetrate = true;
            projectile.throwable = true;
            projectile.startPosition = shootPoint.position;
            if (targetObj != null)
                projectile.targetPosition = targetObj.transform.position;
            else
                projectile.targetPosition = shootPoint.position;
            projectile.radiance = Radiance;
            projectile.antiAir = false;
            projectile.Row = row;
            projectile.needChangeRow = false;
            projectile.enemyLayer = enemyLayer;
            projectile.Shooter = gameObject;
        }
        // 播放声音
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
        // 刷新冷却时间
        shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
        shootCompleted = true;
        ChangeState(PlantState.Idle);
    }

    protected override void UpdateAction()
    {
        targetObj = Detected(transform.position, false);
        if (targetObj != null)
            return;

        shootCompleted = true;
        ChangeState(PlantState.Idle);
    }

    protected override void UpdateIdle()
    {
        targetObj = Detected(transform.position, false);
        if (targetObj == null)
            return;

        shootCompleted = false;
        ChangeState(PlantState.Action);
    }

    protected virtual GameObject Detected(Vector2 detectedPoint, bool antiAir, bool globalFind = false)
    {
        if (shootDuration > 0)
            return null;

        // 检测前方是否有僵尸
        Collider2D[] colls = Physics2D.OverlapBoxAll(detectedPoint, new Vector2(32f, 4f), 0f, enemyLayer);
        List<GameObject> list = new();
        if (colls.Length == 0)
            return null;

        foreach (var coll in colls)
        {
            if (coll == null) continue;
            if (coll.TryGetComponent<BaseCharacter>(out var character))
            {
                var zombie = character as BaseZombie;
                if (zombie != null)
                {
                    if (zombie.flyable)
                        continue;

                    // 如果不需要全局查找则如果僵尸不在当前行就跳过
                    if (!globalFind && row != zombie.row)
                        continue;

                    list.Add(zombie.gameObject);
                }
            }
        }
        return GetClostestEnemy(list);
    }

    protected GameObject GetClostestEnemy(List<GameObject> objs)
    {
        GameObject result = null;
        float minDistance = Mathf.Infinity;
        for (int i = 0; i < objs.Count; i++)
        {
            float distance = objs[i].transform.position.x - transform.position.x;
            if (distance < minDistance)
            {
                minDistance = distance;
                result = objs[i];
            }
        }
        return result;
    }

    protected override void ProperityUpgrade()
    {
        shootSpeed *= 1.4f;
    }

    protected override void UnitSpeedUpgrade()
    {
        shootSpeed *= 1.2f;
    }

    protected virtual void OnFear()
    {
        damageMagnification = 0.75f;
    }

    protected virtual void OnFearRelief()
    {
        damageMagnification = 1f;
    }
}
