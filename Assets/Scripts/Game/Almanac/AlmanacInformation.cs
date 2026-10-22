using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "NewAlmanacPlant", menuName = "PVZ/AlmanacPlant")]
public class AlmanacInformation : ScriptableObject
{
    [Header("卡片标记")]
    public AlmanacCardType type;
    [Header("草坪图片")]
    public Sprite groundSprite;
    [Header("卡片图片")]
    public Sprite backgroundSprite;
    [Header("对应物体图片")]
    [FormerlySerializedAs("plantImage")]
    public Sprite image;
    [Header("物体价格")]
    [FormerlySerializedAs("plantCost")]
    public int cost;
    [Header("预制体")]
    [FormerlySerializedAs("plant")]
    public GameObject prefab;
    [Header("物体名称")]
    [FormerlySerializedAs("plantName")]
    public string prefabName;
    [Header("描述")]
    [TextArea(3,5)]
    [FormerlySerializedAs("plantDescription")]
    public string objDescription;
    [Header("数据")]
    [TextArea(2, 4)]
    [FormerlySerializedAs("plantData")]
    public string objectData;
    [Header("额外数据")]
    [TextArea(2, 4)]
    [FormerlySerializedAs("plantExtraData")]
    public string objectExtraData;
    [Header("宝开语")]
    [TextArea(5, 8)]
    [FormerlySerializedAs("baokaiLanguage")]
    public string objectPopCapQuote;
}
