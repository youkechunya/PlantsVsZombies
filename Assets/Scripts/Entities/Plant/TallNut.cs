using UnityEngine;

public class TallNut : WallNut
{
    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
    {
        base.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
        if (Elite)
            attacker.GetComponent<BaseCharacter>().TakeDamage(gameObject, damage / 4, transform.position);
    }
}
