using Microsoft.Xna.Framework;
using StardewValley.GameData.GiantCrops;

namespace SuperGiantCrops;

/// <summary>一种可长成超级巨大作物的作物。</summary>
/// <param name="VanillaId">原版 Data/GiantCrops 中的条目 ID。</param>
/// <param name="SuperId">本模组添加的超级巨大作物条目 ID。</param>
/// <param name="ItemId">作物收获物的限定物品 ID。</param>
/// <param name="SpriteKey">贴图文件名（不含扩展名）。</param>
internal sealed record SuperGiantCropDefinition(string VanillaId, string SuperId, string ItemId, string SpriteKey);

/// <summary>负责生成与修改 Data/GiantCrops 的条目。</summary>
internal static class SuperGiantCropRegistry
{
    /// <summary>超级巨大作物占用的边长（格）。</summary>
    public const int GridSize = 5;

    /// <summary>超级巨大作物贴图的资产名前缀。</summary>
    public const string SpriteAssetPrefix = "Mods/Mingx.SuperGiantCrops/Crops/";

    /// <summary>原版 1.6 中所有可长成巨大作物的作物。</summary>
    public static readonly SuperGiantCropDefinition[] Definitions =
    {
        new("Cauliflower", "SuperGiantCrops_Cauliflower", "(O)190", "Cauliflower"),
        new("Melon", "SuperGiantCrops_Melon", "(O)254", "Melon"),
        new("Pumpkin", "SuperGiantCrops_Pumpkin", "(O)276", "Pumpkin"),
        new("Powdermelon", "SuperGiantCrops_Powdermelon", "(O)Powdermelon", "Powdermelon"),
        new("QiFruit", "SuperGiantCrops_QiFruit", "(O)889", "QiFruit")
    };

    /// <summary>获取某种超级巨大作物的贴图资产名。</summary>
    public static string GetSpriteAssetName(SuperGiantCropDefinition definition)
    {
        return SpriteAssetPrefix + definition.SpriteKey;
    }

    /// <summary>获取某种超级巨大作物的贴图文件相对路径。</summary>
    public static string GetSpritePath(SuperGiantCropDefinition definition)
    {
        return $"assets/sprites/{definition.SpriteKey}.png";
    }

    /// <summary>创建一种超级巨大作物的 Data/GiantCrops 数据。</summary>
    public static GiantCropData CreateData(SuperGiantCropDefinition definition, ModConfig config)
    {
        var harvestItems = new List<GiantCropHarvestItemData>
        {
            new()
            {
                Id = "MainCrop",
                ItemId = definition.ItemId,
                MinStack = config.MinDrops,
                MaxStack = config.MaxDrops,
                Quality = -1,
                Chance = 1f,
                ScaledMinStackWhenShaving = 2,
                ScaledMaxStackWhenShaving = 3
            }
        };

        if (config.BonusQualityDrops)
        {
            harvestItems.Add(new GiantCropHarvestItemData
            {
                Id = "GoldQualityBonus",
                ItemId = definition.ItemId,
                MinStack = config.BonusMinDrops,
                MaxStack = config.BonusMaxDrops,
                Quality = 2, // 金质
                Chance = 1f,
                ForShavingEnchantment = false
            });
        }

        return new GiantCropData
        {
            FromItemId = definition.ItemId,
            HarvestItems = harvestItems,
            Texture = GetSpriteAssetName(definition),
            TexturePosition = Point.Zero,
            TileSize = new Point(GridSize, GridSize),
            Health = config.Health,
            Chance = config.SpawnChance,
            Condition = null
        };
    }

    /// <summary>把超级巨大作物条目追加到 Data/GiantCrops，不改动原版 3x3 巨大作物条目。</summary>
    public static void Apply(IDictionary<string, GiantCropData> data, ModConfig config)
    {
        // 原版 3x3 巨大作物条目保持原样，与超级巨大作物并存。
        // 对于同一作物，游戏会按 Data/GiantCrops 的顺序依次判定：
        // 先判定原版 3x3（1%），未触发时再判定超级 5x5（默认 0.25%）。
        foreach (SuperGiantCropDefinition definition in Definitions)
        {
            data[definition.SuperId] = CreateData(definition, config);
        }
    }
}
