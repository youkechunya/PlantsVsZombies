using UnityEngine;

public class BlackFootballZombie : FootballZombie
{
    protected override void TakeDamageEvent(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
    {
        base.TakeDamageEvent(attacker, damage, hitPoint,ignoreArmor);
    }

    protected override void DeadEvent()
    {
        base.DeadEvent();
        spawner.RemoveExistEpicZombie(zombieData);
    }

    protected override int DamageCalculate(int damage)
    {
        int calculateDamage = base.DamageCalculate(damage);
        int limitDamage = Mathf.Clamp(calculateDamage, 1, 250);
        return limitDamage;
    }
}
