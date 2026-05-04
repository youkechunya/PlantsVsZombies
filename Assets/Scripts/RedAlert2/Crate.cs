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

    private void OnTriggerEnter2D(Collider2D collision)
    {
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
        GameObject buff = ObjectPool.Instance.GetFromPool(buffs[random].name);
        buff.transform.position = transform.position;
        buff.GetComponent<Buff>().getBuffObj = getter.GetComponent<BaseCharacter>();
        buff.GetComponent<Buff>().GetBuffLayer = layer;
        GridManager.Instance.UpdateCrateGrid(CellPosition, 1);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
