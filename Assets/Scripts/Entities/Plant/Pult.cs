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

    protected GameObject targetObj;

    protected override void Initialized()
    {
        Initial();
        OnFearEvent += OnFear;
        OnFearReliefEvent += OnFearRelief;
        base.Initialized();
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
            Vector3 throwPosition;
            if (targetObj != null)
            {
                Transform mainPoint = targetObj.GetComponent<BaseCharacter>().mainPoint;
                if (mainPoint != null)
                    throwPosition = mainPoint.position;
                else
                    throwPosition = targetObj.transform.position;
            }
            else
                throwPosition = shootPoint.position;
            projectile.InitializedProjectile(row, gameObject, throwable: true, radiance: Radiance, penetrate: true, startPosition: shootPoint.position, targetPosition: throwPosition);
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
                    if (zombie.row == -1)
                    {
                        list.Add(zombie.gameObject);
                        continue;
                    }

                    if (zombie.flyable)
                        continue;

                    // 如果不需要全局查找则如果僵尸不在当前行就跳过
                    if (!globalFind && row != zombie.row)
                        continue;

                    list.Add(zombie.gameObject);
                }
            }
        }
        return GetClosestEnemy(list);
    }

    protected GameObject GetClosestEnemy(List<GameObject> objs)
    {
        if (objs == null || objs.Count == 0) return null;

        GameObject result = null;
        float minDistance = Mathf.Infinity;
        Vector2 myPos = transform.position;

        for (int i = 0; i < objs.Count; i++)
        {
            if (objs[i] == null) continue;

            Vector2 enemyPos = objs[i].transform.position;
            float distance = Vector2.Distance(enemyPos, myPos);

            if (enemyPos.x > myPos.x && distance < minDistance)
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

    protected AttributeModifier fearModifier = new(-0.25f, ModifierType.Percent, null);
    protected AttributeModifier fearDamageModifier = new(-0.25f, ModifierType.Add, null);

    protected virtual void OnFear()
    {
        damage.AddModifier(fearModifier);
        damageMultiplier -= 0.25f;
    }

    protected virtual void OnFearRelief()
    {
        damage.RemoveModifier(fearModifier);
        damageMultiplier += 0.25f;
    }

}
