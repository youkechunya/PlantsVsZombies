using System.Collections.Generic;
using UnityEngine;

public class GloomShroom : FumePlant
{
    protected BaseShroom shroom;

    [SerializeField] protected Color normalColor;
    [SerializeField] protected Color snowColor;

    [SerializeField] private GameObject explosionTrigger;
    [SerializeField] private GameObject[] explosion;
    private readonly string[] explosionSound = new string[2] { "cherrybomb", "doomshroom" };

    protected override void Awake()
    {
        base.Awake();
        shroom = GetComponent<BaseShroom>();
        if (shroom == null)
        {
            Debug.LogError("铸币又忘了加脚本啦！");
            return;
        }
    }

    protected override void Update()
    {
        if (shroom.IsSleeping)
            return;
        base.Update();
    }

    /// <summary>
    /// 命中处理：升级1后减速 + 精英爆炸
    /// </summary>
    protected override void OnHitZombie(BaseZombie zombie)
    {
        base.OnHitZombie(zombie);

        if (upgradeCount >= 1)
            zombie.buffManager.AddBuff(BuffType.Cold, this);
    }

    /// <summary>
    /// 喷雾后额外触发精英爆炸
    /// </summary>
    protected override void OnAttackTriggered()
    {
        base.OnAttackTriggered();

        if (!Elite) return;

        if (attackCount % 50 == 0 && attackCount % 150 != 0)
            GeneratorHitParticle(explosion[0].name, 1.4f, explosionSound[0]);
        else if (attackCount % 150 == 0)
            GeneratorHitParticle(explosion[1].name, 3f, explosionSound[1]);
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
        GameObject boomParticle = ObjectPool.Instance.GetFromPool(name);
        boomParticle.transform.position = transform.position;
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(radius, gameObject, enemyLayer, new HashSet<int> { -1 }, radiance: false);
        AudioManager.Instance.sfxPool.PlaySFX(soundName);
    }

    protected override void ProperityUpgrade()
    {
        base.ProperityUpgrade();
        attack.AddModifier(new AttributeModifier(0.25f, ModifierType.Percent, null));
    }

    protected override List<BaseZombie> DetectFumeTargets()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, detectedRange, transform.right, 0, enemyLayer);
        if (hits == null || hits.Length == 0)
            return null;

        // 剔除特定僵尸
        List<BaseZombie> zombies = new();
        foreach (var hit in hits)
        {
            if (hit.collider.TryGetComponent<BaseCharacter>(out var character))
            {
                var zombie = character as BaseZombie;
                if (zombie != null)
                {
                    if (zombie.flying)
                        continue;

                    zombies.Add(zombie);
                }
            }
        }
        return zombies;
    }
}
