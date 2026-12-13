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
        if (collision.TryGetComponent<BasePlant>(out var targetPlant))
        {
            if (targetPlant == null)
                return;

            // 对格子所有植物的伤害判定
            var plants = GridManager.Instance.GetAllPlantAtGround(targetPlant.CellPosition);
            if (plants != null && plants.Count > 0)
            {
                foreach (var plant in plants)
                {
                    if (plant == null)
                        continue;
                    plant.InstantDead(gameObject);
                }
            }

            coll.enabled = false;
        }
    }
}
