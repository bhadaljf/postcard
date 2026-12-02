# L06 Unity 美术资源接入说明

> 本目录是 L06《寄给远方的人》的正式资源入口，也是六关的收束关。上一级目录保存源图、草稿与 `_work`。

## 1. 规格

与 L01–L05 一致：背景 1920×1080 不透明；人物透明全屏；交互物透明 512 或 1024 画布；拍摄结果 1280×720，缩略图 640×360。

## 2. 目录职责

| 目录 | 用途 | 默认层级 |
|---|---|---:|
| `Backgrounds` | 档案室工作台、冲印间、夜里的寄件台 | 0 |
| `Characters` | 林遥手部局部（不做全身立绘） | 20 |
| `Objects` | 旧明信片、六格档案板三态、便签、印章与印台、邮袋、邮政单 | 10 |
| `CaptureShots` | 三次拍摄结果与缩略图 | 50 |
| `UI` | 六格槽位、共同署名印记、改名确认面板 | 200 |

## 3. 场景接入

| 场景 | 背景 | 出入口 |
|---|---|---|
| `S61` | `Backgrounds/S61_ArchiveRoom_BG.png` | 初始场景；左右门切换 |
| `S62` | `Backgrounds/S62_PhotoLab_BG.png` | 左右门切换 |
| `S63` | `Backgrounds/S63_NightPost_BG.png` | 左右门切换 |

S62 晾绳上已经画着前五关的照片（围栏、房间、手、道路、土屋、仙人掌），这是刻意的前情呼应，不要再叠图。

## 4. 装配与共同署名状态机

本关不引入新谜题类型，只做整理与确认。

| 状态 | 显示 | 说明 |
|---|---|---|
| `ArchiveOpened` | `Objects/I61_OldPostcard_Postbag.png` | 六格与桌面物件可见 |
| `CardsPlaced` | `O62_ArchiveBoard_Empty` → `Partial` → `Full` | 六张卡片归位 |
| `NotesMatched` | `Objects/I63_Notes_Sheet.png` | 五组物件与便签配对 |
| `CoSignatureApplied` | `O64_CoSignatureStamp.png` + `UI/UI_CoSignature_Mark.png` | 六张卡片出现署名印记 |
| `SeriesRenamed` | `UI/UI_SeriesRename_Panel.png` | 专题改名确认 |
| `L06Published` | `Objects/O65_MailBag.png` + `I66_PostalForm.png` | 装袋寄出并发布 |

卡片与便签配对错误可无损重试；署名是唯一收束路径，不设「仍按品牌口径发布」的分支。

## 5. 拍摄结果

| 状态 | 大图 | 缩略图 |
|---|---|---|
| `ShotSixCards` | `SHOT61_SixCards_Photo.png` | `TH61_SixCards.png` |
| `ShotNoteMatching` | `SHOT62_NoteMatching_Photo.png` | `TH62_NoteMatching.png` |
| `ShotStampingHand` | `SHOT63_StampingHand_Photo.png` | `TH63_StampingHand.png` |

`ShotStampingHand` 需要 `CoSignatureApplied` 之后才可用。

## 6. 与前面五关的关系

六格卡片上的小画分别对应五关的关键物件（柠檬杯、缝纫盒、画笔、水壶、录音带）与邮袋本身，接入时不要替换成通用图标；这套对应关系是收束关的叙事核心。
