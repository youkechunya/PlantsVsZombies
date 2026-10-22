using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterConfig", menuName = "PVZ/CharacterConfig")]
public class CharacterConfig : ScriptableObject
{
    [Header("基础血量")]
    public int maxHealth = 300;
    [Header("是否为史诗单位")]
    public bool epicUnit = false;
    [Header("单位价值")]
    public int unitValue;


    [Header("僵尸特有字段")]
    public bool hasCriticalHealth;
}
