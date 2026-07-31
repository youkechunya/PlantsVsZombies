using System.Collections.Generic;
using UnityEngine;

public class GloomShroom : FumeShroom
{
    [SerializeField] private GameObject explosionTrigger;
    [SerializeField] private GameObject[] explosion;
    [SerializeField] private AudioClip[] explosionSound;

    protected override bool DetectedCondition()
    {
        if (shootDuration > 0)
            return false;

        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, detectedRange, transform.right, 0, enemyLayer);
        if (hits.Length == 0)
            return false;

        // Ãﬁ≥˝Ãÿ∂®Ω© ¨
        zombies.Clear();
        foreach (var hit in hits)
        {
            if (hit.collider.TryGetComponent<BaseCharacter>(out var character))
            {
                var zombie = character as BaseZombie;
                if (zombie != null)
                {
                    if (zombie.flyable)
                        continue;

                    zombies.Add(zombie);
                }
            }
        }
        if (zombies.Count == 0)
            return false;

        return true;
    }

    public override void Attack()
    {
        ParticleManage(true);

        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, detectedRange, transform.right, 0, enemyLayer);

        foreach (var hit in hits)
        {
            if (!hit.collider.TryGetComponent<BaseZombie>(out var zombie))
                continue;
            if (zombie.flyable)
                continue;

            if (upgradeCount >= 1)
            {
                zombie.OnDebuffGetter += zombie.TrySlowed;

                zombie.OnDebuffGetter?.Invoke(true);
                zombie.OnDebuffGetter = null;
            }
            zombie.TakeDamage(gameObject, (int)damage.GetValue(), transform.position, false, true);
            if (Radiance)
                Util.SpawnSun(ObjectManager.Instance.sun, zombie.transform.position, 5);
        }

        if (Elite)
        {
            if (currentShootCount % 50 == 0 && currentShootCount % 150 != 0)
                GeneratorHitParticle(explosion[0].name, 1.4f, explosionSound[0].name);
            else if (currentShootCount % 150 == 0)
                GeneratorHitParticle(explosion[1].name, 3f, explosionSound[1].name);
            currentShootCount++;
        }
        // ≤•∑≈…˘“Ù
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            detectedRange = 2f;
            ParticleSpeedChanger(detectedRange);
            ParticleColorChanger(snowColor);
            return;
        }
        if (upgradeCount == 0)
        {
            detectedRange = baseDetectedRange;
            ParticleColorChanger(normalColor);
        }
        else if (upgradeCount == 1)
        {
            detectedRange = baseDetectedRange;
            ParticleColorChanger(snowColor);
        }
        ParticleSpeedChanger(detectedRange);
    }

    private void GeneratorHitParticle(string name, float radius, string soundName)
    {
        ScreenShake.Instance.Shake(0.15f, 0.2f);
        GameObject boomParticle = ParticlePool.Instance.GetFromPool(name);
        boomParticle.transform.position = transform.position;
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(radius, gameObject, enemyLayer, new HashSet<int> { 0, 1, 2, 3, 4, 5 }, radiance: Radiance);
        AudioManager.Instance.sfxPool.PlaySFX(soundName);
    }

    protected override void ProperityUpgrade()
    {
        base.ProperityUpgrade();
        damage.AddModifier(new AttributeModifier(0.25f, ModifierType.Percent, null));
        damageMultiplier += 0.25f;
    }
}
