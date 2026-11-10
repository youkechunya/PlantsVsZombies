using UnityEngine;

public struct DetectParams
{
    /// <summary>
    /// 判定中心
    /// </summary>
    public Vector2 center;
    /// <summary>
    /// 方向
    /// </summary>
    public Vector2 dir;
    /// <summary>
    /// 检测距离
    /// </summary>
    public float range;
    /// <summary>
    /// 所在行
    /// </summary>
    public int row;
    /// <summary>
    /// 敌人层级
    /// </summary>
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
