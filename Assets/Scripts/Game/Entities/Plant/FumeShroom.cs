using System.Collections.Generic;
using UnityEngine;

public class FumeShroom : FumePlant
{
    protected BaseShroom shroom;

    [SerializeField] protected Color normalColor;
    [SerializeField] protected Color snowColor;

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

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        attack.baseValue = 20;
        ParticleColorChanger(normalColor);
        ParticleManage(false);
    }

    protected override void Update()
    {
        if (shroom.IsSleeping)
            return;

        base.Update();
    }

    /// <summary>
    /// 重写命中逻辑：精英时附带冰冻/减速
    /// </summary>
    protected override void OnHitZombie(BaseZombie zombie)
    {
        base.OnHitZombie(zombie);

        if (!Elite) return;

        bool frozen = Random.Range(0f, 100f) <= 4f;
        if (frozen)
            zombie.buffManager.AddBuff(BuffType.Frozen, this);
        else
            zombie.buffManager.AddBuff(BuffType.Cold, this);
    }

    /// <summary>
    /// 资历提升的特殊变化
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            detectedRange = 8f;
            ParticleSpeedChanger(detectedRange * 2);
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
            detectedRange = 8f;
        }
        ParticleSpeedChanger(detectedRange * 2);
    }

    protected override List<BaseZombie> DetectFumeTargets()
    {
        RaycastHit2D[] hits = Physics2D.BoxCastAll(transform.position, new Vector2(1f, 4f), 0f, transform.right, detectedRange, enemyLayer);
        if (hits == null || hits.Length == 0)
            return null;
        List<BaseZombie> zombies = new();
        foreach (var hit in hits)
        {
            if (!hit.collider.TryGetComponent<BaseZombie>(out var zombie))
                continue;
            if (zombie.flying)
                continue;
            if (zombie.Row != Row)
                continue;
            zombies.Add(zombie);
        }
        return zombies;
    }
}
