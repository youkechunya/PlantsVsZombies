using UnityEngine;

public class TallNut : WallNut
{
    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
    {
        base.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
        if (Elite)
        {
            if (attacker == null)
                return;
            if (attacker.TryGetComponent(out BaseCharacter character))
                character.TakeDamage(gameObject, damage / 4, transform.position);
        }
    }
}
