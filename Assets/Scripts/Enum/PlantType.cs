using System;

[Flags]
public enum PlantType
{
    None = 0,
    Gravebuster = 1 << 0,               // 1
    LilyPad = 1 << 1,                   // 2
    Aquatic = 1 << 2,                   // 4
    CannotPlaceOnLilyPad = 1 << 3,      // 8
    Stackable = 1 << 4,                 // 16
    IsBase = 1 << 5,                    // 32
    BaseRequired = 1 << 6,              // 64
    Caltrop = 1 << 7,                   // 128
    Pot = 1 << 8,                       // 256
    CoffeeBean = 1 << 9,               // 512
    CannotPlaceOnPot = 1 << 10          // 1024
}
