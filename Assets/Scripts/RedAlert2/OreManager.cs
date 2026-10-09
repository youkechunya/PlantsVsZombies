using System.Collections.Generic;
using UnityEngine;

public class OreManager : MonoBehaviour
{
    /// <summary>
    /// ±¦Ê¯¿ó
    /// </summary>
    [SerializeField] private GameObject gem;
    /// <summary>
    /// Ì©²®ÀûÑÇ¿ó
    /// </summary>
    [SerializeField] private GameObject tib;

    public void InitializedOre(LevelConfig config)
    {
        var list = config.originOres;
        foreach (var item in list)
        {
            Vector3 targetPosition = GridManager.grid.GetCellCenterWorld(item.position);
            GameObject ore = null;
            switch (item.oreType)
            {
                case OreType.Tib:
                    ore = ObjectPool.Instance.GetFromPool(tib.name);
                    break;
                case OreType.Gem:
                    ore = ObjectPool.Instance.GetFromPool(gem.name);
                    break;
            }
            ore.transform.position = targetPosition;
            Ore oreScript = ore.GetComponent<Ore>();
            oreScript.position = item.position;
            oreScript.oreType = item.oreType;
           // GridManager.Instance.AddOre(oreScript, item.position);
        }
    }
}
