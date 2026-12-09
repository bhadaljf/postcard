using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class L05LevelController : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset font;

    private readonly L05Rules rules = new L05Rules();
    private readonly LevelStage stage = new LevelStage();
    private string pendingPhoto;
    private string pendingClip;

    private void Start()
    {
        stage.Boot(font);
        BuildWorld();
        Dictionary<string, Sprite> icons = new Dictionary<string, Sprite>();
        icons["recorder"] = stage.Load("L05/Objects/O51_Recorder_Broken");
        icons["tape"] = stage.Load("L05/Objects/I52_Tape_Tools");
        icons["pencil"] = stage.Load("L05/Objects/I52_Tape_Tools");
        Dictionary<string, string> names = new Dictionary<string, string>();
        names["recorder"] = "录音机";
        names["tape"] = "胶带";
        names["pencil"] = "铅笔";
        stage.BuildHud(new[] { "recorder", "tape", "pencil" }, icons, names);
        stage.BuildEditor("牧场里的那场争吵", "请先听完，再决定如何讲述", Publish);
        stage.SetNextScene("L06_Main");
        rules.ReadPhone();
        rules.Changed += Refresh;
        stage.ShowRoom("S51", "牧场围栏");
        stage.Say("先看地上的驼铃。左右边缘可以去帐篷和小卖部。右键拍摄。");
        stage.SetObjective(rules.GetObjective());
        stage.SetPhone("品牌要冲突、眼泪、反转。\n\n☐ 围栏空镜\n☐ 时间线\n☐ 播放键的手");
    }

    private void Update()
    {
        if (!stage.TakeClick(out LevelHotspot hotspot, out bool right))
        {
            return;
        }

        if (right)
        {
            if (hotspot.action == "postcard")
            {
                rules.InspectPostcard();
                return;
            }

            if (hotspot.action == "bell")
            {
                rules.InspectBell();
                return;
            }

            if (!string.IsNullOrEmpty(hotspot.captureId))
            {
                stage.Capture(hotspot.captureId, () => rules.TryCapture(hotspot.captureId), () => rules.LastMessage);
            }

            return;
        }

        if (hotspot.action == "door")
        {
            stage.ShowRoom(hotspot.data, RoomName(hotspot.data));
            return;
        }

        if (hotspot.action == "postcard" || hotspot.action == "bell")
        {
            if (hotspot.action == "bell")
            {
                rules.InspectBell();
            }
            else
            {
                rules.InspectPostcard();
            }
        }
        else if (hotspot.action == "recorder")
        {
            if (!rules.RecorderFound)
            {
                rules.PickUpRecorder();
            }
            else
            {
                Repair();
            }
        }
        else if (hotspot.action == "tools")
        {
            rules.PickUpTape();
            rules.PickUpPencil();
        }
        else if (hotspot.action == "listen")
        {
            if (!rules.TapeRepaired)
            {
                Repair();
            }
            else
            {
                OpenListen();
            }
        }
        else if (hotspot.action == "fence")
        {
            stage.Say("围栏上空无一人。可以右键留下这张空镜。");
        }
        else if (hotspot.action == "album")
        {
            OpenAlbum();
        }
        else if (hotspot.action == "phone")
        {
            rules.ReadShopPhone();
        }
        else if (hotspot.action == "board")
        {
            OpenBoard();
        }
        else if (hotspot.action == "yusuf")
        {
            if (rules.TrueVersionRestored && !rules.ConsentScopeConfirmed)
            {
                rules.ConfirmConsent();
            }
            else
            {
                rules.TalkToYusuf();
            }
        }
    }

    private void BuildWorld()
    {
        stage.MakeRoom("S51", "L05/Backgrounds/S51_PastureFence_BG");
        stage.MakeRoom("S52", "L05/Backgrounds/S52_HerderTent_BG");
        stage.MakeRoom("S53", "L05/Backgrounds/S53_TownShop_BG");
        Doors("S51", "S52", "S53");
        Doors("S52", "S51", "S53");
        Doors("S53", "S51", "S52");

        stage.Hotspot("S51", "fence", "", "fence", new Vector2(0f, 0.6f), new Vector2(10f, 3.2f));
        stage.Hotspot("S51", "postcard", "", "", new Vector2(3.35f, -2.7f), new Vector2(1.5f, 0.9f));
        stage.Overlay("S51", "postcard", "L05/Objects/I51_OldPostcard_CamelBell", new Vector2(2.35f, -2.15f), 0.16f, 7, false);
        stage.Overlay("S51", "broken", "L05/Objects/O51_Recorder_Broken", new Vector2(3.6f, -1.35f), 0.22f, 6, true);
        stage.Hotspot("S51", "recorder", "", "", new Vector2(3.6f, -1.35f), new Vector2(1.8f, 1.4f));

        stage.Sprite(stage.Rooms["S52"].transform, "Yusuf", "L05/Characters/C51_Yusuf", new Vector2(-4.8f, -1.2f), 0.42f, 8);
        stage.Hotspot("S52", "yusuf", "", "play", new Vector2(-4.4f, -0.8f), new Vector2(2.2f, 3.2f));
        stage.Hotspot("S52", "yusuf", "", "tears", new Vector2(-4.2f, 0.6f), new Vector2(1.0f, 1.0f));
        stage.Hotspot("S52", "tools", "", "", new Vector2(6.85f, -1.3f), new Vector2(2.6f, 2.8f));
        stage.Hotspot("S52", "album", "", "", new Vector2(3.05f, -1.75f), new Vector2(1.9f, 0.95f));
        stage.Hotspot("S52", "bell", "", "", new Vector2(2.55f, 2.05f), new Vector2(1.4f, 2.4f));
        stage.Overlay("S52", "fixed", "L05/Objects/O51_Recorder_Fixed", new Vector2(0.05f, -1.38f), 0.22f, 6, false);
        stage.Hotspot("S52", "listen", "", "", new Vector2(0.05f, -1.38f), new Vector2(2.0f, 1.1f));
        stage.Overlay("S52", "board", "L05/Objects/O55_TimelineBoard_Empty", new Vector2(0.2f, 1.7f), 0.34f, 5, false);
        stage.Hotspot("S52", "board", "", "timeline", new Vector2(0.2f, 1.7f), new Vector2(3.2f, 1.8f));

        stage.Overlay("S53", "shop", "L05/Objects/O56_Phone_Forward", new Vector2(-2.7f, -1.25f), 0.2f, 6, false);
        stage.Hotspot("S53", "phone", "", "quarrel", new Vector2(-2.7f, -1.25f), new Vector2(2.0f, 0.9f));
    }

    private void Repair()
    {
        if (stage.Selected == "tape")
        {
            rules.UseTape();
        }
        else if (stage.Selected == "pencil")
        {
            rules.UsePencil();
        }
        else
        {
            stage.Say("先在道具栏选中胶带或铅笔，再点录音机。");
        }
    }

    private void OpenListen()
    {
        stage.OpenMenu(
            "三段录音",
            ("骆驼叫声", () => Listen("camel")),
            ("围栏争执", () => Listen("quarrel")),
            ("事后交谈", () => Listen("calm")),
            ("播放完整版", PlayFullRecording));
        stage.AddMenuPictures("L05/Objects/I53_Clip_Wave_B", "L05/Objects/I53_Clip_Wave_A", "L05/Objects/I53_Clip_Wave_C");
    }

    private void Listen(string clip)
    {
        rules.ListenClip(clip);
        if (!rules.TapeRepaired) return;
        stage.PlayNarration("L05/Audio/" + (clip == "camel" ? "NarrationCamel" : clip == "quarrel" ? "NarrationQuarrel" : "NarrationCalm"));
    }
    private void PlayFullRecording()
    {
        rules.PlayFullVersion();
        if (rules.TrueVersionRestored) stage.PlayNarration("L05/Audio/NarrationFull");
    }

    private void OpenAlbum()
    {
        if (string.IsNullOrEmpty(pendingPhoto))
        {
            rules.ReadAlbum();
        }

        if (rules.PhotosMatched)
        {
            return;
        }

        if (string.IsNullOrEmpty(pendingPhoto))
        {
            List<(string, System.Action)> entries = new List<(string, System.Action)>();
            if (!rules.IsPhotoMatched("early"))
            {
                entries.Add(("早", () => ChoosePhoto("early")));
            }

            if (!rules.IsPhotoMatched("middle"))
            {
                entries.Add(("中", () => ChoosePhoto("middle")));
            }

            if (!rules.IsPhotoMatched("late"))
            {
                entries.Add(("晚", () => ChoosePhoto("late")));
            }

            stage.OpenMenu("还没对上的照片。早对骆驼，中对争执，晚对事后。", entries.ToArray());
            return;
        }

        string photo = pendingPhoto;
        stage.OpenMenu(
            PhotoLabel(photo) + "对上哪一段？",
            ("骆驼", () => Match(photo, "camel")),
            ("争执", () => Match(photo, "quarrel")),
            ("事后", () => Match(photo, "calm")));
    }

    private void ChoosePhoto(string photo)
    {
        pendingPhoto = photo;
        OpenAlbum();
    }

    private static string PhotoLabel(string photo)
    {
        if (photo == "early") return "早";
        if (photo == "middle") return "中";
        return "晚";
    }

    private void Match(string photo, string clip)
    {
        pendingPhoto = null;
        rules.MatchPhoto(photo, clip);
        stage.CloseMenu();
    }

    private void OpenBoard()
    {
        if (rules.TimelineComplete)
        {
            PlayFullRecording();
            return;
        }

        if (string.IsNullOrEmpty(pendingClip))
        {
            stage.OpenMenu(
                "选一段，再放进槽里。",
                ("骆驼", () => ChooseClip("camel")),
                ("争执", () => ChooseClip("quarrel")),
                ("事后", () => ChooseClip("calm")));
            return;
        }

        string clip = pendingClip;
        stage.OpenMenu(
            "放进哪一槽？顺序错了会清空。",
            ("第 1 槽", () => Place(1, clip)),
            ("第 2 槽", () => Place(2, clip)),
            ("第 3 槽", () => Place(3, clip)));
    }

    private void ChooseClip(string clip)
    {
        pendingClip = clip;
        OpenBoard();
    }

    private void Place(int slot, string clip)
    {
        pendingClip = null;
        rules.PlaceTimeline(slot, clip);
        stage.CloseMenu();
    }

    private void Publish()
    {
        rules.Publish(stage.ContextCopy);
        if (!rules.Published)
        {
            return;
        }

        stage.ShowPublished(
            stage.ContextCopy ? "请先听完，再决定如何讲述" : "牧场里的那场争吵",
            rules.GetPublishFeedback(),
            stage.Load(stage.ContextCopy ? "L05/CaptureShots/SHOT53_PlayButtonHand_Photo" : "L05/CaptureShots/SHOT51_EmptyFence_Photo"));
    }

    private void Refresh()
    {
        stage.Say(rules.LastMessage);
        stage.SetObjective(rules.GetObjective());
        stage.SetEditVisible(rules.CanPublish);
        stage.SetPhone("品牌要冲突、眼泪、反转。\n\n" + Mark(rules.HasFenceShot) + " 围栏空镜\n" + Mark(rules.HasTimelineShot) + " 时间线\n" + Mark(rules.HasPlayShot) + " 播放键的手");
        if (rules.RecorderFound && !stage.Items.Contains("recorder"))
        {
            stage.Hold("recorder");
        }

        if (rules.TapeOwned && !stage.Items.Contains("tape"))
        {
            stage.Hold("tape");
        }

        if (rules.PencilOwned && !stage.Items.Contains("pencil"))
        {
            stage.Hold("pencil");
        }

        if (rules.TapeRepaired)
        {
            stage.Drop("tape");
            stage.Drop("pencil");
        }

        stage.Overlays["postcard"].enabled = rules.PostcardRead;
        stage.Overlays["broken"].enabled = !rules.RecorderFound;
        stage.Overlays["fixed"].enabled = rules.TapeRepaired;
        stage.Overlays["shop"].enabled = rules.ShopPhoneRead;
        stage.Overlays["board"].enabled = rules.ClipsRecovered;
        if (rules.ClipsRecovered)
        {
            string path = "L05/Objects/O55_TimelineBoard_Empty";
            if (rules.TimelineCount > 0)
            {
                path = "L05/Objects/O55_TimelineBoard_Partial";
            }

            if (rules.TimelineComplete)
            {
                path = "L05/Objects/O55_TimelineBoard_Full";
            }

            stage.Overlays["board"].sprite = stage.Load(path);
        }
    }

    private void Doors(string room, string left, string right)
    {
        stage.Hotspot(room, "door", left, "", new Vector2(-8.4f, 0.2f), new Vector2(1.7f, 6.2f));
        stage.Hotspot(room, "door", right, "", new Vector2(8.5f, 0.2f), new Vector2(1.6f, 6.2f));
    }

    private static string Mark(bool on)
    {
        return on ? "☑" : "☐";
    }

    private static string RoomName(string id)
    {
        if (id == "S51") return "牧场围栏";
        if (id == "S52") return "牧人帐篷";
        return "镇上小卖部";
    }
}
