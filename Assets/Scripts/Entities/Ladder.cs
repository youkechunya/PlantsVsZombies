using System.Collections.Generic;
using UnityEngine;

public class Ladder : MonoBehaviour
{
    private static readonly List<Vector2> tempPoints = new();

    public void PlaceLadder()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up, 1f, Util.GROUND_LAYER);
        if (hit.collider == null)
            return;

        EdgeCollider2D ground = hit.collider.GetComponent<EdgeCollider2D>();
        if (ground == null)
            return;

        Vector2[] originPoints = ground.points;
        if (originPoints == null || originPoints.Length == 0)
            return;

        tempPoints.Clear();
        tempPoints.AddRange(originPoints);

        Vector3 pos = transform.position + new Vector3(-1.7f, 0);
        tempPoints.Add(new Vector2(pos.x - 0.2f, originPoints[0].y));
        tempPoints.Add(new Vector2(pos.x, originPoints[0].y + 0.8f));
        tempPoints.Add(new Vector2(pos.x + 0.2f, originPoints[0].y));

        tempPoints.Sort((a, b) => a.x.CompareTo(b.x));

        ground.points = tempPoints.ToArray();
    }
}
