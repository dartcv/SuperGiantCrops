# 贴图生成脚本

`make_sprites.py` 以 `base/` 中从原版 3x3 巨大作物提取的 48×64 RGBA 数据为基底，用最近邻放大到 80×96，再在透明区域补充绘制部分 5x5 叶片，输出到 `../SuperGiantCrops/assets/sprites/`。

```bash
python3 tools/make_sprites.py
```

依赖仅为 Python 3 标准库，不需要 Pillow。
