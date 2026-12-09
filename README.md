# Tank Maze

我的第一个 Unity 项目（2026.9）。坦克在迷宫中移动、射击，击破敌人并拾取奖励通关。

## 玩法

| 操作 | 键位 |
|---|---|
| 移动 / 转向 | `WASD` |
| 射击 | `空格` / 鼠标左键 |
| 拾取奖励 | 靠近自动拾取 |

单局流程：主菜单 → 迷宫关卡 → 结算。击破全部敌人或抵达出口通关，被击毁则失败。

---

## 项目结构

按**场景**组织，每个场景一个脚本目录：

```
Assets/Scripts/
├── 1BeginSceneScripts/     主菜单
├── 2DataStorageScripts/    存档读写（PlayerPrefs）
├── 3GameSceneScripts/      对局
│   ├── TankScripts/        坦克移动、转向、血量
│   ├── WeaponScripts/      武器、弹道、冷却
│   ├── RewardScripts/      奖励掉落与拾取
│   ├── ObjectScripts/      场景物件、可破坏物
│   ├── UIScripts/          HUD
│   └── MapCameraScript.cs  摄像机跟随
└── 4EndSceneScripts/       结算界面
```

美术在 `ArtResource`，预制体在 `Prefebs`，音效在 `VoiceResource`，自绘 UI 在 `CustomGUI`。输入使用 Unity Input System。

---

## 回头看，这一版的问题

这是第一个项目，能跑通就算达标。但正因为它是起点，值得把当时没意识到的坑记下来——**知道哪里错了，比知道哪里对了更有用。**

**1. 顶层按场景切，导致同一个功能散落在三处**

存档逻辑在 `2DataStorageScripts`，但触发存档的代码在 `3GameSceneScripts`，显示存档结果的代码在 `4EndSceneScripts`。想改一个存档字段，要跨三个目录找。**按场景切分适合"每关完全独立"的游戏，不适合有共享状态的游戏。**

**2. PlayerPrefs 存结构化数据**

`PlayerPrefs` 的设计意图是存"音量 = 0.8"这种键值对。用它存关卡进度、解锁状态这类结构化数据，字段一多就变成一堆 `level1_star`、`level1_time`、`level2_star`……加一个字段要改三处代码。

**3. 数值写在脚本里**

敌人血量、子弹速度、武器冷却都硬编码在对应脚本中。调手感要改代码 → 重编译 → 重进场景。**这一步在第二个项目里改掉了**，是最大的效率提升。

**4. `Prefebs` 拼错了**（应为 `Prefabs`）

小事，但说明当时还没有命名规范意识。文件夹一旦被引用，改名要连带改路径，索性留着了。

---

## 两个月后重写了同类结构

同一个"主菜单 → 对局 → 结算"的骨架，在第二个项目 [Space-Survivor](https://github.com/IXXMagicALx/Space-Survivor) 里是这样组织的：

| | Tank Maze（2026.9） | Space Survivor（2026.11） |
|---|---|---|
| 代码组织 | 按**场景**切 | 按**职责**分层（GameData / GameObject / UI） |
| 数值配置 | 写在脚本里 | **XML 外置**，改数值不重编译 |
| 存档 | 一个 `PlayerPrefsDataManager` 全包 | `RankData` / `SettingData` 分开 |
| 数据与视图 | 混在一起 | `RankData` + `SingleRankDataObject` 分离 |
| 新增内容成本 | 改代码 + 重编译 | **加一条配表项** |

两个月里最大的变化不是"写得更多"，是**开始为"以后要改"做设计**。

---

*第一个项目，入门阶段跟随教程完成。*
