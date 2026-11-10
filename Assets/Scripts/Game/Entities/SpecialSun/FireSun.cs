using System.Collections;
using UnityEngine;

public class FireSun : SpecialSun
{
    [SerializeField] private GameObject firePea;
    [SerializeField] private Vector2 xRange = new(-6f, 2f);
    [SerializeField] private Vector2 rotationRange = new(-60f, -30f);
    private readonly float spawnInterval = 0.2f;

    protected void OnEnable()
    {
        EffectTime = 10f;
    }

    protected override IEnumerator Effect()
    {
        float timer = 0;
        while (timer < effectTime)
        {
            // 生成火焰豌豆
            float ranX = Random.Range(xRange.x, xRange.y);
            float ranRotate = Random.Range(rotationRange.x, rotationRange.y);

            GameObject firePeaObj = ObjectPool.Instance.GetFromPool(firePea.name);
            firePeaObj.GetComponentInChildren<BaseProjectile>(true).InitializedProjectile(-1, Spawner);
            if (firePeaObj != null)
            {
                firePeaObj.transform.SetPositionAndRotation(
                    new Vector3(ranX, LevelManager.Instance.levelConfig.mapConfig.maps[
                        Util.GetRowInMapIndex(Spawner.TryGetComponent(out BaseCharacter baseCharacter) ? baseCharacter.Row : 0
                        ,LevelManager.Instance.levelConfig.gridConfig
                        , baseCharacter)
                        ].top),
                    Quaternion.Euler(0, 0, ranRotate)
                );
            }

            timer += spawnInterval;
            yield return new WaitForSeconds(spawnInterval);
        }

        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
