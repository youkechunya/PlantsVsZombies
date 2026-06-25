using System.Collections.Generic;
using UnityEngine;

public class Ladder : MonoBehaviour
{
    private List<Vector2> groundPoints = new();
    private readonly List<Vector2> placePoints = new();
    private List<Vector2> tempPoints = new();

    public bool active;
    public BasePlant placePlant;
    public EdgeCollider2D affectedGround;

    public void PlaceLadder()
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

        affectedGround.points = groundPoints.ToArray();
        placePlant.bePlaceLadder = true;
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
        groundPoints = tempPoints;
        affectedGround.points = groundPoints.ToArray();
        placePlant.bePlaceLadder = false;
        placePlant = null;
        affectedGround = null;
        active = false;
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void OnDestroy()
    {
        placePlant = null;
        affectedGround = null;
        active = false;
    }
}
