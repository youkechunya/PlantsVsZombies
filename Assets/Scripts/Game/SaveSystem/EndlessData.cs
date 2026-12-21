using System;
using System.Collections.Generic;
using UnityEngine;

public class EndlessData
{
    [Serializable]
    public class PlantData
    {
        /// <summary>
        /// 植物名称
        /// </summary>
        public string prefabName;
        /// <summary>
        /// 种植格子
        /// </summary>
        public Vector3Int cellPosition;
        /// <summary>
        /// 当前等级
        /// </summary>
        public int rank;
        /// <summary>
        /// 当前拥有经验值
        /// </summary>
        public int experiment;
        /// <summary>
        /// 当前血量
        /// </summary>
        public int currentHealth;
        /// <summary>
        /// 植物所处状态
        /// </summary>
        public string state;
    }

    [Serializable]
    public class ZombieData
    {
        /// <summary>
        /// 僵尸名称
        /// </summary>
        public string prefabName;
        /// <summary>
        /// 僵尸所在行数
        /// </summary>
        public int row;
        /// <summary>
        /// 僵尸所处位置
        /// </summary>
        public Vector3 position;
        public int rank;
        public int experiment;
        public int currentHealth;
        /// <summary>
        /// 是否被魅惑
        /// </summary>
        public bool bewitched;
        /// <summary>
        /// 僵尸护甲血量
        /// </summary>
        public List<int> armorHps = new();
    }

    [Serializable]
    public class BulletData
    {
        public string prefabName;
        public Vector3 position;
        public float rotation;
        public int row;
        public bool throwable;
        public bool antiAir;
        public bool antiAirAndGround;
        public DamageType damageType;
        public bool needRotate;
        public bool spike;
        public Vector3 startPosition;
        public Vector3 targetPosition;
        public bool track;
        public bool needChangeRow;
        public float changeRowY;
        public float changeRowPosition;
        /// <summary>
        /// 发射者格子（读档时找回 shooter 用）
        /// </summary>
        public Vector3Int shooterCell;
        /// <summary>
        /// 发射者预制体名
        /// </summary>
        public string shooterPrefabName;
    }

    /// <summary>
    /// 存档名称，空则界面显示 存档+编号
    /// </summary>
    public string archiveName;

    /// <summary>
    /// 植物在场数据
    /// </summary>
    public List<PlantData> plantDatas = new();
    /// <summary>
    /// 僵尸在场数据
    /// </summary>
    public List<ZombieData> zombieDatas = new();
    /// <summary>
    /// 场上子弹
    /// </summary>
    public List<BulletData> bulletDatas = new();
    /// <summary>
    /// 选中的卡片
    /// </summary>
    public List<int> selectedCard = new();
    /// <summary>
    /// 选中卡片对应的冷却（与 selectedCard 一一对应）
    /// </summary>
    public List<float> selectedCardCooldown = new();
    /// <summary>
    /// 当前进行到第几波
    /// </summary>
    public int currentWave;
    /// <summary>
    /// 当前完成了多少旗帜
    /// </summary>
    public int currentCompletedFlag;
    /// <summary>
    /// 当前进行到第几轮
    /// </summary>
    public int currentRound;
    /// <summary>
    /// 距离下一波僵尸出现的剩余时间
    /// </summary>
    public float nextWaveRemain;
    /// <summary>
    /// 本轮准许出现的僵尸类型
    /// </summary>
    public List<int> allowedZombieTypes = new();
    /// <summary>
    /// 如果存档点在最后一波，存储强制进入选卡的剩余时间
    /// </summary>
    public float remainForcedEnterSelectedDuration;
    /// <summary>
    /// 道具
    /// </summary>
    public PropType propType;
    /// <summary>
    /// 手推车的冷却
    /// </summary>
    public float wheelBarrowCooldown;
    /// <summary>
    /// 副官
    /// </summary>
    public AdjutantType adjutant;
    /// <summary>
    /// 当前持有阳光数
    /// </summary>
    public int carriedSun;
    /// <summary>
    /// 存档时的难度
    /// </summary>
    public int difficult;
}
