using UnityEngine;

public class FootballZombie : BaseZombie
{
    private int firstAttack = 0;
    [SerializeField] protected Sprite innerEatingHandSprite;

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

        if (target == null)
            return;

        // 造成伤害
        if (Elite && firstAttack == 0)
        {
            firstAttack++;
            target.GetComponent<BaseCharacter>().TakeDamage(gameObject, 99999, transform.position);
        }
        else
            target.GetComponent<BaseCharacter>().TakeDamage(gameObject, damage, transform.position);

        // 攻击后立即检查植物是否被摧毁
        if (!target.activeInHierarchy)
        {
            target = null;
            ChangeState(ZombieState.Walking);
        }
    }

    protected override void AttackingAnimation() => UpdateArmSprite(outerUpperArmSprite, outerLowerArmSprite, outerEatingHandSprite, innerUpperArmSprite, innerLowerArmSprite, innerEatingHandSprite);

    protected override void MovingLostArmAnimation() => UpdateArmSprite(outerUpperArmSprite, outerLowerArmSprite, outerHandSprite, lossArmSprite, null, null);

    protected override void WaitingEvent() => animator.SetBool("Moving", false);
}
