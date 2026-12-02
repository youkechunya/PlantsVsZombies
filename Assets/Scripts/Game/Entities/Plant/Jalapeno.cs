using System.Collections.Generic;
using UnityEngine;

public class Jalapeno : CharredPlant
{
    private readonly float fireScale = 0.75f;

    protected override void Boom()
    {
        readyExplosion = true;
        ZombieSpawner.Instance.RemoveIce(row);
        ScreenShake.Instance.Shake(0.15f, 0.2f);
        Vector3 explosionPosition = transform.position + new Vector3(-10, 0, 0);
        int mapIndex = Util.GetRowInMapIndex(row, LevelManager.Instance.levelConfig.gridConfig);
        explosionPosition.y = LevelManager.Instance.levelConfig.gridConfig.grids[mapIndex].TopRowY + 0.2f
             - Util.GetRowInMapRow(row, LevelManager.Instance.levelConfig.gridConfig, this)
             * LevelManager.Instance.levelConfig.gridConfig.grids[mapIndex].EachRowOffset;
        for (int i = 0; i < 23; i++)
        {
            if (Elite)
            {
                SummonBoom(explosionPosition, row, explodeRange);
                SummonBoom(explosionPosition + new Vector3(0, 0.9f, 0), row - 1, explodeRange);
                SummonBoom(explosionPosition + new Vector3(0, -0.9f, 0), row + 1, explodeRange);
                explosionPosition += new Vector3(0.8f, 0, 0);
            }
            else
            {
                SummonBoom(explosionPosition, row, explodeRange);
                explosionPosition += new Vector3(0.8f, 0, 0);
            }
        }
        explosionPosition = transform.position + new Vector3(0, -4.2f, 0);
        if (veterancySystem.Rank >= 2 || Elite)
        {
            for (int i = 0; i < 14; i++)
            {
                SummonBoom(explosionPosition, -1, 0.1f);
                explosionPosition += new Vector3(0, 0.9f, 0);
            }
        }

        int leftEdge = LevelManager.Instance.levelConfig.gridConfig.grids[mapIndex].topLeftCorner.y;
        int rightEdge = LevelManager.Instance.levelConfig.gridConfig.grids[mapIndex].bottomRightCorner.y;
        for (int i = leftEdge; i <= rightEdge; i++)
        {
            GridManager.Instance.RemoveIce(new Vector3Int(i, row));
        }
        AudioManager.Instance.sfxPool.PlaySFX(explosionSound);
        RemoveFromField();
        if (baseGroundPlant != null)
            baseGroundPlant.RemoveFromBaseGroundPlant();
        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void SummonBoom(Vector3 explosionPosition, int row, float explodeRange)
    {
        Vector3 targetPosition = explosionPosition;
        int mapIndex = Util.GetRowInMapIndex(row, LevelManager.Instance.levelConfig.gridConfig);
        if (mapIndex != -1 && LevelManager.Instance.levelConfig.mapConfig.maps[mapIndex].onRoof)
        {
            float y = Util.CalculateRoofYOffset(explosionPosition.x, row, 0f);
            targetPosition.y = y;
        }
        GameObject boomParticle = ObjectPool.Instance.GetFromPool(explosive.name);
        boomParticle.transform.position = targetPosition;
        boomParticle.transform.localScale = Vector3.one * fireScale;
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = boomParticle.transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(explodeRange, gameObject, enemyLayer, new HashSet<int> { row }, isJalapeno: true, radiance: false);
    }

    protected override void SpecialEffect()
    {

    }
}
