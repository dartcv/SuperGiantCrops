# SuperGiantCrops

星露谷物语 1.6 模组：在原版 **3x3 巨大作物**之外，新增更稀有、掉落更多的 **5x5 超级巨大作物（SuperGiantCrops）**，两种巨大作物同时存在、都可以自然生成。

![SuperGiantCrops 预览](docs/preview.png)

## 特性

- **3x3 与 5x5 并存**：原版 `Data/GiantCrops` 的 5 个条目完全保留、不做修改；原版 3x3 巨大作物继续按原规则生成。
- **新增 5x5 超级巨大作物**：5x5 范围内种满同一种成熟作物时，每晚有机会长成一株超级巨大作物。
- **生成概率更低**：超级巨大作物默认每块 5x5 候选田每晚 **0.25%**（`0.0025`）；原版 3x3 巨大作物仍为 1%（`0.01`）。
- **掉落物更多**：超级巨大作物默认掉落 **40–60 个普通作物 + 3–5 个金质作物**，合计 43–65 个（原版 15–21 个）。
- **更耐砍**：超级巨大作物默认 6 点生命值（原版 3 点）。普通斧头 6 下、钢/金斧头 3 下、铱斧头 2 下。
- **支持全部 5 种原版可巨大化作物**：花椰菜、甜瓜、南瓜、霜瓜、齐果（Qi Fruit）。
- **全新 5x5 像素贴图**：为 5 种超级巨大作物分别制作了 80×96 的 5x5 贴图。
- **可配置**：通过 `config.json` 调整超级巨大作物的概率、掉落数量、生命值、是否追加金质掉落。
- **控制台命令**：`sgc info` / `sgc reload` / `sgc spawn <作物>`。

## 运行环境与安装

当前机器上已配置并安装完成：

| 项目 | 版本 / 路径 |
| --- | --- |
| 模组名 | **SuperGiantCrops** |
| 游戏 | Stardew Valley 1.6.15（Windows Steam） |
| SMAPI | 4.5.2（模组要求最低 4.0.0） |
| 游戏目录 | `C:\Program Files (x86)\Steam\steamapps\common\Stardew Valley` |
| 模组安装位置 | `...\Stardew Valley\Mods\SuperGiantCrops\` |
| 发布压缩包 | `SuperGiantCrops/SuperGiantCrops/bin/Release/net6.0/SuperGiantCrops 1.0.0.zip`（另已复制到 `dist/`） |

启动方式：在 Steam 中运行游戏（如果 SMAPI 已设为启动项），或直接运行游戏目录下的 `StardewModdingAPI.exe`。SMAPI 日志出现 `SuperGiantCrops` 的加载信息即表示模组生效。

手动安装：把 `dist/SuperGiantCrops 1.0.0.zip` 解压到 `Stardew Valley/Mods/`，确保路径为 `Mods/SuperGiantCrops/manifest.json`。

> 之前用过的 `Mods/超级巨大作物` 和 `Mods/Super Giant Crops` 文件夹及对应压缩包均已删除，避免同一个 UniqueID 重复加载。模组的 UniqueID 仍为 `Mingx.SuperGiantCrops`。

## 玩法说明

### 两种巨大作物如何并存

游戏在 `Crop.TryGrowGiantCrop` 中会按 `Data/GiantCrops` 的顺序依次检查同一作物的条目。本模组只追加 `SuperGiantCrops_*` 条目，因此判定顺序是：

1. **原版 3x3 巨大作物**（条目在前）：需要 3x3 同种作物，每晚每块候选田 1% 概率；
2. **5x5 超级巨大作物**（条目在后）：如果原版 3x3 没有触发，再检查 5x5 网格，默认 0.25% 概率。

实际效果：

- 只种 3x3 或更小的田块：只会生成原版 3x3 巨大作物。
- 种 5x5 或更大的田块：两种都可能生成；同一块 5x5 田每晚有 1% 概率先变成原版 3x3 巨大作物，若没触发，再以 0.25% 概率变成 5x5 超级巨大作物。
- 原版 3x3 的贴图、生命值（3）、掉落（15–21，齐果 20–26）和齐果特殊订单逻辑全部保持原样。

### 生成条件

1. 地点必须是农场，或地图属性带有 `AllowGiantCrops` 的地点（与原版巨大作物规则一致）。
2. 超级巨大作物需要 5x5 共 25 格都种着同一种可巨大化的作物（花椰菜 / 甜瓜 / 南瓜 / 霜瓜 / 齐果）。
3. 作物必须已经成熟；并且在每天结束时，这 5x5 耕地需要处于已浇水状态（洒水器或水壶浇水均可）。这是原版规则：未浇水的成熟作物会跳过当天的巨大作物判定。
4. 每晚每块可能的 5x5 候选田独立判定一次，默认概率 `0.0025`（0.25%）。

> 5x5 候选田数量 = `(田块宽度 - 4) × (田块高度 - 4)`。例如 10×10 的田有 36 块候选田，每晚约 8.6% 概率出现一株超级巨大作物；15×15 的田有 121 块候选田，每晚约 26%。想让超级巨大作物更稀有，可以把 `SpawnChance` 调低，例如 `0.001`（0.1%）。

### 收获

- 用任意斧头砍击超级巨大作物占据的任意一格。
- 生命值降到 0 后掉落：
  - 40–60 个普通品质的对应作物；
  - 3–5 个金质对应作物（`BonusQualityDrops` 为 `true` 时）。
- “剃须（Shaving）”附魔每次砍击会额外削出少量作物（基础斧头 2–3 个，随斧头威力提高），金质奖励只在彻底砍倒时掉落。
- 超级齐果会直接掉落齐果；原版 3x3 齐果巨大作物的特殊订单/神秘盒逻辑不受影响。

### 旧存档兼容

- 原版 `Data/GiantCrops` 的 5 个条目保持原样，旧存档里已存在的 3x3 巨大作物继续正常显示、碰撞和收获。
- 新长出的 5x5 超级巨大作物使用独立的 `SuperGiantCrops_*` 条目，不会与原版 3x3 实例混淆。
- 两种巨大作物可以在同一个存档、同一片农田里同时存在。

## 配置 `config.json`

首次启动后，SMAPI 会在 `Mods/SuperGiantCrops/config.json` 自动生成配置文件；当前已安装的目录里也预先放好了一份默认配置：

```json
{
  "SpawnChance": 0.0025,
  "MinDrops": 40,
  "MaxDrops": 60,
  "Health": 6,
  "BonusQualityDrops": true,
  "BonusMinDrops": 3,
  "BonusMaxDrops": 5
}
```

| 字段 | 默认值 | 说明 |
| --- | --- | --- |
| `SpawnChance` | `0.0025` | 超级巨大作物每块 5x5 候选田每晚的生成概率，范围 `0`–`1`。`0.0025` = 0.25%，`0.01` = 1%，`0` = 永不生成。**注意不是填百分数 0.25。** 不影响原版 3x3 的 1%。 |
| `MinDrops` | `40` | 基础掉落数量下限（1–999）。 |
| `MaxDrops` | `60` | 基础掉落数量上限（1–999，且不小于 `MinDrops`）。 |
| `Health` | `6` | 超级巨大作物生命值（1–999）。原版为 3。 |
| `BonusQualityDrops` | `true` | 是否追加金质作物掉落。 |
| `BonusMinDrops` | `3` | 金质掉落数量下限。 |
| `BonusMaxDrops` | `5` | 金质掉落数量上限。 |

- 无效数值会在启动时自动修正到合法范围并写回配置。
- 修改配置后，可在 SMAPI 控制台输入 `sgc reload` 重新加载，无需重启游戏；也可以直接重启游戏。
- 多人游戏中，所有玩家都需要安装本模组并使用相同的配置。

## 控制台命令

在 SMAPI 控制台输入：

| 命令 | 作用 |
| --- | --- |
| `sgc` 或 `sgc info` | 查看当前概率、掉落、生命值和配置状态。 |
| `sgc reload` | 重新读取 `config.json` 并刷新 `Data/GiantCrops`。 |
| `sgc spawn <crop>` | 仅主机/单人可用。在玩家上方直接生成一株 5x5 超级巨大作物，用于测试或演示。`<crop>` 可为 `cauliflower`、`melon`、`pumpkin`、`powdermelon`、`qifruit`。 |

示例：`sgc spawn pumpkin`。

## 兼容性说明

- 适用于 Stardew Valley 1.6.15 + SMAPI 4.5.2；使用了 1.6 原生的可变尺寸 `Data/GiantCrops` 机制（`TileSize`），没有使用 Harmony 补丁。
- 多人游戏：联机双方都必须安装本模组；`sgc spawn` 只有主机可用。
- 卸载模组前，建议先收获存档里已经生成的超级巨大作物，避免移除后这些自定义条目无法正常显示。
- 其他修改 `Data/GiantCrops` 的模组：本模组在 `AssetEditPriority.Late` **只追加** `SuperGiantCrops_*` 条目，不改动原版 5 个条目。如果别的模组也追加同种作物的条目，判定顺序由最终字典顺序决定。
- 目前未集成 Generic Mod Config Menu（GMCM）；请直接编辑 `config.json` 或使用 `sgc reload`。

## 从源码构建

开发环境（本机 WSL）：

- .NET SDK 11.0.101，安装在 `/root/.dotnet`（目标框架 `net6.0`，用于兼容 SMAPI 4.x / 游戏 .NET 6 运行时）。
- NuGet 包 `Pathoschild.Stardew.ModBuildConfig` 4.4.0，自动处理游戏程序集引用、部署到 `Mods/SuperGiantCrops/` 以及生成发布压缩包。
- 游戏程序集引用自 Windows Steam 安装目录；`SuperGiantCrops.csproj` 在 WSL 路径存在时会自动设置 `GamePath`，Windows 上则由 ModBuildConfig 自动检测。

```bash
./build.sh
```

或者手动执行：

```bash
export DOTNET_ROOT=/root/.dotnet
export PATH=/root/.dotnet:$PATH

cd SuperGiantCrops/SuperGiantCrops
dotnet build -c Release
```

构建产物：

- `bin/Release/net6.0/SuperGiantCrops.dll`
- `bin/Release/net6.0/SuperGiantCrops 1.0.0.zip`
- 自动部署到 `Stardew Valley/Mods/SuperGiantCrops/`

如果游戏安装在非默认位置，可以在命令中指定：

```bash
dotnet build -c Release -p:GamePath="/你的/Stardew Valley 路径"
```

### 项目结构

```
SuperGiantCrops/
├── README.md
├── build.sh                     # 一键构建、部署并更新 dist 压缩包
├── docs/preview.png
├── dist/SuperGiantCrops 1.0.0.zip
├── tools/                       # 贴图生成脚本（可选，仅用于复现素材）
└── SuperGiantCrops/
    ├── SuperGiantCrops.csproj
    ├── manifest.json            # Name: "SuperGiantCrops"
    ├── ModEntry.cs              # 入口、资产请求、控制台命令
    ├── ModConfig.cs             # 配置与校验
    ├── SuperGiantCropRegistry.cs# Data/GiantCrops 超级巨大作物条目生成
    ├── assets/sprites/*.png     # 5 张 80x96 的 5x5 贴图
    └── i18n/{default,zh}.json   # 英文 / 中文文本
```

## 验证情况

- `dotnet build -c Release`：成功，0 警告、0 错误。
- 使用游戏 1.6.15 的真实 `Content/Data/GiantCrops.xnb` 加载原版数据并调用模组的数据生成逻辑，逐项验证：
  - 合并后共 10 个条目：5 个原版 + 5 个 `SuperGiantCrops_*`；
  - 原版 5 个条目完全未改动：`Chance = 0.01`、`TileSize = 3x3`、`Health = 3`、贴图与掉落保持原样，因此原版 3x3 巨大作物继续正常生成；
  - 新增 5 个 `SuperGiantCrops_*` 条目：`TileSize = 5x5`、`Chance = 0.0025`、`Health = 6`、掉落 40–60 + 3–5 金质；
  - 字典顺序为原版 5 个条目在前、超级条目在后，两种巨大作物都会被游戏判定；
  - 配置修改与越界修正逻辑正常；
  - 5 张贴图均为 80×96 RGBA，匹配游戏绘制 5x5 巨大作物所需的 `16×5 × 16×(5+1)` 像素区域；
  - 直接调用游戏 1.6.15 的 `GiantCrop` 类实例化超级巨大作物，确认 `width = height = 5`、`health = 6`、碰撞箱为 `320×320` 像素（5×5 格）；
  - 对 5 种超级巨大作物分别调用游戏原生的 `GiantCrop.TryGetDrop` 300 次：基础掉落稳定在 40–60 个普通品质，额外掉落稳定在 3–5 个金质，剃须附魔只触发基础掉落；
  - 直接调用游戏 1.6.15 的 `Crop.TryGrowGiantCrop`（`checkPreconditions = true`，在 `Farm` 实例上）模拟自然生成：5×5 南瓜田在原版 3×3 判定成功时生成 3×3 `Pumpkin`（剩余 16 株作物）；原版判定失败、超级判定成功时生成 5×5 `SuperGiantCrops_Pumpkin` 并清除全部 25 株作物；两者都失败时不生成；4×5 田块只能触发原版 3×3；花椰菜、甜瓜、霜瓜、齐果的 5×5 田块均能触发对应超级巨大作物；
  - 100,000 次候选夜概率模拟：原版 3×3 命中约 0.98%，超级 5×5 命中约 0.23%（理论值 0.99% × 0.25% ≈ 0.2475%），两种都会自然出现。
- 发布 zip 内容与部署目录已核对，包含 DLL、manifest、i18n 和全部贴图；`Mods` 下只保留 `SuperGiantCrops` 一个本模组文件夹。

> 说明：本环境为 WSL，无法实际启动 Windows 游戏窗口做按键交互测试；以上验证覆盖编译、真实原版数据合并、配置逻辑和资源完整性。若游戏内出现异常，请查看 `%APPDATA%\StardewValley\ErrorLogs\SMAPI-latest.txt`。

## 素材说明

5x5 贴图以原版 3x3 巨大作物贴图为基底放大，并补充绘制了部分叶片；原版贴图版权归 ConcernedApe 所有。
