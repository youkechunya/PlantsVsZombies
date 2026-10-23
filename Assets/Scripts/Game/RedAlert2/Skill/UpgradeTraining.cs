using System.Collections.Generic;
using UnityEngine;

public class UpgradeTraining : BaseSkill
{
    protected float upgradeRange = 0.4f;
    // 碰撞体缓冲区
    private readonly Collider2D[] overlapBuffer = new Collider2D[32];
    private List<Collider2D> withinRange = new();
    private List<Collider2D> newWithinRange = new();

    [SerializeField] private GameObject specialEffect;

    protected override void Update()
    {
        base.Update();
        (withinRange, newWithinRange) = (newWithinRange, withinRange);
        newWithinRange.Clear();
        int count = Physics2D.OverlapCircleNonAlloc(transform.position, upgradeRange, overlapBuffer, playerLayer);
        for (int i = 0; i < count; i++)
            newWithinRange.Add(overlapBuffer[i]);
        foreach (var coll in withinRange)
        {
            if (!newWithinRange.Contains(coll))
            {
                if (coll.TryGetComponent<BaseCharacter>(out var character))
                    character.UpdateLight(1);
            }
        }

        foreach (var coll in newWithinRange)
        {
            if (!coll.TryGetComponent<BaseCharacter>(out var character))
                continue;

            if (withinRange.Contains(coll))
                character.UpdateLight(4);
            else
                character.UpdateLight(1);
        }
    }

    protected override void SkillAction()
    {
        GameObject specialEffect = ObjectPool.Instance.GetFromPool(this.specialEffect.name);
        specialEffect.transform.position = transform.position;
        foreach (var coll in newWithinRange)
        {
            if (coll == null)
                continue;
            if (coll.TryGetComponent<BaseCharacter>(out var character))
                character.UpdateLight(1);
            if (coll.TryGetComponent<VeterancySystem>(out var veterancySystem))
                veterancySystem.InstantUpgrade(1);
        }
    }

    protected override void Cancel()
    {
        foreach (var coll in newWithinRange)
        {
            if (coll == null)
                continue;
            if (coll.TryGetComponent<BaseCharacter>(out var character))
                character.UpdateLight(1);
        }
        base.Cancel();
    }
}
