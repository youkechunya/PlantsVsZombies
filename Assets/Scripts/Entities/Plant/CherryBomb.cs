using UnityEngine;

public class CherryBomb : CharredPlant
{
    /// <summary>
    /// 附属物（爆炸后产物）
    /// </summary>
    [SerializeField] private GameObject potatoMine;
    [SerializeField] private GameObject cherryBomb;

    protected override void OnEnable()
    {
        base.OnEnable();
    }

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
        Vector3Int position = cellPosition;
        position.y += 1;
        int x = position.x - 1;
        for (int i = 0; i < 3; i++)
        {
            position.x = x;
            if (GridManager.Instance.PlantPlaceable(this, position, true))
            {
                GameObject plant = ObjectPool.Instance.GetFromPool(name);
                Util.DirectPlacement(plant, position,
                    LevelManager.Instance.levelConfig.mapType == MapType.RoofDay || LevelManager.Instance.levelConfig.mapType == MapType.RoofNight);
            }
            position.x += 1;
            if (GridManager.Instance.PlantPlaceable(this, position, true))
            {
                GameObject plant1 = ObjectPool.Instance.GetFromPool(name);
                Util.DirectPlacement(plant1, position,
                    LevelManager.Instance.levelConfig.mapType == MapType.RoofDay || LevelManager.Instance.levelConfig.mapType == MapType.RoofNight);
            }
            position.x += 1;
            if (GridManager.Instance.PlantPlaceable(this, position, true))
            {
                GameObject plant2 = ObjectPool.Instance.GetFromPool(name);
                Util.DirectPlacement(plant2, position,
                    LevelManager.Instance.levelConfig.mapType == MapType.RoofDay || LevelManager.Instance.levelConfig.mapType == MapType.RoofNight);
            }
            position.y -= 1;
        }
    }
}