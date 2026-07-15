using UnityEngine;

public class Chomper : BasePlant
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
    [SerializeField] private GameObject target;
    /// <summary>
    /// 射线检测
    /// </summary>
    private RaycastHit2D hit;

    private bool chomping;

    protected override void OnEnable()
    {
        base.OnEnable();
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
        hit = Physics2D.Raycast(transform.position, transform.right, detectedRange, enemyLayer);
        if (hit.collider != null)
        {
            if (hit.collider.TryGetComponent(out BaseZombie zombie))
            {
                if (zombie.Health <= zombie.deadHP)
                    return;

                if (zombie.flyable)
                    return;

                target = hit.collider.gameObject;
                animator.SetBool("Swallow", false);
                ChangeState(PlantState.Action);
            }
        }
    }

    protected override void UpdateAction()
    {
        // 持续检测前方是否有僵尸
        hit = Physics2D.Raycast(transform.position, transform.right, detectedRange, enemyLayer);
        // 检查目标是否有效
        if (hit.collider == null && !chomping && hit.collider == target)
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

    /// <summary>
    /// 动画机上触发
    /// </summary>
    public void Attack()
    {
        if (target == null || (target.TryGetComponent(out BaseCharacter character) && character.IsDead) )
        {
            ChangeState(PlantState.Idle);
            return;
        }

        AudioManager.Instance.sfxPool.PlaySFX("bigchomp");
        if (character.giant)
        {
            character.TakeDamage(gameObject, 20, transform.position, false, false);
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
            target.GetComponent<BaseZombie>().InstantDead();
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
        veterancySystem.Experiment += target.GetComponent<BaseCharacter>().unitValue * target.GetComponent<VeterancySystem>().Rank;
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
        // 设置 Gizmos 颜色
        Gizmos.color = (hit.collider != null) ? Color.red : Color.green;

        // 计算射线终点
        Vector2 origin = transform.position;
        Vector2 direction = transform.right;
        Vector2 endPoint;

        // 如果击中物体，画到击中点；否则画到最大距离
        if (hit.collider != null)
        {
            endPoint = hit.point;

            // 在击中点画一个小球
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(hit.point, 0.2f);
            Gizmos.color = Color.red; // 恢复颜色画线
        }
        else
        {
            endPoint = origin + direction * detectedRange;
        }

        // 绘制射线
        Gizmos.DrawLine(origin, endPoint);
    }
}
