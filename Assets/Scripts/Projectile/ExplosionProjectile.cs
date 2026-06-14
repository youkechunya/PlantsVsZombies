using System.Collections.Generic;
using UnityEngine;

public class ExplosionProjectile : Cabbage
{
    [SerializeField] protected GameObject explosionTrigger;
    [SerializeField] protected AudioClip explosionSound;
    [SerializeField] protected float explosionRange;
    [SerializeField] protected int explosionDamage;
    /// <summary>
    /// …À∫¶À•ºı
    /// </summary>
    [SerializeField] protected bool attenuation;

    protected override void HitSpecialEffect()
    {
        base.HitSpecialEffect();
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.radiance = radiance;
        boomConfig.enemyLayer = enemyLayer;
        boomConfig.isCharred = false;
        boomConfig.isJalapeno = false;
        if (attenuation)
        {
            Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position + new Vector3(0.1f, -0.8f), explosionRange);
            int afterAttenuateDamage = 574 / (colls.Length > 0 ? colls.Length : 1);
            afterAttenuateDamage = Mathf.Clamp(afterAttenuateDamage, 1, 26);
            boomConfig.damage = afterAttenuateDamage;
        }
        else
            boomConfig.damage = explosionDamage;
        boomConfig.effectRows = new HashSet<int> { 0, 1, 2, 3, 4, 5 };
        boomConfig.BoomRadius = explosionRange;
        if (explosionSound != null)
            AudioManager.Instance.sfxPool.PlaySFX(explosionSound.name);
    }
}
