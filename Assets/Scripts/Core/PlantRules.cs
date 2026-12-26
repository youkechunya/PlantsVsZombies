using System.Collections.Generic;

public static class PlantRules
{
    /// <summary>
    /// 对于植物指挥官不需要贡献点的植物
    /// </summary>
    public static readonly HashSet<PlantType> noContributeNeeded = new()
    {
        PlantType.LilyPad,
        PlantType.Pumpkin,
        PlantType.CoffeeBean,
        PlantType.GatlingPea,
        PlantType.TwinSunFlower,
        PlantType.GloomShroom,
        PlantType.Cattail,
        PlantType.WinterMelonpult,
        PlantType.GoldMagnet,
        PlantType.SpikeRock,
        PlantType.CobCannon,
    };

    /// <summary>
    /// 对于植物指挥官的最高优先级保留植物
    /// </summary>
    public static readonly HashSet<PlantType> topPriorityKeepPlant = new()
    {
        PlantType.PeaShooter,
        PlantType.SnowPeaShooter,
        PlantType.Chomper,
        PlantType.Repeater,
        PlantType.PuffShroom,
        PlantType.FumeShroom,
        PlantType.ScaredyShroom,
        PlantType.ThreePeater,
        PlantType.Caltrop,
        PlantType.SplitPea,
        PlantType.SeaShroom,
        PlantType.Cactus,
        PlantType.Starfruit,
        PlantType.Pumpkin,
        PlantType.Cabbagepult,
        PlantType.Cornpult,
        PlantType.CoffeeBean,
        PlantType.Melonpult,

        PlantType.LilyPad,
        PlantType.Pot,

        PlantType.GatlingPea,
        PlantType.TwinSunFlower,
        PlantType.GloomShroom,
        PlantType.Cattail,
        PlantType.WinterMelonpult,
        PlantType.GoldMagnet,
        PlantType.SpikeRock,
        PlantType.CobCannon,
        PlantType.Imitater,
    };

    /// <summary>
    /// 不可被手推车移走的植物
    /// </summary>
    public static readonly HashSet<PlantType> unPickablePlant = new()
    {
        PlantType.GraveBuster,
        PlantType.LilyPad,
        PlantType.TangleKelp,
        PlantType.SeaShroom,
        PlantType.Blover,
        PlantType.CoffeeBean,
    };

    /// <summary>
    /// 不可种植在睡莲上的植物
    /// </summary>
    public static readonly HashSet<PlantType> cannotPlaceOnLilyPad = new()
    {
        PlantType.PotatoMine,
        PlantType.GraveBuster,
        PlantType.LilyPad,
        PlantType.TangleKelp,
        PlantType.Caltrop,
        PlantType.SeaShroom,
        PlantType.Pot,
        PlantType.SpikeRock,
    };

    /// <summary>
    /// 不可种植在花盆上的植物
    /// </summary>
    public static readonly HashSet<PlantType> cannotPlaceOnPot = new()
    {
        PlantType.GraveBuster,
        PlantType.LilyPad,
        PlantType.TangleKelp,
        PlantType.Caltrop,
        PlantType.SeaShroom,
        PlantType.Pot,
        PlantType.SpikeRock,
    };

    /// <summary>
    /// 无法附着到底盘植物上的植物
    /// </summary>
    public static readonly HashSet<PlantType> cannotAttachToBaseGroundPlant = new()
    {
        PlantType.Pumpkin,
        PlantType.CoffeeBean,
    };

    /// <summary>
    /// 水生植物
    /// </summary>
    public static readonly HashSet<PlantType> aquaticPlant = new()
    {
        PlantType.LilyPad,
        PlantType.TangleKelp,
        PlantType.SeaShroom,
    };

    /// <summary>
    /// 两栖植物
    /// </summary>
    public static readonly HashSet<PlantType> amphibiousPlant = new()
    {
        PlantType.Cattail,
    };

    /// <summary>
    /// 可进行一次叠种的植物
    /// 既在同一格可以有多个植物但不能重复种植
    /// </summary>
    public static readonly HashSet<PlantType> stackablePlant = new()
    {
        PlantType.Pumpkin,
        PlantType.CoffeeBean,
    };

    /// <summary>
    /// 需要植物为底座的植物
    /// </summary>
    public static readonly HashSet<PlantType> baseRequiredPlant = new()
    {
        PlantType.GatlingPea,
        PlantType.TwinSunFlower,
        PlantType.GloomShroom,
        PlantType.Cattail,
        PlantType.WinterMelonpult,
        PlantType.GoldMagnet,
        PlantType.SpikeRock,
        PlantType.CobCannon,
    };

    /// <summary>
    /// 底盘植物
    /// </summary>
    public static readonly HashSet<PlantType> groundPlant = new()
    {
        PlantType.LilyPad,
        PlantType.Pot,
    };

    /// <summary>
    /// 处于低空飞行的植物
    /// </summary>
    public static readonly HashSet<PlantType> lowFlyPlant = new()
    {
    };

    /// <summary>
    /// 处于高空飞行的植物
    /// </summary>
    public static readonly HashSet<PlantType> highFlyPlant = new()
    {

    };

    /// <summary>
    /// 不占格子的植物
    /// </summary>
    public static readonly HashSet<PlantType> unTakeUpASlotPlant = new()
    {
        PlantType.Imitater,
    };

    /// <summary>
    /// 限制种植数的植物
    /// </summary>
    public static readonly Dictionary<PlantType, int> limitExistPlant = new()
    {
        [PlantType.GatlingPea] = 1,
        [PlantType.TwinSunFlower] = 1,
        [PlantType.GloomShroom] = 1,
        [PlantType.Cattail] = 1,
        [PlantType.WinterMelonpult] = 1,
        [PlantType.GoldMagnet] = 1,
        [PlantType.SpikeRock] = 1,
        [PlantType.CobCannon] = 1,
    };

    /// <summary>
    /// 生产型植物
    /// </summary>
    public static readonly HashSet<PlantType> producePlant = new()
    {
        PlantType.SunFlower,
        PlantType.SunShroom,
        PlantType.TwinSunFlower,
        PlantType.Marigold,
    };

    /// <summary>
    /// 后置位攻击型植物
    /// </summary>
    public static readonly HashSet<PlantType> rearAttackablePlant = new()
    {
        PlantType.PeaShooter,
        PlantType.SnowPeaShooter,
        PlantType.Repeater,
        PlantType.FumeShroom,
        PlantType.ScaredyShroom,
        PlantType.ThreePeater,
        PlantType.SplitPea,
        PlantType.Cactus,
        PlantType.Starfruit,
        PlantType.Cabbagepult,
        PlantType.Cornpult,
        PlantType.Melonpult,
        PlantType.GatlingPea,
        PlantType.Cattail,
        PlantType.WinterMelonpult,
        PlantType.CobCannon,
    };

    /// <summary>
    /// 前置位攻击型植物
    /// </summary>
    public static readonly HashSet<PlantType> frontAttackablePlant = new()
    {
        PlantType.Chomper,
        PlantType.PuffShroom,
        PlantType.FumeShroom,
        PlantType.Caltrop,
        PlantType.SeaShroom,
        PlantType.Starfruit,
        PlantType.GloomShroom,
        PlantType.SpikeRock,
    };

    /// <summary>
    /// 防御型植物
    /// </summary>
    public static readonly HashSet<PlantType> defencePlant = new()
    {
        PlantType.WallNut,
        PlantType.TallNut,
        PlantType.Pumpkin,
    };

    /// <summary>
    /// 灰烬植物
    /// </summary>
    public static readonly HashSet<PlantType> cherryPlant = new()
    {
        PlantType.CherryBomb,
        PlantType.DoomShroom,
        PlantType.Jalapeno,
    };

    /// <summary>
    /// 辅助型植物
    /// </summary>
    public static readonly HashSet<PlantType> assistPlant = new()
    {
        PlantType.GraveBuster,
        PlantType.HypnoShroom,
        PlantType.IceShroom,
        PlantType.TorchWood,
        PlantType.Plantern,
        PlantType.Blover,
        PlantType.Pumpkin,
        PlantType.MagnetShroom,
        PlantType.CoffeeBean,
        PlantType.Garlic,
        PlantType.UmbrellaLeaf,
        PlantType.Marigold,
        PlantType.GoldMagnet,
        PlantType.Imitater,
    };

    /// <summary>
    /// 适用坚果包扎术的植物
    /// </summary>
    public static readonly HashSet<PlantType> repairablePlant = new()
    {
        PlantType.WallNut,
        PlantType.TallNut,
        PlantType.Pumpkin,
    };
}
