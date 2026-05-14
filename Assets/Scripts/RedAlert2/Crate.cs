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
            if (GridManager.Instance.CheckIsPool(CellPosition))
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

    public int row;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out BaseCharacter character))
        {
            if (character.row != row)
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
        int random = Random.Range(0, buffs.Length + 1);
        if (random == buffs.Length)
        {
            AudioManager.Instance.sfxPool.PlaySFX("gcrafree");
            if (getter.CompareTag("Zombie"))
            {
                CellType cell = GridManager.Instance.GetCellType(cellPosition);
                if (cell == CellType.PoolDay || cell == CellType.PoolNight)
                {
                    RandomBuff(getter, layer);
                    return;
                }
                int randomZombie = Random.Range(0, zombies.Count);
                Vector3 spawnPosition = getter.transform.position;
                switch (zombies[randomZombie].GetComponent<BaseZombie>())
                {
                    case NormalZombie:
                        spawnPosition += new Vector3(0, -0.1f);
                        break;
                    case BackupDancer:
                        spawnPosition += new Vector3(0, -0.25f);
                        break;
                }
                ZombieSpawner.Instance.SpawnZombie(zombies[randomZombie].name, 1, getter.GetComponent<BaseCharacter>().row, spawnPosition);
            }
            else
            {
                int randomSeed = Random.Range(0, seeds.Count);
                LevelManager.Instance.InitialDisposableSeed(seeds[randomSeed], 1, false);
            }
        }
        else
        {
            BaseCharacter character = getter.GetComponent<BaseCharacter>();
            switch (buffs[random].name)
            {
                case "Armor":
                    if (character.getArmor)
                    {
                        RandomBuff(getter, layer);
                        return;
                    }
                    break;
                case "Firepower":
                    if (character.GetFirepower)
                    {
                        RandomBuff(getter, layer);
                        return;
                    }
                    break;
                case "Speed":
                    if (character.GetSpeed)
                    {
                        RandomBuff(getter, layer);
                        return;
                    }
                    break;
                case "Veteran":
                    if (character.Elite)
                    {
                        RandomBuff(getter, layer);
                        return;
                    }
                    break;
            }
            GameObject buff = ObjectPool.Instance.GetFromPool(buffs[random].name);
            buff.transform.position = transform.position;
            buff.GetComponent<Buff>().getBuffObj = getter.GetComponent<BaseCharacter>();
            buff.GetComponent<Buff>().GetBuffLayer = layer;
        }
        GridManager.Instance.UpdateCrateGrid(CellPosition, 1);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
