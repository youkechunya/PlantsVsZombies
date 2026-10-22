using UnityEngine;

public class BlackFootballZombie : FootballZombie
{
    protected override void TakeDamageEvent(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        base.TakeDamageEvent(attacker, damage, hitPoint, damageType);
    }

    protected override void DeadEvent()
    {
        base.DeadEvent();
        LevelManager.Instance.RemoveOnlyOneUnit(GetType());
    }

    protected override int DamageCalculate(int damage)
    {
        int calculateDamage = base.DamageCalculate(damage);
        int limitDamage = Mathf.Clamp(calculateDamage, 1, 250);
        return limitDamage;
    }
}
