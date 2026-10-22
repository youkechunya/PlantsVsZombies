using System.Collections.Generic;
using UnityEngine;

public class Crate : MonoBehaviour
{
    private Vector3Int cellPosition;
    public Vector3Int CellPosition
    {
        get { return cellPosition; }
        set
        {
            cellPosition = value;
            if (GridManager.Instance.CheckGrid(cellPosition) == MapCellType.Pool)
            {
                crateSpriteRenderer.sprite = poolSprite;
                shadowSpriteRenderer.sprite = poolShadow;
                shadowSpriteRenderer.transform.localPosition = new Vector3(0.1f, -0.12f);
            }
            else
            {
                crateSpriteRenderer.sprite = landSprite;
                shadowSpriteRenderer.sprite = landShadow;
                shadowSpriteRenderer.transform.localPosition = new Vector3(0.16f, -0.08f);
            }
        }
    }
    [SerializeField] private GameObject[] buffs;

    [SerializeField] private LayerMask plantLayer;
    [SerializeField] private LayerMask zombieLayer;

    [SerializeField] private Sprite landSprite;
    [SerializeField] private Sprite landShadow;
    [SerializeField] private Sprite poolSprite;
    [SerializeField] private Sprite poolShadow;

    [SerializeField] private SpriteRenderer crateSpriteRenderer;
    [SerializeField] private SpriteRenderer shadowSpriteRenderer;

    [SerializeField] private List<SeedData> seeds;
    [SerializeField] private List<GameObject> zombies;

    private readonly string money = "Money";

    public int row;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out BaseCharacter character))
        {
            if (character.Row != row)
                return;
        }

        if (collision.CompareTag("Plant") || collision.CompareTag("AbsoluteImmunity") || collision.CompareTag("ZombieIgnore"))
        {
            RandomBuff(collision.gameObject, plantLayer);
        }
        else if (collision.CompareTag("Zombie"))
        {
            RandomBuff(collision.gameObject, zombieLayer);
        }
    }

    private void RandomBuff(GameObject getter, LayerMask layer)
    {
        int random = Random.Range(0, buffs.Length);
        if (!getter.TryGetComponent<BaseCharacter>(out var character))
            return;
        switch (buffs[random].name)
        {
            case "Armor":
                if (character.getArmor)
                {
                    SameBuff(character, layer);
                    return;
                }
                break;
            case "Firepower":
                if (character.GetFirepower)
                {
                    SameBuff(character, layer);
                    return;
                }
                break;
            case "Speed":
                if (character.GetSpeed)
                {
                    SameBuff(character, layer);
                    return;
                }
                break;
            case "Veteran":
                if (character.Elite)
                {
                    SameBuff(character, layer);
                    return;
                }
                break;
            case "RandomUnit":
                AudioManager.Instance.sfxPool.PlaySFX(SfxType.freeTank);
                if (getter.CompareTag("Zombie"))
                {
                    CellType cell = GridManager.Instance.GetCellType(cellPosition);
                    if (cell == CellType.PoolDay || cell == CellType.PoolNight)
                    {
                        RandomBuff(getter, layer);
                        return;
                    }
                    int randomZombie = Random.Range(0, zombies.Count);
                    ZombieSpawner.Instance.SpawnZombie(zombies[randomZombie].name, character.Row, getter.transform.position);
                }
                else
                {
                    int randomSeed = Random.Range(0, seeds.Count);
                    LevelManager.Instance.InitialDisposableSeed(seeds[randomSeed], 1, false);
                }
                GridManager.Instance.RemoveCrate(CellPosition);
                GameEvents.OnReturnToPool(gameObject.name, gameObject);
                return;
        }
        GameObject buff = ObjectPool.Instance.GetFromPool(buffs[random].name);
        buff.transform.position = transform.position;
        buff.GetComponent<Buff>().getBuffObj = character;
        buff.GetComponent<Buff>().GetBuffLayer = layer;
        GridManager.Instance.RemoveCrate(CellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void SameBuff(BaseCharacter character, LayerMask layer)
    {
        GetMoney(character, layer);
        GridManager.Instance.RemoveCrate(CellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void GetMoney(BaseCharacter character, LayerMask layer)
    {
        GameObject money = ObjectPool.Instance.GetFromPool(this.money);
        money.transform.position = transform.position;
        money.GetComponent<Buff>().getBuffObj = character;
        money.GetComponent<Buff>().GetBuffLayer = layer;
    }
}
