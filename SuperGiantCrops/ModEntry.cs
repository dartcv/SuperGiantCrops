using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.GiantCrops;
using StardewValley.TerrainFeatures;

namespace SuperGiantCrops;

public sealed class ModEntry : Mod
{
    internal const string ModId = "Mingx.SuperGiantCrops";
    internal const string GiantCropsAssetName = "Data/GiantCrops";

    internal static ModConfig Config { get; private set; } = new();

    private (string AssetName, string RelativePath)[] _spriteAssets = Array.Empty<(string, string)>();

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();
        if (Config.Normalize())
        {
            this.Monitor.Log(helper.Translation.Get("config.normalized"), LogLevel.Warn);
            helper.WriteConfig(Config);
        }

        _spriteAssets = SuperGiantCropRegistry.Definitions
            .Select(definition => (
                SuperGiantCropRegistry.GetSpriteAssetName(definition),
                SuperGiantCropRegistry.GetSpritePath(definition)))
            .ToArray();

        helper.Events.Content.AssetRequested += this.OnAssetRequested;
        helper.ConsoleCommands.Add("sgc", "SuperGiantCrops 控制台命令：sgc <info|reload|spawn <crop>>", this.OnCommand);

        this.Monitor.Log(
            helper.Translation.Get("mod.loaded", new
            {
                chance = FormatChance(Config.SpawnChance),
                minDrops = Config.MinDrops,
                maxDrops = Config.MaxDrops,
                health = Config.Health
            }),
            LogLevel.Info);
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.Name.IsEquivalentTo(GiantCropsAssetName))
        {
            e.Edit(
                asset =>
                {
                    IDictionary<string, GiantCropData> data = asset.AsDictionary<string, GiantCropData>().Data;
                    SuperGiantCropRegistry.Apply(data, Config);
                },
                AssetEditPriority.Late);
            return;
        }

        foreach ((string assetName, string relativePath) in _spriteAssets)
        {
            if (e.NameWithoutLocale.IsEquivalentTo(assetName))
            {
                e.LoadFromModFile<Texture2D>(relativePath, AssetLoadPriority.Exclusive);
                return;
            }
        }
    }

    private void OnCommand(string command, string[] args)
    {
        if (args.Length == 0 || args[0].Equals("info", StringComparison.OrdinalIgnoreCase))
        {
            this.PrintInfo();
            return;
        }

        switch (args[0].ToLowerInvariant())
        {
            case "reload":
                this.ReloadConfig();
                break;

            case "spawn":
                this.SpawnSuperGiantCrop(args);
                break;

            default:
                this.Monitor.Log(
                    this.Helper.Translation.Get("command.unknown", new
                    {
                        arg = args[0],
                        usage = this.Helper.Translation.Get("command.usage")
                    }),
                    LogLevel.Warn);
                break;
        }
    }

    private void PrintInfo()
    {
        this.Monitor.Log(
            this.Helper.Translation.Get("command.info", new
            {
                version = this.ModManifest.Version,
                chance = FormatChance(Config.SpawnChance),
                minDrops = Config.MinDrops,
                maxDrops = Config.MaxDrops,
                bonus = Config.BonusQualityDrops
                    ? $"{Config.BonusMinDrops}-{Config.BonusMaxDrops}"
                    : this.Helper.Translation.Get("common.disabled"),
                health = Config.Health
            }),
            LogLevel.Info);
    }

    private void ReloadConfig()
    {
        Config = this.Helper.ReadConfig<ModConfig>();
        if (Config.Normalize())
        {
            this.Helper.WriteConfig(Config);
        }

        this.Helper.GameContent.InvalidateCache(GiantCropsAssetName);

        this.Monitor.Log(
            this.Helper.Translation.Get("command.reload.done", new
            {
                chance = FormatChance(Config.SpawnChance),
                minDrops = Config.MinDrops,
                maxDrops = Config.MaxDrops,
                health = Config.Health
            }),
            LogLevel.Info);
    }

    private void SpawnSuperGiantCrop(string[] args)
    {
        if (!Context.IsWorldReady || Game1.currentLocation is null || Game1.player is null)
        {
            this.Monitor.Log(this.Helper.Translation.Get("command.spawn.not_in_world"), LogLevel.Warn);
            return;
        }

        if (!Context.IsMainPlayer)
        {
            this.Monitor.Log(this.Helper.Translation.Get("command.spawn.host_only"), LogLevel.Warn);
            return;
        }

        if (args.Length < 2)
        {
            this.Monitor.Log(this.Helper.Translation.Get("command.spawn.usage"), LogLevel.Warn);
            return;
        }

        string cropName = args[1];
        SuperGiantCropDefinition? definition = SuperGiantCropRegistry.Definitions.FirstOrDefault(definition =>
            definition.SpriteKey.Equals(cropName, StringComparison.OrdinalIgnoreCase)
            || definition.VanillaId.Equals(cropName, StringComparison.OrdinalIgnoreCase)
            || definition.SuperId.Equals(cropName, StringComparison.OrdinalIgnoreCase)
            || definition.ItemId.Equals(cropName, StringComparison.OrdinalIgnoreCase));

        if (definition is null)
        {
            this.Monitor.Log(
                this.Helper.Translation.Get("command.spawn.unknown_crop", new { crop = cropName }),
                LogLevel.Warn);
            return;
        }

        GameLocation location = Game1.currentLocation;
        Vector2 tile = Game1.player.Tile + new Vector2(-2, -6);
        Vector2 farCorner = tile + new Vector2(SuperGiantCropRegistry.GridSize - 1, SuperGiantCropRegistry.GridSize - 1);
        if (!location.isTileOnMap(tile) || !location.isTileOnMap(farCorner))
        {
            this.Monitor.Log(this.Helper.Translation.Get("command.spawn.no_room"), LogLevel.Warn);
            return;
        }

        location.resourceClumps.Add(new GiantCrop(definition.SuperId, tile));

        this.Monitor.Log(
            this.Helper.Translation.Get("command.spawn.done", new
            {
                crop = definition.SpriteKey,
                health = Config.Health
            }),
            LogLevel.Info);
    }

    private static string FormatChance(float chance)
    {
        return (chance * 100f).ToString("0.####", CultureInfo.InvariantCulture);
    }
}
