using System.Collections;
using UnityEngine;

public class SunFlower : BasePlant
{
    /// <summary>
    /// 冷却时间
    /// </summary>
    [SerializeField] private float cooldown = 24f;
    /// <summary>
    /// 最快冷却时间
    /// </summary>
    private readonly float cooldownMin = 23.5f;
    /// <summary>
    /// 最慢冷却时间
    /// </summary>
    private readonly float cooldownMax = 25f;
    /// <summary>
    /// 生产时的亮度
    /// </summary>
    private readonly float processBrightness = 4;

    /// <summary>
    /// 阳光预制体
    /// </summary>
    [SerializeField] private GameObject sun;

    /// <summary>
    /// 一次产生的数量
    /// </summary>
    protected int produceCount = 1;

    private float produceSpeed = 1.0f;
    private float beforeFearSpeed;

    [SerializeField] protected int eachSunCost = 25;

    protected override void OnEnable()
    {
        base.OnEnable();
        produceSpeed = 1.0f;
        cooldown = Random.Range(3.0f, 12.5f);
        ChangeState(PlantState.Action);
        OnFearEvent += OnFear;
        OnFearReliefEvent += OnFearRelief;
    }

    protected override void OnDisable()
    {
        OnFearEvent -= OnFear;
        OnFearReliefEvent -= OnFearRelief;
    }

    protected override void UpdateAction()
    {
        if (!Pause)
            cooldown -= Time.deltaTime;

        if (cooldown <= 0)
        {
            StartCoroutine(ProcessSun());
        }
    }

    /// <summary>
    /// 生产阳光
    /// </summary>
    /// <returns></returns>
    protected virtual IEnumerator ProcessSun()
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

        ProduceSun();

        // 恢复亮度
        while (brightness > 1f)
        {
            brightness = Mathf.Clamp(brightness -= Time.deltaTime * 4, 1, 5);
            UpdateLight(brightness);
            yield return null;
        }
    }

    protected virtual void ProduceSun()
    {
        for (int i = 0; i < produceCount; i++)
        {
            // 获取阳光
            GameObject sun = ObjectPool.Instance.GetFromPool(this.sun.name);
            sun.transform.position = transform.position;
            // 随机偏移
            float xOffset = Random.Range(-0.75f, 0.75f);
            sun.GetComponent<Sun>().SunValue = eachSunCost;
            sun.GetComponent<Sun>().StartSpawn(transform.position, new Vector2(transform.position.x + xOffset, transform.position.y));
            veterancySystem.Experiment += (int)(eachSunCost * 0.6f);
        }
    }

    protected override void UpdateIdle() { }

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
            produceCount = 4;
            return;
        }
        if (upgradeCount == 0)
        {
            produceCount = 1;
        }
        else if (upgradeCount == 1)
        {
            produceCount = 2;
        }
    }

    private void OnFear()
    {
        beforeFearSpeed = produceSpeed;
        produceSpeed *= 0.5f;
    }

    private void OnFearRelief()
    {
        produceSpeed = beforeFearSpeed;
    }
}
