using System.Collections.Generic;
using UnityEngine;

public class Ladder : MonoBehaviour
{
    private List<Vector2> groundPoints = new();
    private readonly List<Vector2> placePoints = new();
    private readonly List<Vector2> tempPoints = new();

    public bool active;
    public EdgeCollider2D affectedGround;

    public Vector3Int cellPosition;

    public void PlaceLadder(Vector3Int position)
    {
        // 检测地板
        RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up, 1f, Util.groundLayer);
        if (hit.collider == null)
            return;

        // 获取地板碰撞体
        affectedGround = hit.collider.GetComponent<EdgeCollider2D>();
        GroundRow groundRow = hit.collider.GetComponent<GroundRow>();
        if (affectedGround == null)
            return;

        // 获取初始点
        Vector2[] originPoints = affectedGround.points;
        if (originPoints == null || originPoints.Length == 0)
            return;

        groundPoints.Clear();
        placePoints.Clear();
        // 添加初始点
        groundPoints.AddRange(originPoints);

        Vector3 pos = transform.position;
        Vector2 leftPos = new(pos.x - 0.2f, originPoints[0].y);
        Vector2 rightPos = new(pos.x + 0.2f, originPoints[0].y);
        Vector2 centerPos = new(pos.x, originPoints[0].y + 0.9f);

        int mapIndex = Util.GetRowInMapIndex(cellPosition.y, LevelManager.Instance.levelConfig.gridConfig);
        // 屋顶斜坡判定
        if (LevelManager.Instance.levelConfig.mapConfig.maps[mapIndex].onRoof && rightPos.x <= 1.2f)
        {
            pos.x -= 0.12f;
            leftPos.x = pos.x - 0.32f;
            rightPos.x = pos.x + 0.36f;
            leftPos.y = 2f / (7f + 1.2f) * leftPos.x - (12f / 41f);
            rightPos.y = 2f / (7f + 1.2f) * rightPos.x - (12f / 41f);
            centerPos = new(pos.x, originPoints[0].y + 0.6f - Mathf.Abs(leftPos.y - rightPos.y));
        }

        groundPoints.Add(leftPos);
        groundPoints.Add(centerPos);
        groundPoints.Add(rightPos);
        placePoints.Add(leftPos);
        placePoints.Add(centerPos);
        placePoints.Add(rightPos);

        groundPoints.Sort((a, b) => b.x.CompareTo(a.x));

        cellPosition = position;
        GridManager.Instance.AddLadder(this, cellPosition);
        affectedGround.points = groundPoints.ToArray();
        active = true;
    }

    public void RemoveLadder()
    {
        if (groundPoints.Count == 0) return;
        tempPoints.Clear();
        tempPoints.AddRange(groundPoints);
        foreach (var point in placePoints)
        {
            if (tempPoints.Contains(point))
                tempPoints.Remove(point);
        }
        GridManager.Instance.RemoveLadder(cellPosition);
        groundPoints = tempPoints;
        affectedGround.points = groundPoints.ToArray();
        affectedGround = null;
        active = false;
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void OnDestroy()
    {
        affectedGround = null;
        active = false;
    }
}