using System.Collections.Generic;
using UnityEngine;

public class Jalapeno : CharredPlant
{
    private readonly float fireScale = 0.75f;

    protected override void Boom()
    {
        readyExplosion = true;
        if (row < LevelManager.Instance.iceLineRenderers.Length && LevelManager.Instance.iceLineRenderers[row] != null)
        {
            Destroy(LevelManager.Instance.iceLineRenderers[row]);
            LevelManager.Instance.iceLineRenderers[row] = null;
        }
        ScreenShake.Instance.Shake(0.15f, 0.2f);
        Vector3 explosionPosition = transform.position + new Vector3(-10, 0, 0);
        explosionPosition.y = 1.66f - row * LevelManager.Instance.rowOffset;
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
                SummonBoom(explosionPosition, 10, 0.1f);
                explosionPosition += new Vector3(0, 0.9f, 0);
            }
        }
        for (int i = 0; i < 9; i++)
        {
            GridManager.Instance.RemoveIce(new Vector3Int(i - 6, LevelManager.Instance.totalRow - row - 4));
        }
        AudioManager.Instance.sfxPool.PlaySFX(explosionSound.name);
        if (baseGroundPlant != null)
            baseGroundPlant.RemoveFromBaseGroundPlant();
        GridManager.Instance.UpdateGridAfterRemove(this, cellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void SummonBoom(Vector3 explosionPosition, int row, float explodeRange)
    {
        Vector3 targetPosition = explosionPosition;
        if (row != 10 && LevelManager.Instance.levelConfig.mapType == MapType.RoofDay || LevelManager.Instance.levelConfig.mapType == MapType.RoofNight)
        {
            float y = Util.CalculateRoofYOffset(explosionPosition.x, row, 0f);
            targetPosition.y = y;
        }
        GameObject boomParticle = ParticlePool.Instance.GetFromPool(explosive.name);
        boomParticle.transform.position = targetPosition;
        boomParticle.transform.localScale = Vector3.one * fireScale;
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = boomParticle.transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(explodeRange, gameObject, enemyLayer, new HashSet<int> { row }, isJalapeno: true, radiance: Radiance);
    }

    protected override void SpecialEffect()
    {

    }
}
