using UnityEngine;

public class Laser : MonoBehaviour
{
    protected GameObject shooter;

    [SerializeField] protected GameObject startVFX;
    [SerializeField] protected GameObject endVFX;

    [SerializeField] protected LineRenderer line;

    protected bool init;
    protected float a;

    protected float spreadRange = 1f;

    protected BaseZombie target;

    public void Initialized(Vector2 startPosition, float detectedRange, LayerMask enemyLayer,
        int row, bool antiAir, Vector2 dir, GameObject shooter, bool elite, int damage, DamageableObject excludeTarget = null)
    {
        this.shooter = shooter;
        transform.position = Vector2.zero;
        startVFX.transform.position = startPosition;
        Vector2 endPosition = Detected(startPosition, detectedRange, enemyLayer, row, antiAir, dir, damage, excludeTarget);
        endVFX.transform.position = endPosition;
        line.SetPosition(0, startPosition);
        line.SetPosition(1, endPosition);

        if (elite)
        {
            if (damage / 2 > 0)
            {
                Collider2D coll = Physics2D.OverlapCircle(endPosition, spreadRange, enemyLayer);
                if (coll != null)
                {
                    DamageableObject damageableObject = coll.GetComponent<DamageableObject>();
                    if (damageableObject is BaseZombie zombie && zombie != target)
                    {
                        GameObject spreadLaser = ObjectPool.Instance.GetFromPool(name);
                        Vector2 direction = (coll.transform.position - (Vector3)endPosition).normalized;
                        spreadLaser.GetComponent<Laser>().Initialized(
                            endPosition, detectedRange, enemyLayer, zombie.Row, antiAir, direction,
                            shooter, elite, damage / 2,
                            excludeTarget: target);
                    }
                }
            }
        }

        int sortingOrder = shooter.GetComponent<DamageableObject>().sortingGroup.sortingOrder + Util.eachRowSortingOrder;
        line.sortingOrder = sortingOrder;
        startVFX.GetComponent<ParticleSystemRenderer>().sortingOrder = sortingOrder;
        endVFX.GetComponent<ParticleSystemRenderer>().sortingOrder = sortingOrder;
        a = 1f;
        init = true;
    }

    private void Update()
    {
        if (!init)
            return;

        Color color = new(1, 1, 1, a);
        line.startColor = color;
        line.endColor = color;
        a -= Time.deltaTime;

        if (a <= 0f)
        {
            line.startColor = new Color(1, 1, 1, 0);
            line.endColor = new Color(1, 1, 1, 0);
            init = false;
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
    }

    protected virtual Vector2 Detected(Vector2 detectedPoint, float detectedRange, LayerMask enemyLayer, int row,
        bool antiAir, Vector2 dir, int damage, bool globalFind = false, int detectedRow = -1, DamageableObject excludeTarget = null)
    {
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
                    if (zombie == excludeTarget)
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
            target.TakeDamage(shooter, damage, transform.position, DamageType.Physics);
            return target.mainPoint.transform.position;
        }
        return detectedPoint;
    }
}
