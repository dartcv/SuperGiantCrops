namespace SuperGiantCrops;

/// <summary>玩家可在 config.json 中修改的设置。</summary>
public sealed class ModConfig
{
    /// <summary>每块 5x5 作物田每晚长成超级巨大作物的概率（0 到 1）。0.0025 = 0.25%，原版 3x3 巨大作物为 0.01 = 1%。</summary>
    public float SpawnChance { get; set; } = 0.0025f;

    /// <summary>破坏超级巨大作物时掉落的基础作物数量下限。</summary>
    public int MinDrops { get; set; } = 40;

    /// <summary>破坏超级巨大作物时掉落的基础作物数量上限。</summary>
    public int MaxDrops { get; set; } = 60;

    /// <summary>超级巨大作物的生命值。每点生命大约需要一次斧头挥砍（受斧头等级影响）。</summary>
    public int Health { get; set; } = 6;

    /// <summary>是否额外掉落一批金质作物。</summary>
    public bool BonusQualityDrops { get; set; } = true;

    /// <summary>额外金质作物的数量下限。</summary>
    public int BonusMinDrops { get; set; } = 3;

    /// <summary>额外金质作物的数量上限。</summary>
    public int BonusMaxDrops { get; set; } = 5;

    /// <summary>把配置值修正到合理范围内，返回是否做过修改。</summary>
    public bool Normalize()
    {
        bool changed = false;

        if (float.IsNaN(SpawnChance) || SpawnChance < 0f)
        {
            SpawnChance = 0f;
            changed = true;
        }
        else if (SpawnChance > 1f)
        {
            SpawnChance = 1f;
            changed = true;
        }

        changed |= NormalizeInt(MinDrops, 1, 999, value => MinDrops = value);
        changed |= NormalizeInt(MaxDrops, 1, 999, value => MaxDrops = value);
        if (MaxDrops < MinDrops)
        {
            MaxDrops = MinDrops;
            changed = true;
        }

        changed |= NormalizeInt(Health, 1, 999, value => Health = value);

        changed |= NormalizeInt(BonusMinDrops, 1, 999, value => BonusMinDrops = value);
        changed |= NormalizeInt(BonusMaxDrops, 1, 999, value => BonusMaxDrops = value);
        if (BonusMaxDrops < BonusMinDrops)
        {
            BonusMaxDrops = BonusMinDrops;
            changed = true;
        }

        return changed;
    }

    private static bool NormalizeInt(int value, int min, int max, Action<int> setter)
    {
        int clamped = Math.Clamp(value, min, max);
        if (clamped == value)
        {
            return false;
        }

        setter(clamped);
        return true;
    }
}
