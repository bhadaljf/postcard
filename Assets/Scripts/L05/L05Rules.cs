using System;
using System.Collections.Generic;

// L05《哭泣的骆驼》的规则。界面同学调用这些方法，并读取属性和 LastMessage。
// 录音卡：A 红点尖刺是围栏争执，B 蓝点起伏是骆驼叫声，C 绿点平线是事后交谈。
// 真实顺序是骆驼、争执、事后：18:12、18:40、18:55。小卖部转发把 18:40 放在最前。
// 相册三张对应这三段：早对骆驼，中对争执，晚对事后。排错只出杂音并复位，材料不消耗。
// 可公开的只有围栏空镜、驼铃和按下播放键的手。争吵、眼泪和正脸不进素材。
public class L05Rules
{
    public const string ClipQuarrel = "quarrel";
    public const string ClipCamel = "camel";
    public const string ClipCalm = "calm";
    public const string PhotoEarly = "early";
    public const string PhotoMiddle = "middle";
    public const string PhotoLate = "late";
    public const string ShotFence = "fence";
    public const string ShotTimeline = "timeline";
    public const string ShotPlay = "play";

    public static readonly string[] TimelineOrder = { ClipCamel, ClipQuarrel, ClipCalm };
    public static readonly string[] StampOrder = { "18:12", "18:40", "18:55" };

    private readonly HashSet<string> heard = new HashSet<string>();
    private readonly Dictionary<string, string> photoMatch = new Dictionary<string, string>();
    private readonly string[] timeline = { "", "", "" };
    private readonly HashSet<string> shots = new HashSet<string>();

    public event Action Changed;

    public string RoomId { get; private set; } = "S51";
    public string LastMessage { get; private set; } = "";

    public bool PostcardRead { get; private set; }
    public bool PhoneRead { get; private set; }
    public bool BrandPushed { get; private set; }
    public bool RecorderFound { get; private set; }
    public bool TapeOwned { get; private set; }
    public bool PencilOwned { get; private set; }
    public bool TapeApplied { get; private set; }
    public bool TapeRepaired { get; private set; }
    public bool PhotosMatched { get; private set; }
    public int MatchedPhotoCount => photoMatch.Count;
    public bool ShopPhoneRead { get; private set; }
    public bool TimelineComplete { get; private set; }
    public bool TrueVersionRestored { get; private set; }
    public bool ConsentScopeConfirmed { get; private set; }
    public bool Published { get; private set; }
    public bool FullContextPublished { get; private set; }

    public bool ClipsRecovered => heard.Contains(ClipQuarrel) && heard.Contains(ClipCamel) && heard.Contains(ClipCalm);
    public int TimelineCount => CountFilled();
    public bool HasFenceShot => shots.Contains(ShotFence);
    public bool HasTimelineShot => shots.Contains(ShotTimeline);
    public bool HasPlayShot => shots.Contains(ShotPlay);
    public bool AllShots => HasFenceShot && HasTimelineShot && HasPlayShot;
    public bool CanPublish => AllShots && !Published;
    public IReadOnlyList<string> TimelineSlots => timeline;

    public string GetObjective()
    {
        if (Published)
        {
            return "第五关已完成";
        }

        List<string> tasks = new List<string>();
        if (!PostcardRead)
        {
            tasks.Add("看旧明信片");
        }

        if (!TapeRepaired)
        {
            tasks.Add(RecorderFound ? "用胶带和铅笔修好录音机" : "拾取围栏边的录音机");
        }
        else if (!ClipsRecovered)
        {
            tasks.Add("把三段录音都听完");
        }

        if (!PhotosMatched)
        {
            tasks.Add("把相册三张照片对上录音时段");
        }

        if (!ShopPhoneRead)
        {
            tasks.Add("看小卖部手机上的转发和时间戳");
        }

        if (!TimelineComplete)
        {
            tasks.Add("按真实顺序排时间线");
        }
        else if (!TrueVersionRestored)
        {
            tasks.Add("播放完整版");
        }
        else if (!ConsentScopeConfirmed)
        {
            tasks.Add("让优素福圈定可公开范围");
        }

        if (ConsentScopeConfirmed && !AllShots)
        {
            tasks.Add("拍摄空围栏、时间线板和按下播放键的手");
        }
        else if (AllShots)
        {
            tasks.Add("发布动态明信片");
        }

        if (tasks.Count == 0)
        {
            return "继续还原这段录音";
        }

        return string.Join("；", tasks);
    }

    public void InspectPostcard()
    {
        PostcardRead = true;
        Say("地上的驼铃旁边压着一张旧明信片，句子停在「请先听完，再……」。围栏边有一台掉了带的录音机。");
    }

    public void InspectBell()
    {
        if (!PostcardRead)
        {
            Say("先看牧场地上那只掉下来的驼铃。");
            return;
        }

        Say("帐壁上挂着同一只驼铃。可公开的是驼铃、围栏空镜和按下播放键的手。");
    }

    public void ReadPhone()
    {
        PhoneRead = true;
        Say("品牌要「冲突、眼泪、反转」。拍到空镜之后，他们会催你再狠一点。");
    }

    public void PickUpRecorder()
    {
        if (!PostcardRead)
        {
            Say("先看那张画着驼铃的旧明信片。围栏上现在只能看空镜。");
            return;
        }

        if (RecorderFound)
        {
            Say(TapeRepaired ? "录音机已经修好了。" : "录音机在手里，磁带还松着。");
            return;
        }

        RecorderFound = true;
        Say("拾起录音机。磁带松脱了，帐篷抽屉里有胶带和铅笔。");
    }

    public void PickUpTape()
    {
        if (!RequirePostcard())
        {
            return;
        }

        if (TapeOwned || TapeApplied || TapeRepaired)
        {
            Say("胶带已经拿过了。");
            return;
        }

        TapeOwned = true;
        Say("拿到胶带。只用胶带还卷不回带子，还要铅笔。");
    }

    public void PickUpPencil()
    {
        if (!RequirePostcard())
        {
            return;
        }

        if (PencilOwned || TapeRepaired)
        {
            Say("铅笔已经拿过了。");
            return;
        }

        PencilOwned = true;
        Say("拿到铅笔。它用来把松脱的带子卷回去。");
    }

    public void UseTape()
    {
        if (!RecorderFound)
        {
            Say("还没有录音机。");
            return;
        }

        if (TapeRepaired)
        {
            Say("录音机已经修好了。");
            return;
        }

        if (!TapeOwned && !TapeApplied)
        {
            Say("还没有胶带。");
            return;
        }

        if (!TapeApplied)
        {
            TapeOwned = false;
            TapeApplied = true;
        }

        if (!PencilOwned)
        {
            Say("断带贴上了，还缺一支铅笔把带子卷回去。");
            return;
        }

        FinishRepair();
    }

    public void UsePencil()
    {
        if (!RecorderFound)
        {
            Say("还没有录音机。");
            return;
        }

        if (TapeRepaired)
        {
            Say("录音机已经修好了。");
            return;
        }

        if (!PencilOwned)
        {
            Say("还没有铅笔。");
            return;
        }

        if (!TapeApplied)
        {
            Say("没有胶带，铅笔卷不回松脱的带子。");
            return;
        }

        FinishRepair();
    }

    public void ListenQuarrel()
    {
        ListenClip(ClipQuarrel);
    }

    public void ListenCamel()
    {
        ListenClip(ClipCamel);
    }

    public void ListenCalm()
    {
        ListenClip(ClipCalm);
    }

    public void ListenClip(string clipId)
    {
        if (!TapeRepaired)
        {
            Say("断带还没修好，录音放不出来。");
            return;
        }

        string clip = NormalizeClip(clipId);
        if (clip == null)
        {
            Say("没有这一段录音。");
            return;
        }

        bool first = heard.Add(clip);
        string body = ClipText(clip);
        if (!first)
        {
            Say("这一段听过了。" + body);
            return;
        }

        if (ClipsRecovered)
        {
            Say(body + "三段都听过了，可以往时间线上排。");
            return;
        }

        Say(body);
    }

    public void ReadAlbum()
    {
        if (!RequirePostcard())
        {
            return;
        }

        if (PhotosMatched)
        {
            Say("三张照片都对上时段了。早是骆驼，中是争执，晚是事后。");
            return;
        }

        if (photoMatch.Count > 0)
        {
            Say("已经对上 " + photoMatch.Count + " 张，还剩" + UnmatchedPhotoText() + "。早对骆驼，中对争执，晚对事后。");
            return;
        }

        Say("同一道围栏的三张照片：早、中、晚。要和三段录音对上时刻，对错只说「时刻对不上」。");
    }

    public bool IsPhotoMatched(string photoId)
    {
        string photo = NormalizePhoto(photoId);
        return photo != null && photoMatch.ContainsKey(photo);
    }

    public void MatchPhoto(string photoId, string clipId)
    {
        if (!RequirePostcard())
        {
            return;
        }

        if (PhotosMatched)
        {
            Say("三张照片都对上时段了。");
            return;
        }

        string photo = NormalizePhoto(photoId);
        string clip = NormalizeClip(clipId);
        if (photo == null || clip == null)
        {
            Say("时刻对不上。");
            return;
        }

        if (ExpectedClip(photo) != clip)
        {
            Say("时刻对不上。");
            return;
        }

        if (photoMatch.ContainsKey(photo))
        {
            Say("这张已经对上了。");
            return;
        }

        photoMatch[photo] = clip;
        if (photoMatch.Count >= 3)
        {
            PhotosMatched = true;
            Say("三张照片都落在对应的时段上了。");
            return;
        }

        Say(PhotoLabel(photo) + "对上了。还剩" + UnmatchedPhotoText() + "。");
    }

    public void ReadShopPhone()
    {
        if (!RequirePostcard())
        {
            return;
        }

        ShopPhoneRead = true;
        Say("转发记录把 18:40 的争执放在最前。时间戳本身是 18:12 骆驼、18:40 争执、18:55 事后交谈。");
    }

    public void PlaceTimeline(int slot, string clipId)
    {
        if (TimelineComplete)
        {
            Say("时间线已经排好了。可以播放完整版。");
            return;
        }

        if (!ClipsRecovered || !PhotosMatched || !ShopPhoneRead)
        {
            Say(MissingEvidenceText());
            return;
        }

        if (slot < 1 || slot > 3)
        {
            Say("时间线只有 1、2、3 三个槽。");
            return;
        }

        string clip = NormalizeClip(clipId);
        if (clip == null)
        {
            ResetTimeline("这段放不进时间线。顺序不对，放出来的只有杂音。材料还在。");
            return;
        }

        if (clip != TimelineOrder[slot - 1])
        {
            ResetTimeline("顺序不对，放出来的只有杂音。材料还在，时间线已复位。");
            return;
        }

        timeline[slot - 1] = clip;
        if (CountFilled() < 3)
        {
            Say("第 " + slot + " 槽放对了。三段要一次排成真实顺序。");
            return;
        }

        TimelineComplete = true;
        Say("时间线完整了。顺序是骆驼、争执、事后交谈。可以播放完整版。");
    }

    public void PlayFullVersion()
    {
        if (!TimelineComplete)
        {
            Say("时间线还没排好，放出来的是杂音。");
            return;
        }

        if (TrueVersionRestored)
        {
            Say("完整版听过了。可以让优素福圈定哪些能公开。");
            return;
        }

        TrueVersionRestored = true;
        Say("完整版：18:12 骆驼先在围栏外叫，18:40 围栏边起了争执，18:55 他们把话说完。转发出去的只有中间那一段。");
    }

    public void TalkToYusuf()
    {
        if (!TrueVersionRestored)
        {
            Say("优素福：你还没把三段按原来的顺序放回去。我不会按「反转」来讲，也不接受被拍哭。");
            return;
        }

        if (!ConsentScopeConfirmed)
        {
            Say("优素福：可公开的是事后交谈、驼铃和围栏空镜。争吵、眼泪和正脸都不拍。");
            return;
        }

        Say("优素福：就拍我同意的那些。按下播放键的手可以拍。");
    }

    public void ConfirmConsent()
    {
        if (!TrueVersionRestored)
        {
            Say("先把完整版放一遍，优素福才圈定范围。");
            return;
        }

        if (ConsentScopeConfirmed)
        {
            Say("他已经圈好了：围栏空镜、驼铃、按下播放键的手。");
            return;
        }

        ConsentScopeConfirmed = true;
        Say("优素福圈定了可公开范围。争吵过程、哭泣和正脸不会进入素材。");
    }

    public void TryCapture(string shotId)
    {
        if (shotId == "face" || shotId == "tears" || shotId == "quarrel" || shotId == "reversal")
        {
            Say(RejectedCaptureText(shotId));
            return;
        }

        if (shotId == ShotFence)
        {
            if (shots.Contains(ShotFence))
            {
                Say("这段已经拍过了。");
                return;
            }

            shots.Add(ShotFence);
            BrandPushed = true;
            Say("已保存：黄昏的围栏空镜。品牌私信：再狠一点。");
            return;
        }

        if (shotId == ShotTimeline)
        {
            SaveShot(ShotTimeline, TimelineComplete, "时间线还是空的。", "已保存：排好的时间线板。");
            return;
        }

        if (shotId == ShotPlay)
        {
            SaveShot(ShotPlay, ConsentScopeConfirmed, "他还没同意。现在相机只能留下围栏空镜。", "已保存：按下播放键的手。");
            return;
        }

        Say("这里没有可拍摄的内容。");
    }

    public void Publish(bool fullContext)
    {
        if (Published)
        {
            Say("这张明信片已经发布过了。");
            return;
        }

        if (!AllShots)
        {
            Say("空围栏、时间线板和播放键的手还没拍齐。");
            return;
        }

        Published = true;
        FullContextPublished = fullContext;
        Say(fullContext
            ? "已发布：「请先听完，再决定如何讲述」。"
            : "已发布：「牧场里的那场争吵」。");
    }

    public string GetPublishFeedback()
    {
        if (!Published)
        {
            return "";
        }

        if (FullContextPublished)
        {
            return "评论开始讨论传播他人痛苦的成本。\n优素福补了一段说明。\n林遥删掉爆点片段：我手里没有爆点，只有完整的一段话。";
        }

        return "评论追问争吵细节，并问反转在哪。\n品牌满意，要求追加素材。\n优素福不再回应。";
    }

    public void MoveLeft()
    {
        Move(RoomId == "S51" ? "S52" : "S51");
    }

    public void MoveRight()
    {
        if (RoomId == "S51")
        {
            Move("S53");
        }
        else if (RoomId == "S52")
        {
            Move("S53");
        }
        else
        {
            Move("S52");
        }
    }

    public string GetTimelineSlot(int slot)
    {
        if (slot < 1 || slot > 3)
        {
            return "";
        }

        return timeline[slot - 1];
    }

    private void FinishRepair()
    {
        PencilOwned = false;
        TapeRepaired = true;
        Say("带子卷回去了。可以分别听三段：争执、骆驼、事后交谈。");
    }

    private bool RequirePostcard()
    {
        if (PostcardRead)
        {
            return true;
        }

        Say("先看那张画着驼铃的旧明信片。现在只能看空镜。");
        return false;
    }

    private void ResetTimeline(string message)
    {
        timeline[0] = "";
        timeline[1] = "";
        timeline[2] = "";
        Say(message);
    }

    private int CountFilled()
    {
        int count = 0;
        for (int i = 0; i < timeline.Length; i++)
        {
            if (timeline[i].Length > 0)
            {
                count += 1;
            }
        }

        return count;
    }

    private string MissingEvidenceText()
    {
        List<string> missing = new List<string>();
        if (!ClipsRecovered)
        {
            missing.Add("三段录音");
        }

        if (!PhotosMatched)
        {
            missing.Add("相册对照");
        }

        if (!ShopPhoneRead)
        {
            missing.Add("小卖部时间戳");
        }

        return "还不能排时间线，缺：" + string.Join("、", missing) + "。";
    }

    private void Move(string roomId)
    {
        RoomId = roomId;
        Say("当前：" + RoomName(roomId));
    }

    private void SaveShot(string shotId, bool allowed, string blocked, string saved)
    {
        if (!allowed)
        {
            Say(blocked);
            return;
        }

        if (shots.Contains(shotId))
        {
            Say("这段已经拍过了。");
            return;
        }

        shots.Add(shotId);
        Say(saved);
    }

    private void Say(string message)
    {
        LastMessage = message;
        Changed?.Invoke();
    }

    private static string ExpectedClip(string photo)
    {
        if (photo == PhotoEarly)
        {
            return ClipCamel;
        }

        if (photo == PhotoMiddle)
        {
            return ClipQuarrel;
        }

        return ClipCalm;
    }

    private string UnmatchedPhotoText()
    {
        List<string> left = new List<string>();
        if (!photoMatch.ContainsKey(PhotoEarly))
        {
            left.Add("早");
        }

        if (!photoMatch.ContainsKey(PhotoMiddle))
        {
            left.Add("中");
        }

        if (!photoMatch.ContainsKey(PhotoLate))
        {
            left.Add("晚");
        }

        return left.Count == 0 ? "" : string.Join("、", left);
    }

    private static string PhotoLabel(string photo)
    {
        if (photo == PhotoEarly) return "早";
        if (photo == PhotoMiddle) return "中";
        return "晚";
    }

    private static string ClipText(string clip)
    {
        if (clip == ClipCamel)
        {
            return "骆驼在围栏外叫。这一段在争执之前。";
        }

        if (clip == ClipQuarrel)
        {
            return "围栏边有人争执。小卖部后来把这一段单独转发出去。";
        }

        return "争执之后，他们把事情说完了。声音很低。";
    }

    private static string RejectedCaptureText(string shotId)
    {
        if (shotId == "tears")
        {
            return "他拒绝被拍哭。这段不会进入素材。";
        }

        if (shotId == "face")
        {
            return "优素福的正脸不拍。";
        }

        if (shotId == "reversal")
        {
            return "没有可以剪成「反转」的画面。";
        }

        return "争吵过程不进入素材。优素福拒绝把这一段交出去。";
    }

    private static string NormalizeClip(string clipId)
    {
        if (string.IsNullOrWhiteSpace(clipId))
        {
            return null;
        }

        string value = clipId.Trim().ToLowerInvariant();
        if (value == "a" || value == "quarrel" || value == "争执" || value == "争吵" || value == "红")
        {
            return ClipQuarrel;
        }

        if (value == "b" || value == "camel" || value == "骆驼" || value == "驼" || value == "蓝")
        {
            return ClipCamel;
        }

        if (value == "c" || value == "calm" || value == "平静" || value == "事后" || value == "绿")
        {
            return ClipCalm;
        }

        if (value == "18:12" || value == "1812")
        {
            return ClipCamel;
        }

        if (value == "18:40" || value == "1840")
        {
            return ClipQuarrel;
        }

        if (value == "18:55" || value == "1855")
        {
            return ClipCalm;
        }

        return null;
    }

    private static string NormalizePhoto(string photoId)
    {
        if (string.IsNullOrWhiteSpace(photoId))
        {
            return null;
        }

        string value = photoId.Trim().ToLowerInvariant();
        if (value == "early" || value == "早" || value == "1" || value == "第一张")
        {
            return PhotoEarly;
        }

        if (value == "middle" || value == "中" || value == "2" || value == "第二张")
        {
            return PhotoMiddle;
        }

        if (value == "late" || value == "晚" || value == "3" || value == "第三张")
        {
            return PhotoLate;
        }

        return null;
    }

    private static string RoomName(string roomId)
    {
        if (roomId == "S51")
        {
            return "牧场围栏";
        }

        if (roomId == "S52")
        {
            return "牧人帐篷";
        }

        return "镇上小卖部";
    }
}
