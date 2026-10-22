using System.Collections;
using UnityEngine;

/// <summary>
/// 毁灭菇爆炸后留下的弹坑
/// </summary>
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
            if (GridManager.Instance.CheckGrid(cellPosition) == MapCellType.Pool)
            {
                // 如果当前格存在漂浮物
                GameObject floatObj = GridManager.Instance.GetFloatObj(cellPosition);
                // 设置为父物体
                transform.SetParent(floatObj.transform);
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
        GridManager.Instance.RemoveCrater(cellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
