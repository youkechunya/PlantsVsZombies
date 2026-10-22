using System;

[Flags]
public enum PlantType
{
    None = 0,
    Gravebuster = 1 << 0,               // 墓碑吞
    LilyPad = 1 << 1,                   // 睡莲
    Aquatic = 1 << 2,                   // 水生
    CannotPlaceOnLilyPad = 1 << 3,      // 不可种植于睡莲
    Stackable = 1 << 4,                 // 叠种植物
    IsBase = 1 << 5,                    // 基底植物
    BaseRequired = 1 << 6,              // 需要底座的
    Caltrop = 1 << 7,                   // 地刺
    Pot = 1 << 8,                       // 花盆
    CoffeeBean = 1 << 9,                // 咖啡豆
    CannotPlaceOnPot = 1 << 10,         // 不可种植于花盆
    LowFly = 1 << 11,                   // 低空飞行
    HighFly = 1 << 12,                  // 高空飞行
}
