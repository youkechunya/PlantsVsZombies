using System.Collections;
using UnityEngine;

public class FireSun : SpecialSun
{
    [SerializeField] private GameObject firePea;
    [SerializeField] private Vector2 xRange = new(-6f, 2f);
    [SerializeField] private Vector2 rotationRange = new(-60f, -30f);
    private readonly float spawnInterval = 0.2f;

    protected override void OnEnable()
    {
        base.OnEnable();
        EffectTime = 10f;
    }

    protected override IEnumerator Effect()
    {
        float timer = 0;
        while (timer < effectTime)
        {
            // Éú³É»ðÑæÍã¶¹
            float ranX = Random.Range(xRange.x, xRange.y);
            float ranRotate = Random.Range(rotationRange.x, rotationRange.y);

            GameObject firePeaObj = ObjectPool.Instance.GetFromPool(firePea.name);
            firePeaObj.GetComponentInChildren<BaseProjectile>(true).Row = 10;
            firePeaObj.GetComponentInChildren<BaseProjectile>(true).Shooter = Spawner;
            if (firePeaObj != null)
            {
                firePeaObj.transform.SetPositionAndRotation(
                    new Vector3(ranX, 4f),
                    Quaternion.Euler(0, 0, ranRotate)
                );
            }

            timer += spawnInterval;
            yield return new WaitForSeconds(spawnInterval);
        }

        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
