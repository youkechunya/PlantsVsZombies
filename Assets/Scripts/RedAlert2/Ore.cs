using System;
using UnityEngine;

public class Ore : MonoBehaviour
{
    [Serializable]
    public class OreSprite
    {
        public Sprite[] sprites;
    }

    /// <summary>
    /// 每一阶段的价值
    /// </summary>
    [SerializeField] private int eachPieceValue;

    [SerializeField] private OreSprite[] allOreSprite;
    private int oreSpriteIndex;

    [SerializeField] private SpriteRenderer[] oreSprites;
    public Vector3Int position;

    public OreType oreType;

    private int remainOre;

    private void OnEnable()
    {
        oreSpriteIndex = UnityEngine.Random.Range(0, allOreSprite.Length);
        UpdateSprite(allOreSprite[oreSpriteIndex].sprites[^1]);
        remainOre = allOreSprite[oreSpriteIndex].sprites.Length;
    }

    private void UpdateSprite(Sprite newSprite)
    {
        foreach (var sprite in oreSprites)
        {
            sprite.sprite = newSprite;
        }
    }

    /// <summary>
    /// 返回是否开采成功（比如会出现好几个矿车开采同一个）
    /// </summary>
    /// <returns></returns>
    public bool Mine()
    {
        if (remainOre > 0)
        {
            remainOre--;
            if (remainOre != 0)
                UpdateSprite(allOreSprite[oreSpriteIndex].sprites[remainOre]);
            else
            {
                GridManager.Instance.RemoveOre(position);
                GameEvents.OnReturnToPool(gameObject.name, gameObject);
            }
            return true;
        }
        else
            return false;
    }
}
