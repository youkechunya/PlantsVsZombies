using UnityEngine;

public class TallNut : WallNut
{
    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        base.TakeDamage(attacker, damage, hitPoint, damageType);
    }
}
