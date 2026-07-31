using System;

[Flags]
public enum PlantType
{
    None = 0,
    Normal = 1 << 0,                    // 1
    Gravebuster = 1 << 1,               // 2
    LilyPad = 1 << 2,                   // 4
    Aquatic = 1 << 3,                   // 8
    CannotPlaceOnLilyPad = 1 << 4,      // 16
    Stackable = 1 << 5,                 // 32
    IsBase = 1 << 6,                    // 64
    BaseRequired = 1 << 7,              // 128
    Caltrop = 1 << 8,                   // 256
    Pot = 1 << 9,                       // 512
    CoffeeBean = 1 << 10,               // 1024
    CannotPlaceOnPot = 1 << 11          // 2048
}
