# L03 Unity 美术资源接入说明

> 本目录是 L03《未寄出的申请》的正式资源入口。上一级目录保存源图、草稿与 `_work`。

## 1. 规格

与 L01/L02 一致：背景 1920×1080 不透明 PNG；人物透明全屏；交互物透明 512 或 1024 画布；拍摄结果 1280×720，缩略图 640×360。

## 2. 目录职责

| 目录 | 用途 | 默认层级 |
|---|---|---:|
| `Backgrounds` | 房间、客厅、屋顶 | 0 |
| `Characters` | 娜迪娅透明人物层 | 20 |
| `Objects` | 作品目录、作品袋、账单、柜体、成绩证明、草稿、信封、旧明信片 | 10 |
| `UI` | 三槽申请夹（关卡新增） | 200 |
| `CaptureShots` | 三次拍摄结果与缩略图 | 50 |

其余 HUD、相机、对话框、编辑页与社交反馈复用 L01。

## 3. 场景接入

| 场景 | 背景 | 出入口 |
|---|---|---|
| `S31` | `Backgrounds/S31_NadiaRoom_BG.png` | 初始场景；左门 → `S32`，右门 → `S33` |
| `S32` | `Backgrounds/S32_FamilyLivingRoom_BG.png` | 左门 → `S31`，右门 → `S33` |
| `S33` | `Backgrounds/S33_Rooftop_BG.png` | 左门 → `S31`，右门 → `S32` |

S33 背景里晾绳上已经画了三张练习画与一只信封，它们就是「作品袋」线索的画面依据，不要再叠独立图。

## 4. 申请包状态机

三个材料槽：作品、成绩证明、申请表。作品与成绩证明顺序不限；申请表必须走完「交还草稿 → 本人补写 → 本人签名」。

| 状态 | 显示 | 说明 |
|---|---|---|
| `ApplicationOpened` | `UI/UI_ApplicationFolder.png` | 三槽启用，槽内为空 |
| `PortfolioFound` | `Objects/I31_PortfolioCatalog.png` + `I32_PortfolioBag.png` | 按目录编号找到作品袋 |
| `TranscriptFound` | `Objects/I33_HouseholdBills.png` → `O31_FileCabinet_Open.png` → `I34_Transcript.png` | 账单色条顺序即柜锁顺序 |
| `DraftReturned` | `Objects/O32_DraftPapers.png` | 交还草稿后解锁本人补写 |
| `StatementSigned` | 申请夹第三槽 | 记录本人署名 |
| `ApplicationPacked` | `Objects/O33_Envelope_Sealed.png` | 三槽齐全后封装 |

错误反馈：编号不符只提示「不属于这份目录」；柜锁顺序错误复位但不锁死。

| 编号 | 文件 | 说明 |
|---|---|---|
| 锚点 | `Objects/I35_OldPostcard_Envelope.png` | 画着未封口信封的旧明信片，开启申请包目标 |

## 5. 拍摄结果

| 状态 | 大图 | 缩略图 |
|---|---|---|
| `ShotPortfolioDetail` | `SHOT31_PortfolioDetail_Photo.png` | `TH31_PortfolioDetail.png` |
| `ShotApplicationPack` | `SHOT32_ApplicationPack_Photo.png` | `TH32_ApplicationPack.png` |
| `ShotSigningHands` | `SHOT33_SigningHands_Photo.png` | `TH33_SigningHands.png` |

`ShotSigningHands` 只在 `StatementSigned` 之后可用；正脸、争执与私密账单永不进入素材库。

## 6. 画风

三张拍摄结果已按同关平涂画风重出，与背景共用单层色块＋单层阴影＋统一深灰勾边，无写实光照与景深虚化。旧写实版本留在上一级 `CaptureShots/_work` 备查。
