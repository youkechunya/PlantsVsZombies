public enum FogState
{
    /// <summary>
    /// 未探索的地形（黑色部分）
    /// </summary>
    Unexplored,
    /// <summary>
    /// 已探索的地形但当前不显示（灰色部分）
    /// </summary>
    Explored,
    /// <summary>
    /// 已探索的地形（透明部分）
    /// </summary>
    Visible
}
