public class FootballZombie : BaseZombie
{
    private int firstAttack = 0;

    protected override void Initialized()
    {
        base.Initialized();
        firstAttack = 0;
        animator.SetBool("Moving", true);
    }

    // 在动画器上调用
    public override void Attack()
    {
        AudioManager.Instance.sfxPool.PlaySFX("chomp" + randomEatingSound);

        if (targetEnemy == null)
            return;

        // 造成伤害
        if (Elite && firstAttack == 0)
        {
            firstAttack++;
            targetEnemy.GetComponent<BaseCharacter>().TakeDamage(gameObject, 999999999, transform.position);
        }
        else
            targetEnemy.GetComponent<BaseCharacter>().TakeDamage(gameObject, damage, transform.position);

        // 攻击后立即检查植物是否被摧毁
        if (!targetEnemy.activeInHierarchy)
        {
            targetEnemy = null;
            ChangeState(ZombieState.Walking);
        }
    }

    protected override void WaitingEvent() => animator.SetBool("Moving", false);
}
