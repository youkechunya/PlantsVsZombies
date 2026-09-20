using System.Collections.Generic;
using UnityEngine;

public class RangeDestroyPlant : MonoBehaviour
{
    private Collider2D coll;

    private void Awake()
    {
        coll = GetComponent<Collider2D>();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.TryGetComponent<BasePlant>(out var plant))
        {
            if (plant == null)
                return;

            // 对格子所有植物的伤害判定
            BasePlant basePlant = GridManager.Instance.GetAnyPlant(plant.cellPosition);
            do
            {
                if (basePlant == null)
                    break;
                if (basePlant is CharredPlant || basePlant is IceShroom)
                {
                    basePlant.InstantDead(gameObject);
                }
                else
                {
                    basePlant.TakeDamage(null, basePlant.Health, transform.position, DamageType.Physics);
                }
                basePlant = GridManager.Instance.GetAnyPlant(plant.cellPosition);
            } while (basePlant != null);

            coll.enabled = false;
        }
    }
}
