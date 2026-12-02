# L02 Unity 美术资源接入说明

> 本目录是 L02《白手成家》的正式资源入口。上一级目录保存源图、草稿与 `_work`、`_superseded`，不要直接拖进 Unity 的 `Assets`。

## 1. 规格

| 项目 | 统一值 |
|---|---|
| 参考分辨率 | 1920×1080，16:9 |
| 图片格式 | PNG，sRGB |
| 背景 | 不透明，全屏 `Image`，铺满 |
| 人物 | 透明 PNG，全屏 RectTransform（锚点 Stretch，四边 0），不做自动裁剪 |
| 交互物 | 透明 PNG，512 或 1024 画布，主体居中 |
| 拍摄结果 | 1280×720；缩略图 640×360 由大图缩放 |
| Mip Maps / Wrap | 关闭 / Clamp |
| 场景图 Max Size | 2048 |

## 2. 目录职责

| 目录 | 用途 | 默认层级 |
|---|---|---:|
| `Backgrounds` | 三个固定场景背景 | 0 |
| `Characters` | 萨拉透明人物层 | 20 |
| `Objects` | 可拾取物、归位完成态、柜体状态 | 10 |
| `CaptureShots` | 三次拍摄结果与缩略图 | 50 |

L02 不新增通用 HUD，任务手机、相机、道具栏、编辑页与社交反馈一律复用 L01。

## 3. 场景接入

| 场景 | 背景 | 出入口 |
|---|---|---|
| `S21` | `Backgrounds/S21_OldHouse_BG.png` | 初始场景；左门 → `S22`，右门 → `S23` |
| `S22` | `Backgrounds/S22_TemporaryHome_BG.png` | 左门 → `S21`，右门 → `S23` |
| `S23` | `Backgrounds/S23_MovingPorch_BG.png` | 左门 → `S21`，右门 → `S22` |

背景里已经画好的固定设施（墙柜、折叠床、书桌、藤篮、茶盘、三只纸箱）不再单独叠图；程序只在这些位置放透明热点。

背景中**故意不含**的物件：茶壶、台灯、针线盒、收音机、墙柜内部。它们全部由 `Objects` 里的图层在状态切换时出现。

## 4. 归位谜题状态机

三项归位顺序不限，错误位置回弹到道具栏，不消耗物品。

| 状态 | 显示 | 触发 |
|---|---|---|
| `MoveListRead` | `Objects/I25_MovingChecklist.png` 查看 | 三个归位热点启用 |
| `SewingPlaced` | `Objects/O23_SewingCorner_Done.png` | 针线盒拖到 S22 藤篮 |
| `LampPlaced` | `Objects/O24_DeskCorner_Lit.png` | 台灯拖到 S22 书桌 |
| `KettlePlaced` | `Objects/O25_TeaTray_Set.png` | 茶壶拖到 S22 矮几 |
| `CabinetHintComplete` | 三者齐 | 墙柜可交互 |
| `CabinetUnlocked` | `Objects/O21_Cabinet_Unlocked.png` | 点击挂锁 |
| `RadioRecovered` | `Objects/O22_Cabinet_Open.png` + `O27_OldRadio.png` | 柜门打开并取出收音机 |

## 5. 拍摄结果

| 状态 | 大图 | 缩略图 |
|---|---|---|
| `ShotEmptyHouse` | `SHOT21_EmptyHouse_Photo.png` | `TH21_EmptyHouse.png` |
| `ShotStudyCorner` | `SHOT22_StudyCorner_Photo.png` | `TH22_StudyCorner.png` |
| `ShotHandsPacking` | `SHOT23_HandsPacking_Photo.png` | `TH23_HandsPacking.png` |

未获得萨拉确认时只允许 `ShotEmptyHouse`；确认后可拍另外两项。

## 6. 已知差异

`SHOT22` 是照片视角，台灯造型与道具版 `O24` 不完全一致；接入时二者不同屏，暂不影响。若要统一，重出 `SHOT22`。
