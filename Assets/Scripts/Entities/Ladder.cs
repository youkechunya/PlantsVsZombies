using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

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
        RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up, 1f, Util.GROUND_LAYER);
        if (hit.collider == null)
            return;

        affectedGround = hit.collider.GetComponent<EdgeCollider2D>();
        if (affectedGround == null)
            return;

        Vector2[] originPoints = affectedGround.points;
        if (originPoints == null || originPoints.Length == 0)
            return;

        groundPoints.Clear();
        placePoints.Clear();
        groundPoints.AddRange(originPoints);

        Vector3 pos = transform.position + new Vector3(-1.7f, 0);
        Vector2 leftPos = new(pos.x - 0.2f, originPoints[0].y);
        Vector2 centerPos = new(pos.x, originPoints[0].y + 0.9f);
        Vector2 rightPos = new(pos.x + 0.4f, originPoints[0].y);
        groundPoints.Add(leftPos);
        groundPoints.Add(centerPos);
        groundPoints.Add(rightPos);
        placePoints.Add(leftPos);
        placePoints.Add(centerPos);
        placePoints.Add(rightPos);

        groundPoints.Sort((a, b) => a.x.CompareTo(b.x));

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
        foreach(var point in placePoints)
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
