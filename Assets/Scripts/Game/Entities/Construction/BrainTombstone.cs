using System.Collections;
using UnityEngine;

public class BrainTombstone : BaseConstruction
{
    /// <summary>
    /// 冷却时间
    /// </summary>
    [SerializeField] private float cooldown = 12f;
    /// <summary>
    /// 最快冷却时间
    /// </summary>
    protected float cooldownMin = 12f;
    /// <summary>
    /// 最慢冷却时间
    /// </summary>
    protected float cooldownMax = 13f;
    /// <summary>
    /// 生产时的亮度
    /// </summary>
    private readonly float processBrightness = 4;

    /// <summary>
    /// 一次产生的数量
    /// </summary>
    protected int produceCount = 1;

    private float produceSpeed = 1.0f;

    [SerializeField] protected int eachBrainCost = 25;

    [SerializeField] private ParticleSystem dirtRise;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        produceSpeed = 1.0f;
        cooldown = Random.Range(3.0f, 12.5f);
    }

    protected override void Update()
    {
        base.Update();
        if (!Pause)
        {
            cooldown -= Time.deltaTime;
        }

        if (cooldown <= 0)
        {
            StartCoroutine(Process());
        }
    }

    public void StopParticle() => dirtRise.Stop();

    protected virtual IEnumerator Process()
    {
        brightness = 1;
        cooldown = Random.Range(cooldownMin, cooldownMax) / produceSpeed;
        // 更新亮度
        while (brightness < processBrightness)
        {
            UpdateLight(brightness);
            brightness += Time.deltaTime * 4;
            yield return null;
        }

        Produce();

        // 恢复亮度
        while (brightness > 1f)
        {
            brightness = Mathf.Clamp(brightness -= Time.deltaTime * 4, 1, 5);
            UpdateLight(brightness);
            yield return null;
        }
    }

    protected virtual void Produce()
    {
        for (int i = 0; i < produceCount; i++)
        {
            Util.SpawnSunOrBrain(ObjectName.Brain, transform.position, eachBrainCost);
            // veterancySystem.Experiment += (int)(eachBrainCost * 0.6f);
        }
    }

    protected override void ProperityUpgrade()
    {
        produceSpeed *= 1.4f;
    }

    protected override void UnitSpeedUpgrade()
    {
        produceSpeed *= 1.2f;
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {

            return;
        }
        if (upgradeCount == 0)
        {

        }
        else if (upgradeCount == 1)
        {

        }
    }
}
