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

            if (zombie.flyable)
            {
                zombie.transform.DOMoveX(10, 1f).OnComplete(() => zombie.InstantDead());
            }

            if (LayerMask.LayerToName(zombie.gameObject.layer) != "Zombie")
                continue;

            if (Elite)
            {
                zombie.OnDebuffGetter += zombie.TryFrozen;
                zombie.TakeDamage(null, 100, zombie.transform.position + new Vector3(0.1f, 0, 0));
            }
        }
        FogManager.Instance.Blowed = true;
        FogManager.Instance.transform.DOKill();
        FogManager.Instance.transform.DOMoveX(20, 1f);
    }

    public void BlowFinish()
    {
        if (lilyPad != null)
        {
            lilyPad.RemoveFromLilyPad();
        }
        // 停止当前所有协程
        StopAllCoroutines();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);

        // 在死亡时立即更新格子状态
        if (LevelManager.Instance != null && cellPosition != null)
        {
            GridManager.Instance.UpdatePlantGrid(cellPosition, 1, null);
        }
        if (beforePlaceScript == null)
        {
            Debug.Log("警告！预放置脚本丢失！！！");
            return;
        }

        // 重新启用预放置脚本
        beforePlaceScript.enabled = true;
    }
}
