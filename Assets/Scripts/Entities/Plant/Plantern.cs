using System.Collections.Generic;
using UnityEngine;

public class Plantern : BasePlant
{
    private float lightingRadius = 2.5f;
    [SerializeField] private LayerMask fogLayer;
    private readonly HashSet<SpriteRenderer> affectedFog = new();
    private readonly HashSet<SpriteRenderer> currentHitsBuffer = new();
    private readonly List<SpriteRenderer> toRemoveList = new();

    protected float fearRadius = 1.2f;

    /// <summary>
    /// 每次获得经验的时间
    /// </summary>
    protected float getExpDuration = 1f;
    protected int expGetPerTime = 1;
    protected float currentTime = 0f;

    protected override void Update()
    {
        if (Pause)
            return;
        base.Update();
        EliteEffect();
        ExpGetter();
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, lightingRadius, fogLayer);
        currentHitsBuffer.Clear();
        foreach (var hit in hits)
        {
            if (!hit.TryGetComponent(out SpriteRenderer sprite))
                continue;

            currentHitsBuffer.Add(sprite);
            if (affectedFog.Add(sprite))
            {
                FogManager.Instance.AddLight(sprite);
            }
        }

        toRemoveList.Clear();
        foreach (var fog in affectedFog)
        {
            if (!currentHitsBuffer.Contains(fog))
            {
                FogManager.Instance.RemoveLight(fog);
                toRemoveList.Add(fog);
            }
        }

        foreach (var fog in toRemoveList)
        {
            affectedFog.Remove(fog);
        }
    }

    protected void EliteEffect()
    {
        if (!Elite)
            return;

        Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position, fearRadius, enemyLayer);
        if (colls.Length <= 0)
            return;

        foreach (var enemy in colls)
        {
            if (enemy.TryGetComponent(out BaseCharacter character))
            {
                character.buffManager.AddBuff(BuffType.ShortFear, this);
            }
        }
    }

    protected void ExpGetter()
    {
        if (currentTime > 0f || affectedFog.Count == 0)
        {
            currentTime -= Time.deltaTime;
            return;
        }
        veterancySystem.Experiment += expGetPerTime;
        currentTime = getExpDuration;
    }

    public override void ReturnToPool()
    {
        ClearAffectedFog();
        base.ReturnToPool();
    }

    protected override void PauseEvent()
    {
        ClearAffectedFog();
    }

    private void ClearAffectedFog()
    {
        foreach (var fog in affectedFog)
        {
            if (fog != null)
            {
                FogManager.Instance.RemoveLight(fog);
            }
        }
        affectedFog.Clear();
    }

    /// <summary>
    /// 资历提升的特殊变化
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            lightingRadius = 3.75f;
            return;
        }
        if (upgradeCount == 0)
        {
            lightingRadius = 2.5f;
        }
        else if (upgradeCount == 1)
        {
            lightingRadius = 3.75f;
        }
    }
}
