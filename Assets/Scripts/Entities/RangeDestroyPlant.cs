using System.Collections.Generic;
using UnityEngine;

public class RangeDestroyPlant : MonoBehaviour
{
    private Collider2D coll;
    private List<BasePlant> onceAttack = new();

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
            BasePlant plants = GridManager.Instance.GetCellAnyPlant(plant.cellPosition);
            int checkCount = 0;
            do
            {
                checkCount++;

                // 如果检查次数太多，报错并退出
                if (checkCount > 50)
                {
                    Debug.LogError($"死循环检测！检查了 {checkCount} 次，强制退出！");
                    coll.enabled = false;
                    break;  // 强制退出循环
                }
                if (plants != null && !plants.IsDead)
                {
                    if (plants is CharredPlant || plants is IceShroom)
                    {
                        plants.InstantDead();
                    }
                    else
                    {
                        // 造成伤害
                        plants.TakeDamage(gameObject, plant.Health, transform.position, false, false);
                    }
                    onceAttack.Add(plants);
                    plants = GridManager.Instance.GetCellAnyPlant(plant.cellPosition);
                }
            } while (plants != null && !plants.IsDead && !onceAttack.Contains(plants));
            coll.enabled = false;
        }
    }
}
