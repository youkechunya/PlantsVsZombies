using UnityEngine;

public class CherryBomb : CharredPlant
{
    /// <summary>
    /// 附属物（爆炸后产物）
    /// </summary>
    [SerializeField] private GameObject potatoMine;
    [SerializeField] private GameObject cherryBomb;

    protected override void Boom()
    {
        effectRows = new System.Collections.Generic.HashSet<int> { row - 1, row, row + 1, };
        if (Elite)
        {
            float random = Random.Range(0.0f, 100.0f);
            if (random <= 30.0f)
            {
                Spawn(cherryBomb.name);
            }
            else
            {
                Spawn(potatoMine.name);
            }
        }

        base.Boom();
    }

    private void Spawn(string name)
    {
        Vector3Int position = CellPosition;
        position.y += 1;
        int x = position.x - 1;
        for (int i = 0; i < 3; i++)
        {
            position.x = x;
            if (GridManager.Instance.PlantPlaceable(this, position, true))
            {
                GameObject plant = ObjectPool.Instance.GetFromPool(name);
                Util.DirectPlacement(plant, LevelManager.Instance.levelConfig, position);
            }
            position.x += 1;
            if (GridManager.Instance.PlantPlaceable(this, position, true))
            {
                GameObject plant1 = ObjectPool.Instance.GetFromPool(name);
                Util.DirectPlacement(plant1, LevelManager.Instance.levelConfig, position);
            }
            position.x += 1;
            if (GridManager.Instance.PlantPlaceable(this, position, true))
            {
                GameObject plant2 = ObjectPool.Instance.GetFromPool(name);
                Util.DirectPlacement(plant2, LevelManager.Instance.levelConfig, position);
            }
            position.y -= 1;
        }
    }
}
