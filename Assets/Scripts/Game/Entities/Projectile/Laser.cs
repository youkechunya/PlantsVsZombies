using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    protected GameObject shooter;

    [SerializeField] protected ParticleSystem startVFX;
    [SerializeField] protected ParticleSystem endVFX;

    [SerializeField] protected LineRenderer line;

    protected bool init;
    protected float a;

    protected float spreadRange = 1f;

    protected DamageableObject target;

    protected int damage;
    protected LayerMask enemyLayer;

    [SerializeField] protected Color originColor;
    [SerializeField] protected float transparentSpeed = 1;

    /// <summary>
    /// 可折射自动寻敌版
    /// </summary>
    /// <param name="startPosition"></param>
    /// <param name="detectedRange"></param>
    /// <param name="enemyLayer"></param>
    /// <param name="row"></param>
    /// <param name="antiAir"></param>
    /// <param name="dir"></param>
    /// <param name="shooter"></param>
    /// <param name="damage"></param>
    /// <param name="beAttackObjects"></param>
    /// <param name="scatteringTimes"></param>
    public virtual void Initialized(Vector2 startPosition, float detectedRange, LayerMask enemyLayer,
        int row, bool antiAir, Vector2 dir, GameObject shooter, int damage, List<GameObject> beAttackObjects, int scatteringTimes)
    {
        this.shooter = shooter;
        this.damage = damage;
        this.enemyLayer = enemyLayer;
        transform.position = Vector2.zero;
        Vector2 endPosition = Detected(startPosition, detectedRange, row, antiAir, dir, beAttackObjects: beAttackObjects);
        line.SetPosition(0, startPosition);
        line.SetPosition(1, endPosition);

        beAttackObjects ??= new List<GameObject>();
        if (beAttackObjects.Count < scatteringTimes)
        {
            Collider2D[] colls = Physics2D.OverlapCircleAll(endPosition, spreadRange, enemyLayer);
            if (colls != null)
            {
                foreach (Collider2D coll in colls)
                {
                    if (beAttackObjects.Contains(coll.gameObject))
                        continue;

                    DamageableObject damageableObject = coll.GetComponent<DamageableObject>();
                    if (damageableObject is BaseZombie zombie)
                    {
                        beAttackObjects.Add(coll.gameObject);
                        GameObject spreadLaser = ObjectPool.Instance.GetFromPool(name);
                        Vector2 direction = (coll.transform.position - (Vector3)endPosition).normalized;
                        spreadLaser.GetComponent<Laser>().Initialized(
                            endPosition, detectedRange, enemyLayer, zombie.Row, antiAir, direction,
                            shooter, damage / 2,
                            beAttackObjects: beAttackObjects, --scatteringTimes);
                    }
                }
            }
        }

        int sortingOrder = shooter.GetComponent<DamageableObject>().sortingGroup.sortingOrder + Util.eachRowSortingOrder;
        line.sortingOrder = sortingOrder;
        if (startVFX != null)
        {
            startVFX.transform.position = startPosition;
            startVFX.GetComponent<ParticleSystemRenderer>().sortingOrder = sortingOrder;
            startVFX.Play();
        }
        if (endVFX != null)
        {
            endVFX.transform.position = endPosition;
            endVFX.GetComponent<ParticleSystemRenderer>().sortingOrder = sortingOrder;
            endVFX.Play();
        }
        a = 1f;
        init = true;
    }

    /// <summary>
    /// 无折射需指配目标版
    /// </summary>
    /// <param name="startPosition"></param>
    /// <param name="row"></param>
    /// <param name="shooter"></param>
    /// <param name="damage"></param>
    /// <param name="target"></param>
    public virtual void Initialized(Vector2 startPosition, int row, GameObject shooter, int damage, GameObject target)
    {
        this.shooter = shooter;
        this.damage = damage;
        this.target = target.GetComponent<DamageableObject>();
        transform.position = Vector2.zero;
        Vector2 endPosition;
        if (this.target is BaseZombie zombie)
        {
            if (zombie.centerPoint != null)
                endPosition = zombie.centerPoint.position;
            else
                endPosition = zombie.transform.position;
        }
        else
        {
            endPosition = target.transform.position;
        }
        line.SetPosition(0, startPosition);
        line.SetPosition(1, endPosition);

        int sortingOrder = shooter.GetComponent<DamageableObject>().sortingGroup.sortingOrder + Util.eachRowSortingOrder;
        line.sortingOrder = sortingOrder;
        if (startVFX != null)
        {
            startVFX.transform.position = startPosition;
            startVFX.GetComponent<ParticleSystemRenderer>().sortingOrder = sortingOrder;
            startVFX.Play();
        }
        if (endVFX != null)
        {
            endVFX.transform.position = endPosition;
            endVFX.GetComponent<ParticleSystemRenderer>().sortingOrder = sortingOrder;
            endVFX.Play();
        }
        DetectedEvent();
        a = 1f;
        init = true;
    }

    private void Update()
    {
        if (!init)
            return;

        Color color = originColor;
        color.a = a;
        line.startColor = color;
        line.endColor = color;
        a -= Time.deltaTime * transparentSpeed;

        if (a <= 0f)
        {
            color.a = 0;
            line.startColor = color;
            line.endColor = color;
            init = false;
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
    }

    protected Vector2 Detected(Vector2 detectedPoint, float detectedRange, int row,
        bool antiAir, Vector2 dir, bool globalFind = false, int detectedRow = -1, List<GameObject> beAttackObjects = null)
    {
        beAttackObjects ??= new List<GameObject>();
        target = null;
        // 检测前方是否有僵尸
        Vector2 boxCenter = detectedPoint + dir * (detectedRange / 2f);
        Vector2 boxSize = new(detectedRange, 2f);
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, angle, enemyLayer);
        float minX = Mathf.Infinity;
        if (hits.Length == 0)
            return detectedPoint;

        foreach (var hit in hits)
        {
            if (hit == null) continue;
            if (hit.TryGetComponent<BaseCharacter>(out var character))
            {
                var zombie = character as BaseZombie;
                if (zombie != null)
                {
                    // 排除刚刚打中的敌人
                    if (beAttackObjects.Contains(zombie.gameObject))
                        continue;
                    if (zombie.IsDead)
                        continue;
                    // 如果不需要全局查找则如果僵尸不在当前行就跳过
                    if (!globalFind && row != zombie.Row)
                        continue;
                    if (zombie.diving)
                        continue;

                    if (zombie is DiggerZombie digger && digger.digging)
                        continue;

                    if (globalFind && detectedRow != -1)
                        if (detectedRow != zombie.Row)
                            continue;

                    if (antiAir || (!antiAir && !zombie.flying))
                    {
                        if (zombie.transform.position.x < minX)
                        {
                            target = zombie;
                            minX = zombie.transform.position.x;
                        }
                    }
                }
            }
        }
        if (target != null)
        {
            DetectedEvent();
            if (target is BaseZombie zombie)
                return zombie.centerPoint.position;
            else
                return target.transform.position;
        }
        return detectedPoint;
    }

    protected virtual void DetectedEvent()
    {
        target.TakeDamage(shooter, damage, transform.position, DamageType.Physics);
    }
}
