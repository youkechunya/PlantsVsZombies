using System.Collections.Generic;
using UnityEngine;

public class BuffLaser : Laser
{
    protected BuffType buff;

    protected float effectRadius;

    public void Initialized(Vector2 startPosition, float detectedRange, LayerMask enemyLayer,
        int row, bool antiAir, Vector2 dir, GameObject shooter, int damage, List<GameObject> beAttackObjects, BuffType buffType, float effectRadius)
    {
        buff = buffType;
        this.effectRadius = effectRadius;
        // 无法散射
        base.Initialized(startPosition, detectedRange, enemyLayer, row, antiAir, dir, shooter, damage, beAttackObjects, 0);
    }

    protected override void DetectedEvent()
    {
        if (damage > 0)
            base.DetectedEvent();
        Vector2 detectedPoint = target is BaseZombie zombie ? zombie.centerPoint.position : target.transform.position; 
        Collider2D[] colls = Physics2D.OverlapCircleAll(detectedPoint, effectRadius, enemyLayer);
        foreach (var coll in colls)
        {
            if (coll.TryGetComponent(out BuffManager buffManager))
            {
                buffManager.AddBuff(buff, shooter.GetComponent<BaseCharacter>());
            }
        }
    }
}
