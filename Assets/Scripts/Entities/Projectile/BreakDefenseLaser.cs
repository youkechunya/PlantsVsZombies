using System.Collections.Generic;
using UnityEngine;

public class BreakDefenseLaser : Laser
{
    protected BuffType buff;

    protected float breakRadius = 1f;

    public void Initialized(Vector2 startPosition, float detectedRange, LayerMask enemyLayer,
        int row, bool antiAir, Vector2 dir, GameObject shooter, int damage, List<GameObject> beAttackObjects, BuffType buffType)
    {
        this.shooter = shooter;
        this.damage = damage;
        this.enemyLayer = enemyLayer;
        buff = buffType;
        transform.position = Vector2.zero;
        Vector2 endPosition = Detected(startPosition, detectedRange, row, antiAir, dir, beAttackObjects: beAttackObjects);
        if (target != null)
            endVFX.transform.position = target.groundDetectedPosition.position;
        else
            endVFX.transform.position = endPosition;
        line.SetPosition(0, startPosition);
        line.SetPosition(1, endPosition);
        int sortingOrder = shooter.GetComponent<DamageableObject>().sortingGroup.sortingOrder + Util.eachRowSortingOrder;
        line.sortingOrder = sortingOrder;
        endVFX.GetComponent<ParticleSystemRenderer>().sortingOrder = sortingOrder;
        a = 1f;
        init = true;
    }

    protected override void DetectedEvent()
    {
        Collider2D[] colls = Physics2D.OverlapCircleAll(target.centerPoint.transform.position, breakRadius, enemyLayer);
        foreach (var coll in colls)
        {
            if (coll.TryGetComponent(out BuffManager buffManager))
            {
                buffManager.AddBuff(buff, shooter.GetComponent<BaseCharacter>());
            }
        }
    }
}
