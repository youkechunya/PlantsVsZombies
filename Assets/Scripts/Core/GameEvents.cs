using System;
using UnityEngine;

/// <summary>
/// 事件管理器
/// </summary>
public static class GameEvents
{
    /// <summary>
    /// 游戏暂停事件
    /// </summary>
    public static Action OnGamePause;

    /// <summary>
    /// 游戏继续事件
    /// </summary>
    public static Action OnGameUnPause;

    /// <summary>
    /// 音乐播放事件
    /// </summary>
    public static Action<BGMType[]> OnBGMPlay;

    /// <summary>
    /// 返回大厅事件
    /// </summary>
    public static Action OnReturnToMenu;

    /// <summary>
    /// 选卡事件
    /// </summary>
    public static Action OnSelectedSeed;
    
    /// <summary>
    /// 返回对象/粒子池事件
    /// </summary>
    public static Action<string, GameObject> OnReturnToPool;

    /// <summary>
    /// 开始游戏后的阳光初始化
    /// </summary>
    public static Action OnSunManagerInitial;

    /// <summary>
    /// 游戏开始事件
    /// </summary>
    public static Action OnGameStart;

    /// <summary>
    /// 游戏失败事件
    /// </summary>
    public static Action OnGameOver;

    /// <summary>
    /// 生存模式中重新选卡事件
    /// </summary>
    public static Action OnReselectCard;

    /// <summary>
    /// 生存模式中开始游戏事件
    /// </summary>
    public static Action OnRestartGame;
}
