using UnityEngine;

public class Chomper : BasePlant, IAttackableCharacter
{
    private readonly float baseEatingDuration = 44.1f;
    /// <summary>
    /// 咀嚼时间
    /// </summary>
    private float eatingDuration = 44.1f;
    /// <summary>
    /// 距离吞咽剩余时间
    /// </summary>
    [SerializeField] private float eatingRemain = 0;
    /// <summary>
    /// 攻击范围
    /// </summary>
    private float detectedRange = 1.2f;
    /// <summary>
    /// 攻击目标
    /// </summary>
    [SerializeField] private BaseCharacter target;
    /// <summary>
    /// 射线检测
    /// </summary>
    private Collider2D[] hit;

    private bool chomping;

    private int swallowGetExp = 0;

    [field: SerializeField]
    public DamageModifier DamageModifier { get; set; }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        hit = default;
        target = null;
        Elite = false;
        eatingDuration = baseEatingDuration;
        detectedRange = 1.2f;
        animator.SetBool("Swallow", false);
        ChangeState(PlantState.Idle);
    }

    protected override void UpdateIdle()
    {
        // 检测前方是否有僵尸
        Vector2 boxCenter = (Vector2)transform.position + Vector2.right * (detectedRange / 2f);
        Vector2 boxSize = new(detectedRange, 2f);
        hit = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0, enemyLayer);
        target = GetClostestEnemy(hit);
        if (target != null)
        {
            if (target is BaseZombie zombie)
            {
                if (zombie.Health <= zombie.deadHP)
                    return;

                if (zombie.flying)
                    return;

                if (zombie.diving)
                    return;

                if (zombie is DiggerZombie digger && digger.digging)
                    return;
            }

            animator.SetBool("Swallow", false);
            ChangeState(PlantState.Action);
        }
    }

    protected override void UpdateAction()
    {
        // 持续检测前方是否有僵尸
        Vector2 boxCenter = (Vector2)transform.position + Vector2.right * (detectedRange / 2f);
        Vector2 boxSize = new(detectedRange, 2f);
        hit = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0, enemyLayer);
        target = GetClostestEnemy(hit);
        // 检查目标是否有效
        if (target == null && !chomping)
        {
            hit = default;
            target = null;
            ChangeState(PlantState.Idle);
            return;
        }
        if (eatingRemain > 0)
        {
            eatingRemain -= Time.deltaTime;
        }
        else
        {
            animator.SetBool("Swallow", true);
        }
    }

    protected BaseCharacter GetClostestEnemy(Collider2D[] hits)
    {
        if (hit == null) return null;
        if (hits.Length == 0) return null;

        BaseCharacter result = null;
        float minDistance = float.MaxValue;
        foreach (var hit in hits)
        {
            if (!hit.TryGetComponent<BaseCharacter>(out var character))
                continue;
            if (Row != -1 && character.Row != Row)
                continue;

            float distance = hit.transform.position.x - transform.position.x;
            if (distance < minDistance)
            {
                minDistance = distance;
                result = character;
            }
        }
        return result;
    }

    /// <summary>
    /// 动画机上触发
    /// </summary>
    public void Attack()
    {
        if (target == null || target.IsDead)
        {
            ChangeState(PlantState.Idle);
            return;
        }

        AudioManager.Instance.sfxPool.PlaySFX("bigchomp");
        if (target.giant || target.cannotBeEat)
        {
            target.TakeDamage(gameObject, 20, transform.position, DamageType.Physics);
            animator.SetBool("Chomping", false);
            ChangeState(PlantState.Idle);
        }
        else
        {
            eatingRemain = eatingDuration;
            if (Elite)
            {
                float random = Random.Range(0.0f, 100.0f);
                if (random <= 20.0f)
                    eatingRemain = 1f;
            }
            chomping = true;
            swallowGetExp = target.cost * target.GetComponent<VeterancySystem>().Rank;
            target.InstantDead(gameObject);
            animator.SetBool("Chomping", true);
            animator.SetBool("Swallow", false);
        }
    }

    /// <summary>
    /// 资历提升的普通变化
    /// </summary>
    protected override void ProperityUpgrade()
    {
        eatingDuration /= 1.4f;
        detectedRange *= 1.2f;
    }

    protected void Swallow()
    {
        veterancySystem.Experiment += swallowGetExp;
        swallowGetExp = 0;
        ChangeState(PlantState.Idle);
        target = null;
        chomping = false;
    }

    protected override void UnitSpeedUpgrade()
    {
        eatingDuration /= 1.2f;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector3 boxCenter = transform.position + transform.right * (detectedRange / 2f);
        Vector3 boxSize = new(detectedRange, 2f, 0);
        Gizmos.DrawWireCube(boxCenter, boxSize);
    }
}
