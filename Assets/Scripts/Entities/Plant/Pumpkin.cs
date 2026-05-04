using UnityEngine;

public class Pumpkin : WallNut
{
    public override void UpdateSortingLayer()
    {
        transform.GetChild(0).GetComponent<SpriteRenderer>().sortingOrder = row * 9 + 3;
        transform.GetChild(1).GetComponent<SpriteRenderer>().sortingOrder = row * 9 + 1;
    }
}
