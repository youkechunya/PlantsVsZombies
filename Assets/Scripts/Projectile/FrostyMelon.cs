using UnityEngine;

public class FrostyMelon : ExplosionProjectile
{
    protected override void HitSpecialEffect()
    {
        base.HitSpecialEffect();
        Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position + new Vector3(0.1f, -0.8f), explosionRange, enemyLayer);
        foreach (Collider2D coll in colls)
        {
            if (coll.TryGetComponent<BaseCharacter>(out var character))
            {
                character.OnDebuffGetter += character.TryFrozen;
                character.OnDebuffGetter?.Invoke(true);
            }
        }
    }
}
