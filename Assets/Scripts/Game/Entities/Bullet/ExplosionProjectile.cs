using System.Collections.Generic;
using UnityEngine;

public class ExplosionProjectile : Cabbage
{
    [SerializeField] protected GameObject explosionTrigger;
    [SerializeField] protected AudioClip explosionSound;
    [SerializeField] protected float explosionRange;
    [SerializeField] protected int explosionDamage;
    /// <summary>
    /// 伤害衰减
    /// </summary>
    [SerializeField] protected bool attenuation;

    protected override void HitSpecialEffect(BaseCharacter beHitObject)
    {
        base.HitSpecialEffect(beHitObject);
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position + new Vector3(0.1f, -0.8f);
        Boom boomConfig = boom.GetComponent<Boom>();
        int damage;
        if (attenuation)
        {
            Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position + new Vector3(0.1f, -0.8f), explosionRange, enemyLayer);
            int afterAttenuateDamage = 574 / (colls.Length > 0 ? colls.Length : 1);
            afterAttenuateDamage = Mathf.Clamp(afterAttenuateDamage, 1, 26);
            damage = afterAttenuateDamage;
        }
        else
            damage = explosionDamage;
        boomConfig.InitializedBoom(explosionRange, shooter, enemyLayer, new HashSet<int> { -1 }, damage: damage, damageType: DamageType.Physics, radiance: radiance, attackAllCase: false);
        if (explosionSound != null)
            AudioManager.Instance.sfxPool.PlaySFX(explosionSound.name);
    }
}
