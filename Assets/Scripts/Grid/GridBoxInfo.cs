using System.Collections.Generic;
using UnityEngine;

public class GridBoxInfo
{
    /// <summary>
    /// 网格地板类型
    /// </summary>
    public MapCellType groundType;

    /// <summary>
    /// 格子主要植物
    /// </summary>
    public BasePlant mainPlant;
    /// <summary>
    /// 格子内可叠种植物
    /// </summary>
    public List<BasePlant> stackablePlants = new();
    /// <summary>
    /// 格子下底座植物
    /// </summary>
    public BaseGroundPlant baseGroundPlant;
    /// <summary>
    /// 低空飞行植物
    /// </summary>
    public BasePlant lowFlyPlant;
    /// <summary>
    /// 高空飞行植物
    /// </summary>
    public BasePlant highFlyPlant;

    /// <summary>
    /// 墓碑
    /// </summary>
    public Tombstone tombstone = null;

    /// <summary>
    /// 箱子
    /// </summary>
    public bool hasCrate;

    /// <summary>
    /// 漂浮物
    /// </summary>
    public GameObject floatObj = null;

    /// <summary>
    /// 梯子
    /// </summary>
    public Ladder ladder = null;

    /// <summary>
    /// 是否覆冰
    /// </summary>
    public bool hasIce;

    /// <summary>
    /// 是否存在弹坑
    /// </summary>
    public bool hasCrater;

    /// <summary>
    /// 矿石
    /// </summary>
    public Ore ore = null;

    /// <summary>
    /// 建筑
    /// </summary>
    public BaseConstruction construction;
}
