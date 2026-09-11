using UnityEngine;

public class UnitFogExplorer : MonoBehaviour
{
    public float viewRadius = 5f;  // 视野半径（世界单位）
    private FogMeshSystem fogSystem;

    void Start()
    {
        fogSystem = FindObjectOfType<FogMeshSystem>();
    }

    void Update()
    {
        if (fogSystem == null) return;
        UpdateVisibility();
    }

    void UpdateVisibility()
    {
        // 先重置所有"可见"格子为"已探索"
        fogSystem.ResetVisibleToExplored();

        // 获取单位所在的格子坐标
        Vector2Int centerTile = fogSystem.WorldToGrid(transform.position);
        int radiusTiles = Mathf.CeilToInt(viewRadius / fogSystem.tileSize);

        // 遍历圆形范围内的格子
        for (int dx = -radiusTiles; dx <= radiusTiles; dx++)
        {
            for (int dy = -radiusTiles; dy <= radiusTiles; dy++)
            {
                Vector2Int tilePos = new(centerTile.x + dx, centerTile.y + dy);

                // 检查是否在地图范围内
                if (!fogSystem.IsValidTile(tilePos)) continue;

                // 计算距离（瓷砖坐标距离）
                float dist = Vector2Int.Distance(centerTile, tilePos);
                if (dist <= radiusTiles)
                {
                    // 标记为可见
                    fogSystem.SetTileState(tilePos, FogState.Visible);
                }
            }
        }

        // 更新Mesh颜色（只更新变化的格子）
        fogSystem.UpdateFogVisuals();
    }
}