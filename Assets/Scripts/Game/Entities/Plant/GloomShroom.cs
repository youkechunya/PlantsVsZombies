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

    private bool cherryExplosionReady;
    private bool doomExplosionReady;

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

        if (InputManager.Instance.CurrentInputState != InputState.Default)
        {
            UpdateLight(1f);
            return;
        }

        if (cherryExplosionReady || doomExplosionReady)
        {
            if (!PointerOnSelf)
                return;

            UpdateLight(3f);
            if (PointerInput.PressedThisFrame)
            {
                if (doomExplosionReady)
                {
                    GeneratorHitParticle(explosion[1].name, 3f, explosionSound[1], 500);
                    doomExplosionReady = false;
                    return;
                }
                if (cherryExplosionReady)
                {
                    cherryExplosionReady = false;
                    GeneratorHitParticle(explosion[0].name, 1.4f, explosionSound[0], 300);
                    return;
                }
            }
        }
    }

    protected override bool Detected(Vector2 dir)
    {
        List<BaseCharacter> result = detector.DetectInCircle(
         new DetectParams(transform.position, transform.right, detectedRange, -1, enemyLayer, false, DivingDetect, false),
         belongMap);

        detectedListCache.Clear();

        if (result != null)
            detectedListCache.AddRange(result);

        detectedListCache.RemoveAll(c => c == null || c is BaseConstruction);
        return detectedListCache.Count != 0;
    }

    /// <summary>
    /// 命中处理：升级1后减速 + 精英爆炸
    /// </summary>
    protected override void OnHitZombie(BaseCharacter character)
    {
        base.OnHitZombie(character);

        if (upgradeCount >= 1)
            character.buffManager.AddBuff(BuffType.Cold, this);
    }

    /// <summary>
    /// 喷雾后额外触发精英爆炸
    /// </summary>
    protected override void OnAttackTriggered()
    {
        base.OnAttackTriggered();

        if (!Elite) return;

        if (cherryExplosionReady || doomExplosionReady)
            return;

        if (attackCount % 50 == 0 && attackCount % 150 != 0)
            cherryExplosionReady = true;
        else if (attackCount % 150 == 0)
            doomExplosionReady = true;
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

    private void GeneratorHitParticle(string name, float radius, string soundName, int damage)
    {
        ScreenShake.Instance.Shake(0.15f, 0.2f);
        GameObject boomParticle = ObjectPool.Instance.GetFromPool(name);
        boomParticle.transform.position = transform.position;
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(radius, gameObject, enemyLayer, new HashSet<int> { -1 }, radiance: false, damage: damage, damageType: DamageType.Physics);
        AudioManager.Instance.sfxPool.PlaySFX(soundName);
    }

    protected override void ProperityUpgrade()
    {
        base.ProperityUpgrade();
        attack.AddModifier(new AttributeModifier(0.25f, ModifierType.Percent, null));
    }
}
