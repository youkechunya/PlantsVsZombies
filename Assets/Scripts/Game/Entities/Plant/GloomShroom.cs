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

        detectedListCache.RemoveAll(c => c == null);
        return detectedListCache.Count != 0;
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

}
