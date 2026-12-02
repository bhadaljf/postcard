# L05 Unity 美术资源接入说明

> 本目录是 L05《哭泣的骆驼》的正式资源入口。上一级目录保存源图、草稿与 `_work`。

## 1. 规格

与 L01–L04 一致：背景 1920×1080 不透明 PNG；人物透明全屏 RectTransform；交互物透明 512 或 1024 画布；拍摄结果 1280×720，缩略图 640×360。全部单层平涂加单层浅阴影，统一深灰勾边。

## 2. 目录职责

| 目录 | 用途 | 默认层级 |
|---|---|---:|
| `Backgrounds` | 牧场围栏、牧人帐篷、镇上小卖部 | 0 |
| `Characters` | 优素福透明人物层 | 20 |
| `Objects` | 旧明信片、录音机两态、修理工具、三段录音卡、相册、时间线板三态、小卖部手机、驼铃 | 10 |
| `CaptureShots` | 三次拍摄结果与缩略图 | 50 |
| `UI` | 录音播放条、时间线槽、可公开范围取景框 | 200 |

其余 HUD、相机、对话框、道具栏、编辑页与社交反馈复用 L01。

## 3. 场景接入

| 场景 | 背景 | 出入口 |
|---|---|---|
| `S51` | `Backgrounds/S51_PastureFence_BG.png` | 初始场景；左右门切换 |
| `S52` | `Backgrounds/S52_HerderTent_BG.png` | 左右门切换 |
| `S53` | `Backgrounds/S53_TownShop_BG.png` | 左右门切换 |

背景里已画的固定设施（围栏、水桶、矮桌、抽屉柜、柜台、货架、冰柜）不叠图；录音机、相册、手机、时间线板、驼铃由 `Objects` 在状态变化时出现。背景**故意不含**优素福。

## 4. 证据修补状态机

取证可并行，排序必须一次做对；顺序错误只播放杂音并复位，不消耗材料。

| 状态 | 显示 | 允许下一步 |
|---|---|---|
| `ApplicationOpened` | `Objects/I51_OldPostcard_CamelBell.png` | 录音机与相册线索可见 |
| `RecorderFound` | `Objects/O51_Recorder_Broken.png` | 对录音机使用修理工具 |
| `TapeRepaired` | `Objects/O51_Recorder_Fixed.png` | 三段录音可播放 |
| `ClipsRecovered` | `I53_Clip_Wave_A/B/C.png` 三张卡 | 时间线板解锁 |
| `PhotosMatched` | `Objects/I54_FamilyAlbum.png` + `O56_Phone_Forward.png` | 照片与时间戳可对应 |
| `TimelineComplete` | `O55_TimelineBoard_Empty/Partial/Full` 依次替换 | 完整版可播放 |
| `TrueVersionRestored` | 播放完整版 | 与优素福对话解锁 |
| `ConsentScopeConfirmed` | `UI/UI_Consent_ScopeFrame.png` 圈选 | 仅空围栏、驼铃、事后交谈可进素材库 |
| `L05Published` | 三槽与文案完成 | 本关完成 |

时间线板三态使用同一个 RectTransform，只换 Sprite，主体位置与缩放一致。

## 5. 拍摄结果

| 状态 | 大图 | 缩略图 |
|---|---|---|
| `ShotEmptyFence` | `SHOT51_EmptyFence_Photo.png` | `TH51_EmptyFence.png` |
| `ShotTimeline` | `SHOT52_TimelineBoard_Photo.png` | `TH52_TimelineBoard.png` |
| `ShotPlayButton` | `SHOT53_PlayButtonHand_Photo.png` | `TH53_PlayButtonHand.png` |

`ShotPlayButton` 需要 `ConsentScopeConfirmed` 之后才可用。

## 6. 内容边界

争吵过程不作为可玩画面，优素福正脸与哭泣永不进入素材库；拍摄结果与明信片候选中只有空镜、物件与手部。
