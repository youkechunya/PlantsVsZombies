using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class UpgradeTraining : BaseSkill
{
    protected float upgradeRange = 0.4f;
    List<Collider2D> withinRange = new();
    List<Collider2D> newWithinRange = new();

    [SerializeField] private GameObject specialEffect;

    protected override void Update()
    {
        base.Update();
        withinRange = newWithinRange;
        newWithinRange = Physics2D.OverlapCircleAll(transform.position, upgradeRange, playerLayer).ToList();
        foreach (var coll in withinRange)
        {
            if (!newWithinRange.Contains(coll))
            {
                coll.GetComponent<BaseCharacter>().UpdateLight(1);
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
            coll.GetComponent<BaseCharacter>().UpdateLight(1);
            coll.GetComponent<VeterancySystem>().InstantUpgrade(1);
        }
    }

    protected override void Cancel()
    {
        foreach (var coll in newWithinRange)
        {
            if (coll == null)
                continue;
            coll.GetComponent<BaseCharacter>().UpdateLight(1);
        }
        base.Cancel();
    }
}
