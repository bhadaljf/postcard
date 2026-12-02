# L04 Unity 美术资源接入说明

> 本目录是 L04《诊所里的水壶》的正式资源入口。上一级目录保存源图、草稿与 `_work`。

## 1. 规格

与 L01–L03 一致：背景 1920×1080 不透明 PNG；人物透明全屏 RectTransform；交互物透明 512 或 1024 画布；拍摄结果 1280×720，缩略图 640×360。全部单层平涂加单层阴影，统一深灰勾边。

## 2. 目录职责

| 目录 | 用途 | 默认层级 |
|---|---|---:|
| `Backgrounds` | 候诊区、诊疗间、后院补给台 | 0 |
| `Characters` | 护士莱拉、家属阿明娜 | 20 |
| `Objects` | 需求板、水壶四态、清洁盆、水桶、杯架、冷敷布、冰袋、签条、记录板、旧明信片 | 10 |
| `CaptureShots` | 三次拍摄结果与缩略图 | 50 |

关卡新增 UI 不单独出图：三项需求卡由 `Objects/O41_NeedsBoard.png` 承担，完成标记复用 L01 的 `UI_Task_Check_On/Off`，清洁步骤提示用 L01 对话框底框。

## 3. 场景接入

| 场景 | 背景 | 出入口 |
|---|---|---|
| `S41` | `Backgrounds/S41_WaitingArea_BG.png` | 初始场景；左门 → `S42`，右门 → `S43` |
| `S42` | `Backgrounds/S42_ConsultRoom_BG.png` | 左门 → `S41`，右门 → `S43` |
| `S43` | `Backgrounds/S43_BackyardSupply_BG.png` | 左门 → `S41`，右门 → `S42` |

背景里已画的固定设施（长椅、杯架柜、输液架、诊桌、药柜、补给长台、木板）不叠图；水壶、清洁盆、水桶、冷敷布、冰袋、签条、记录板由 `Objects` 在状态切换时出现。

## 4. 水壶清洁链（唯一强制顺序）

| 状态 | 显示 | 允许下一步 |
|---|---|---|
| `KettleOwned` | `O42_Kettle_00_Dirty.png` | 拖到清洁盆 |
| `KettleRinsed` | `O42_Kettle_01_Rinsed.png` | 加清洁剂 |
| `KettleSoaped` | `O42_Kettle_02_Soaped.png` | 再次冲洗 |
| `KettleDrying` | `O42_Kettle_03_Drying.png` | 晾干后可用 |
| `KettleCleaned` | 复用 `O42_Kettle_03_Drying.png` | 才能从水桶取水 |

除水壶外，其余两项（冷敷包、补给记录）可任意先后。

## 5. 其余交互物

| 编号 | 文件 | 说明 |
|---|---|---|
| L04-03 | `O41_NeedsBoard.png` | 三张彩色卡片即三项需求 |
| L04-05 | `O43_WaterBarrel.png` + `O43_CupRack.png` | 取水后杯架恢复 |
| L04-06 | `I42_ColdCloth.png` + `I43_IcePack.png` → `SHOT42` | 冷敷布与冰袋组合后交给阿明娜 |
| L04-07 | `I44_SupplyTags.png` → `O44_LogBoard.png` | 签条按日期放入记录板 |
| 锚点 | `I25_OldPostcard_Kettle.png` | 画着水壶的旧明信片 |

## 6. 拍摄结果

| 状态 | 大图 | 缩略图 |
|---|---|---|
| `ShotKettleCleaning` | `SHOT41_KettleCleaning_Photo.png` | `TH41_KettleCleaning.png` |
| `ShotColdPackHandover` | `SHOT42_ColdPackHandover_Photo.png` | `TH42_ColdPackHandover.png` |
| `ShotSupplyLog` | `SHOT43_SupplyLog_Photo.png` | `TH43_SupplyLog.png` |

三项完成后与两名 NPC 对话才解锁第三张；患者病痛、姓名与正脸不进入任何素材。
