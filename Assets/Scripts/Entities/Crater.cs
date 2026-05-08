using System.Collections;
using UnityEngine;

public class Crater : MonoBehaviour
{
    [SerializeField] private LayerMask plantLayer;

    private Sprite originSprite;
    public Sprite OriginSprite
    {
        get { return originSprite; }
        set
        {
            originSprite = value;
            spriteRenderer.sprite = OriginSprite;
            if (GridManager.Instance.CheckIsPool(cellPosition))
            {
                // 如果当前格存在漂浮物
                if (GridManager.Instance.CheckFloatExist(cellPosition))
                {
                    // 设置为父物体
                    transform.SetParent(GridManager.Instance.GetFloatObj(cellPosition).transform);
                }
                else
                {
                    GameObject floatObj = new();
                    floatObj.transform.position = cellPosition;
                    floatObj.AddComponent<FloatOnPool>();
                    transform.SetParent(floatObj.transform);
                    GridManager.Instance.UpdateFloatGrid(cellPosition, floatObj);
                }
            }
            Collider2D[] plant = Physics2D.OverlapCircleAll(transform.position, 0.1f, plantLayer);
            foreach (var p in plant)
            {
                if (p.TryGetComponent(out LilyPad pad))
                    GridManager.Instance.UpdatePoolGrid(cellPosition, 0);
                GameEvents.OnReturnToPool(p.name, p.gameObject);
            }
        }
    }
    public Sprite fadingSprite;

    SpriteRenderer spriteRenderer;

    public Vector3Int cellPosition;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        StartCoroutine(Exist());
    }

    private IEnumerator Exist()
    {
        yield return new WaitForSeconds(45f);
        spriteRenderer.sprite = fadingSprite;
        yield return new WaitForSeconds(45f);
        GridManager.Instance.UpdatePlantGrid(cellPosition, 1, null);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
