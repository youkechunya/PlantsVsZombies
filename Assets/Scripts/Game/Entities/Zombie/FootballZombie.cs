using UnityEngine;

public class FootballZombie : BaseZombie
{
    private int firstAttack = 0;

    [SerializeField] private ZombieData blackFootball;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        firstAttack = 0;
        animator.SetBool("Moving", true);
    }

    // 在动画器上调用
    public override void Attack()
    {
        AudioManager.Instance.sfxPool.PlaySFX("chomp" + randomEatingSound);

        if (targetEnemy == null)
            return;

        if (!targetEnemy.TryGetComponent(out DamageableObject damageableObject))
            return;

        // 造成伤害
        if (Elite && firstAttack == 0)
        {
            firstAttack++;
            damageableObject.TakeDamage(gameObject, damageableObject.Health, transform.position, DamageType.Physics);
        }
        else
        {
            int actualDamage = (int)attack.GetValue();
            if (GameState.CountLimitExistZombie(ZombieType.BlackFootballZombie) > 0)
                actualDamage = (int)attack.GetValue() * 2;
            actualDamage = (int)(actualDamage * DamageModifier.GetModifier(damageableObject.armorType));
            damageableObject.TakeDamage(gameObject, actualDamage, transform.position, DamageType.Physics);
        }

        // 攻击后立即检查植物是否被摧毁
        if (!targetEnemy.activeInHierarchy)
        {
            targetEnemy = null;
            ChangeState(ZombieState.Walking);
        }
    }

    protected override void WaitingEvent() => animator.SetBool("Moving", false);
}
