using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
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
    [ContextMenu("同步造价")]
    private void SyncCost()
    {
        if (prefab.TryGetComponent(out BaseCharacter character))
            cost = character.characterConfig.unitValue;
    }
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
}
