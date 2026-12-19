using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class FogManager : MonoBehaviour
{
    public static FogManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private GridConfig gridConfig;

    // 单个迷雾的缩放
    private readonly float fogScale = 0.87f;

    private readonly Dictionary<Vector2Int, int> fogLightCount = new();
    private readonly Dictionary<Vector2Int, SpriteRenderer> fogDict = new();

    private bool blowed;
    public bool Blowed
    {
        get { return blowed; }
        set
        {
            if (value)
            {
                currentTimer = returnDuration;
            }
            blowed = value;
        }
    }

    // 迷雾恢复时间
    private readonly float returnDuration = 20f;
    private float currentTimer = 0f;

    private void Update()
    {
        if (!blowed)
            return;

        if (currentTimer > 0)
        {
            currentTimer -= Time.deltaTime;
            return;
        }
        blowed = false;
        transform.DOMoveX(0.37f, 15f).OnComplete(() => transform.position = new(0.37f, 0.4f)).SetLink(gameObject);
    }

    protected void OnDestroy()
    {
        transform.DOKill();
    }

    // 生成迷雾
    public void GenerateFog(Sprite[] fogSprites, LevelConfig levelConfig)
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        fogLightCount.Clear();
        fogDict.Clear();

        this.gridConfig = levelConfig.gridConfig;

        for (int i = 0; i < gridConfig.grids.Count; i++)
        {
            if (gridConfig.grids[i].fogShape == null)
                continue;

            // 迷雾要按普通矩形网格铺，不能受屋顶左右斜坡的等距/翻转布局影响
            GridManager.Instance.ResetGridToFlat(i);

            GameObject root = new()
            {
                name = "FogRoot" + i
            };
            root.transform.SetParent(transform);
            root.transform.localPosition = new Vector3(6f, levelConfig.mapConfig.maps[i].mapPosition.y / 100f + 0.4f);
            for (int y = 0; y < gridConfig.grids[i].fogShape.Rows; y++)
            {
                for (int x = 0; x < gridConfig.grids[i].fogShape.Cols; x++)
                {
                    if (!gridConfig.grids[i].fogShape.Has(x, y))
                        continue;

                    Vector2Int cell = gridConfig.grids[i].fogShape.ToCell(x, y);
                    cell += new Vector2Int(levelConfig.gridConfig.grids[i].topLeftCorner.y, levelConfig.gridConfig.grids[i].topLeftCorner.x);

                    GameObject fog = new();
                    SpriteRenderer fogSprite = fog.AddComponent<SpriteRenderer>();
                    fogSprite.sprite = fogSprites[Random.Range(0, fogSprites.Length)];
                    fogSprite.sortingLayerName = "Character";
                    fogSprite.sortingOrder = 9999;

                    fog.transform.SetParent(root.transform);

                    Vector3 cellCenter = GridManager.GetCellCenterWorld(new Vector3Int(cell.x, cell.y, 0));
                    fog.transform.localPosition = cellCenter - new Vector3(0.37f, 0.4f, 0f);
                    fog.transform.localScale = Vector3.one * fogScale;

                    fog.layer = LayerMask.NameToLayer("Fog");

                    fogDict.Add(cell, fogSprite);
                    fogLightCount.Add(cell, 0);
                }
            }

            Vector3 targetLocal = new(0.37f - transform.position.x, levelConfig.mapConfig.maps[i].mapPosition.y + 0.4f - transform.position.y);

            root.transform.DOLocalMove(targetLocal, 2f).OnComplete(() => root.transform.position = targetLocal).SetLink(root);
        }
    }

    public void AddLight(Vector2Int cellPosition)
    {
        if (!fogDict.TryGetValue(cellPosition, out var renderer) || renderer == null)
            return;
        fogLightCount[cellPosition]++;
        fogDict[cellPosition].DOColor(new Color(1, 1, 1, 0), 0.5f).SetLink(fogDict[cellPosition].gameObject);
    }

    public void RemoveLight(Vector2Int cellPosition)
    {
        fogLightCount[cellPosition]--;
        if (fogLightCount[cellPosition] <= 0)
        {
            fogDict[cellPosition].DOColor(Color.white, 0.5f).SetLink(fogDict[cellPosition].gameObject);
        }
    }

    /// <summary>
    /// 取出圆形范围内的雾格
    /// </summary>
    public void GetCellsInRadius(Vector3 worldCenter, float radius, HashSet<Vector2Int> results)
    {
        results.Clear();

        Vector3Int center = GridManager.grid.WorldToCell(worldCenter);
        int range = Mathf.CeilToInt(radius / gridConfig.grids[LevelRecorder.Instance.CurrentMap].gridCellSize.x) + 1;

        for (int dx = -range; dx <= range; dx++)
            for (int dy = -range; dy <= range; dy++)
            {
                Vector2Int cell = new(center.x + dx, center.y + dy);
                if (!fogDict.TryGetValue(cell, out var _))
                    continue;
                Vector3 cellWorld = GridManager.GetCellCenterWorld(new Vector3Int(cell.x, cell.y, 0));
                if ((cellWorld - worldCenter).sqrMagnitude <= radius * radius)
                    results.Add(cell);
            }
    }
}
