using UnityEngine;

public struct DetectParams
{
    public Vector2 center;
    public Vector2 dir;
    public float range;
    public int row;
    public LayerMask layer;
    public bool antiAir;
    public bool divingDetect;
    public bool antiAirAndGround;

    public DetectParams(Vector2 center, Vector2 dir, float range, int row, LayerMask layer, bool antiAir = false, bool divingDetect = false, bool antiAirAndGround = false)
    {
        this.center = center;
        this.dir = dir;
        this.range = range;
        this.row = row;
        this.layer = layer;
        this.antiAir = antiAir;
        this.divingDetect = divingDetect;
        this.antiAirAndGround = antiAirAndGround;
    }
}