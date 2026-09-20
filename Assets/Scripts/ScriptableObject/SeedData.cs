using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "NewSeedConfig", menuName = "PVZ/SeedData")]
public class SeedData : ScriptableObject
{
    [Header("背景图片")]
    public Sprite background;
    [Header("背景颜色")]
    public Color color;
    [Header("实体名称")]
    [FormerlySerializedAs("plantName")]
    public string objectName;
    [Header("图片")]
    public Sprite icon;
    [Header("预制体")]
    [FormerlySerializedAs("plant")]
    public GameObject prefab;
    [Header("造价")]
    public int cost;
    [Header("冷却时长")]
    public float cooldown;
    [Header("卡片类型")]
    public PlantCategory objectType;

    [Space(10)]
    [Header("卡片ID")]
    public int id;
    [Header("卡片描述")]
    public string description;

    [Header("解锁所需科技")]
    public List<TechnologyType> requiredTechnology;
}
