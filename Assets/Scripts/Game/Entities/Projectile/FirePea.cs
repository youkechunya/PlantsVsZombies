using System.Collections.Generic;
using UnityEngine;

public class FirePea : BaseProjectile
{
    float rotation = 0;
    [SerializeField] protected GameObject explosionTrigger;
    [SerializeField] protected float explosionRange;

    protected override void OnEnable()
    {
        base.OnEnable();
        hitParticleScale = 0.3f;
        rotation = 0;
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }

    protected override void Update()
    {
        base.Update();
        rotation += Time.deltaTime * 200;
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }

    protected override void HitEvent(BaseCharacter beHitObject)
    {
        BeforeHitEffect(beHitObject);
        base.HitEvent(beHitObject);
        AfterHitEffect(beHitObject);
    }

    protected virtual void BeforeHitEffect(BaseCharacter beHitObject)
    {
        if (explosionTrigger == null)
            return;

        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        Vector3 boomPosition = transform.position + new Vector3(0.1f, 0f);
        boom.transform.position = boomPosition;
        Boom boomConfig = boom.GetComponent<Boom>();
        int damage;
        Collider2D[] colls = Physics2D.OverlapCircleAll(boomPosition, explosionRange, enemyLayer);
        int afterAttenuateDamage = 40 / (colls.Length > 0 ? colls.Length : 1);
        afterAttenuateDamage = Mathf.Clamp(afterAttenuateDamage, 1, 13);
        damage = afterAttenuateDamage;
        boomConfig.InitializedBoom(explosionRange, shooter, enemyLayer, new HashSet<int> { row, row + 1, row - 1 }, damage: damage, damageType: DamageType.Physics, attackAllCase: false);
    }

    protected virtual void AfterHitEffect(BaseCharacter beHitObject)
    {
        beHitObject.CancelFrozen();
    }
}
