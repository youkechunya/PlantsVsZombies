using DG.Tweening;
using UnityEngine;

public class Blover : BasePlant
{
    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {
        ChangeState(PlantState.Action);
    }

    public void Blow()
    {
        AudioManager.Instance.sfxPool.PlaySFX("blover");
        Collider2D[] enemy = Physics2D.OverlapCircleAll(transform.position, 999f, enemyLayer);
        foreach (Collider2D coll in enemy)
        {
            if (!coll.TryGetComponent(out BaseZombie zombie))
                continue;

            if (zombie.BelongMap != belongMap)
                continue;

            if (zombie.flying)
            {
                int mapIndex = Util.GetRowInMapIndex(row, LevelManager.Instance.levelConfig.gridConfig);
                zombie.transform.DOMoveX(
                    LevelManager.Instance.levelConfig.gridConfig.grids[mapIndex].bottomRightCorner.y, 1f)
                    .OnComplete(() => zombie.InstantDead(gameObject))
                    .SetLink(gameObject);
            }

            if (LayerMask.LayerToName(zombie.gameObject.layer) != "Zombie")
                continue;

            if (Elite)
            {
                zombie.buffManager.AddBuff(BuffType.Frozen, this);
                zombie.TakeDamage(null, 50, zombie.transform.position + new Vector3(0.1f, 0, 0), DamageType.Physics);
            }
        }
        FogManager.Instance.Blowed = true;

        Transform fogRoot = FogManager.Instance.transform;
        fogRoot.DOKill();

        // 出场动画没播完就吹雾：把每个根节点的补间停掉，本地坐标归位
        for (int i = 0; i < fogRoot.childCount; i++)
        {
            Transform child = fogRoot.GetChild(i);
            child.DOKill();
            child.localPosition = new Vector3(0f, child.localPosition.y, child.localPosition.z);
        }

        fogRoot.DOMoveX(20, 1f).SetLink(gameObject);
    }

    public void BlowFinish()
    {
        if (baseGroundPlant != null)
        {
            baseGroundPlant.RemoveFromBaseGroundPlant();
        }
        // 停止当前所有协程
        StopAllCoroutines();

        // 在死亡时立即更新格子状态
        if (LevelManager.Instance != null && CellPosition != null)
        {
            GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        }
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
