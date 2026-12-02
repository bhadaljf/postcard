using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// L04《诊所里的水壶》的规则。界面同学调用这些方法，并读取属性和 LastMessage。
// 水壶顺序是冲洗、清洁、再次冲洗、晾干。顺序错了不推进，也不倒退。
// 签条从上到下不是日期顺序。从早到晚是：03-12 哈桑、03-18 法蒂玛、03-21 萨拉、03-27 努尔、04-02 伊德里斯。
// 冷敷包和补给记录与水壶互不卡住。未清洁的水壶不能碰饮用水桶。这里不做诊断和选药。
public class L04Rules
{
    public const string ShotCleaning = "cleaning";
    public const string ShotColdPack = "coldpack";
    public const string ShotSupplyLog = "supply";

    public static readonly string[] WashOrder = { "Rinse", "Soap", "RinseAgain", "Dry" };
    public static readonly string[] SupplyDates = { "03-12", "03-18", "03-21", "03-27", "04-02" };
    public static readonly string[] SupplyNames = { "哈桑", "法蒂玛", "萨拉", "努尔", "伊德里斯" };
    public static readonly string[] SupplyClueOrder = { "04-02", "03-21", "03-12", "03-27", "03-18" };

    private readonly List<string> supplyProgress = new List<string>();
    private readonly HashSet<string> shots = new HashSet<string>();

    public event Action Changed;

    public string RoomId { get; private set; } = "S41";
    public string LastMessage { get; private set; } = "";

    public bool PostcardRead { get; private set; }
    public bool PhoneRead { get; private set; }
    public bool NeedsRead { get; private set; }
    public bool WashCardRead { get; private set; }
    public bool KettleOwned { get; private set; }
    public int WashProgress { get; private set; }
    public bool WaterDrawn { get; private set; }
    public bool DrinkingStationReady { get; private set; }
    public bool ClothOwned { get; private set; }
    public bool IceOwned { get; private set; }
    public bool ColdPackReady { get; private set; }
    public bool FamilyCareComplete { get; private set; }
    public bool SupplyLogComplete { get; private set; }
    public bool LailaAgreed { get; private set; }
    public bool AminaAgreed { get; private set; }
    public bool CareScopeConfirmed { get; private set; }
    public bool Published { get; private set; }
    public bool MutualAidPublished { get; private set; }

    public bool KettleRinsed => WashProgress >= 1;
    public bool KettleSoaped => WashProgress >= 2;
    public bool KettleDrying => WashProgress >= 3;
    public bool KettleCleaned => WashProgress >= WashOrder.Length;
    public bool AllTasks => DrinkingStationReady && FamilyCareComplete && SupplyLogComplete;
    public bool HasCleaningShot => shots.Contains(ShotCleaning);
    public bool HasColdPackShot => shots.Contains(ShotColdPack);
    public bool HasSupplyShot => shots.Contains(ShotSupplyLog);
    public bool AllShots => HasCleaningShot && HasColdPackShot && HasSupplyShot;
    public bool CanPublish => AllShots && !Published;
    public IReadOnlyList<string> SupplyProgress => supplyProgress;

    public string KettleStage
    {
        get
        {
            if (!KettleOwned)
            {
                return "None";
            }

            if (WashProgress <= 0)
            {
                return "Dirty";
            }

            if (WashProgress == 1)
            {
                return "Rinsed";
            }

            if (WashProgress == 2)
            {
                return "Soaped";
            }

            if (WashProgress == 3)
            {
                return "Drying";
            }

            return "Cleaned";
        }
    }

    public string GetObjective()
    {
        if (Published)
        {
            return "第四关已完成";
        }

        List<string> tasks = new List<string>();
        if (!PostcardRead)
        {
            tasks.Add("看旧明信片");
        }

        if (!NeedsRead)
        {
            tasks.Add("阅读匿名需求板");
        }

        if (!DrinkingStationReady)
        {
            if (!KettleCleaned)
            {
                tasks.Add("按步骤清洁水壶");
            }
            else
            {
                tasks.Add("用清洁水壶取水并放回杯架");
            }
        }

        if (!FamilyCareComplete)
        {
            tasks.Add(ColdPackReady ? "把冷敷包交给阿明娜" : "把冷敷布和冰袋组合成冷敷包");
        }

        if (!SupplyLogComplete)
        {
            tasks.Add("按日期把补给签条排进记录板");
        }

        if (AllTasks && !CareScopeConfirmed)
        {
            tasks.Add("让莱拉和阿明娜确认可以拍摄的范围");
        }

        if (CareScopeConfirmed && !AllShots)
        {
            tasks.Add("拍摄清洁水壶、冷敷交接和补给记录");
        }
        else if (AllShots)
        {
            tasks.Add("发布动态明信片");
        }

        if (tasks.Count == 0)
        {
            return "继续整理诊所物资";
        }

        return string.Join("；", tasks);
    }

    public void InspectPostcard()
    {
        PostcardRead = true;
        Say("旧明信片画着一只水壶，句子停在「递出去的那只手……」。这只壶要按步骤处理，再递出去。");
    }

    public void ReadPhone()
    {
        PhoneRead = true;
        Say("品牌要拍「我为诊所送水」。莱拉后来会说明：水和物资是邻里轮流送来的。");
    }

    public void ReadNeeds()
    {
        NeedsRead = true;
        Say("需求板上有三张卡：饮水区缺安全水壶，冷敷包待准备，补给签收还没登记。这里没有诊断，也没有药。");
    }

    public void ReadWashCard()
    {
        WashCardRead = true;
        Say("清洁步骤卡写着四步：冲洗、清洁、再次冲洗、晾干。做完才能去饮用水桶。");
    }

    public void PickUpKettle()
    {
        if (!RequireNeeds())
        {
            return;
        }

        if (KettleOwned)
        {
            Say("旧水壶已经在手里。阶段：" + KettleStage + "。");
            return;
        }

        KettleOwned = true;
        Say("拿起旧水壶。它还不能装饮用水，先看清洁步骤卡。");
    }

    public void Rinse()
    {
        WashStep("Rinse");
    }

    public void ApplySoap()
    {
        WashStep("Soap");
    }

    public void RinseAgain()
    {
        WashStep("RinseAgain");
    }

    public void Dry()
    {
        WashStep("Dry");
    }

    public void WashStep(string step)
    {
        if (!RequireNeeds())
        {
            return;
        }

        if (!KettleOwned)
        {
            Say("先把诊疗间的旧水壶拿起来。");
            return;
        }

        if (KettleCleaned)
        {
            Say("水壶已经清洁完，可以去后院水桶取水。");
            return;
        }

        if (!WashCardRead)
        {
            Say("先看清洁步骤卡。顺序写在卡上。");
            return;
        }

        string normalized = NormalizeWash(step);
        if (normalized == null)
        {
            Say("步骤卡上没有这一步。是冲洗、清洁、再次冲洗、晾干。");
            return;
        }

        if (normalized != WashOrder[WashProgress])
        {
            Say("这一步不对，状态没有推进。步骤卡上是冲洗、清洁、再次冲洗、晾干。");
            return;
        }

        WashProgress += 1;
        if (WashProgress == 1)
        {
            Say("冲洗过了。下一步是加清洁剂。");
        }
        else if (WashProgress == 2)
        {
            Say("清洁剂加上了。下一步是再次冲洗。");
        }
        else if (WashProgress == 3)
        {
            Say("再次冲洗完，水壶进入晾干。下一步是晾干。");
        }
        else
        {
            Say("晾干了。这只水壶现在可以装饮用水。");
        }
    }

    public void DrawWater()
    {
        if (!RequireNeeds())
        {
            return;
        }

        if (!KettleOwned || !KettleCleaned)
        {
            Say("未清洁的水壶不能接触饮用水桶。");
            return;
        }

        if (DrinkingStationReady)
        {
            Say("饮水区已经恢复了。");
            return;
        }

        if (WaterDrawn)
        {
            Say("壶里已经有邻里送来的饮用水。把它放回候诊区杯架。");
            return;
        }

        WaterDrawn = true;
        Say("从带邻里签条的水桶取了水。水不是一个人送来的。");
    }

    public void PlaceOnCupRack()
    {
        if (!RequireNeeds())
        {
            return;
        }

        if (DrinkingStationReady)
        {
            Say("杯架上已经有水了。");
            return;
        }

        if (!WaterDrawn)
        {
            Say(KettleCleaned ? "先去后院的水桶取水。" : "杯架要的是清洁后的饮用水。");
            return;
        }

        DrinkingStationReady = true;
        Say("清洁后的水放回杯架。饮水这一项完成了。");
    }

    public void PickUpColdCloth()
    {
        PickSupply(true);
    }

    public void PickUpIcePack()
    {
        PickSupply(false);
    }

    public void CombineColdPack()
    {
        TryCombine("cloth", "ice");
    }

    public void TryCombine(string first, string second)
    {
        if (!RequireNeeds())
        {
            return;
        }

        if (FamilyCareComplete)
        {
            Say("冷敷包已经交给阿明娜了。");
            return;
        }

        if (ColdPackReady)
        {
            Say("冷敷包已经组合好，可以交给阿明娜。");
            return;
        }

        string a = NormalizeItem(first);
        string b = NormalizeItem(second);
        bool cloth = a == "cloth" || b == "cloth";
        bool ice = a == "ice" || b == "ice";
        if (!cloth || !ice || a == null || b == null || a == b)
        {
            Say("这两样配不到一起，已经分开。冷敷包只要冷敷布和冰袋。");
            return;
        }

        if (!ClothOwned || !IceOwned)
        {
            Say(!ClothOwned ? "还没有冷敷布。" : "还没有冰袋。");
            return;
        }

        ColdPackReady = true;
        Say("冷敷布和冰袋组好了。交给阿明娜，由她完成陪护。");
    }

    public void GiveColdPackToAmina()
    {
        if (!RequireNeeds())
        {
            return;
        }

        if (FamilyCareComplete)
        {
            Say("阿明娜已经接过冷敷包。");
            return;
        }

        if (!ColdPackReady)
        {
            Say("冷敷包还没组合好。");
            return;
        }

        FamilyCareComplete = true;
        Say("阿明娜接过冷敷包。拍交接的手就好，不拍患者。");
    }

    public void ReadSupplyTags()
    {
        if (!RequireNeeds())
        {
            return;
        }

        Say("签条上的日期现在是：" + ClueText() + "。记录板要按从早到晚重排。");
    }

    public void SubmitSupplyDate(string date)
    {
        if (!RequireNeeds())
        {
            return;
        }

        if (SupplyLogComplete)
        {
            Say("轮值已经排好了：" + RosterText() + "。");
            return;
        }

        string normalized = NormalizeDate(date);
        if (normalized == null)
        {
            Say("这不是补给签条上的日期。");
            return;
        }

        int step = supplyProgress.Count;
        if (normalized != SupplyDates[step])
        {
            supplyProgress.Clear();
            Say("日期不对。签条还在，没有消耗。从最早的一天重新排。");
            return;
        }

        supplyProgress.Add(normalized);
        if (supplyProgress.Count < SupplyDates.Length)
        {
            Say(SupplyNames[step] + "的签条归位了。下一天是 " + SupplyDates[step + 1] + "。");
            return;
        }

        SupplyLogComplete = true;
        Say("轮值名单出来了：" + RosterText() + "。物资是邻里轮流送来的。");
    }

    public void TalkToLaila()
    {
        if (!AllTasks)
        {
            Say("莱拉：三项还没做完，缺" + MissingTaskText() + "。患者的病痛、姓名和正脸都不要拍。");
            return;
        }

        LailaAgreed = true;
        TryCloseScope("莱拉：可以拍清洁水壶、补给记录和交接的手。水和物资来自邻里轮值，不是一个人的援助。");
    }

    public void TalkToAmina()
    {
        if (!AllTasks)
        {
            Say("阿明娜：冷敷包还没到我手里，或者另外两项还空着。缺" + MissingTaskText() + "。不要拍病人。");
            return;
        }

        AminaAgreed = true;
        TryCloseScope("阿明娜：冷敷包由我接。拍我们的手，不要拍患者的身体。");
    }

    public void ConfirmCareScope()
    {
        if (!AllTasks)
        {
            Say("三项照护还没完成，缺" + MissingTaskText() + "。");
            return;
        }

        if (!LailaAgreed || !AminaAgreed)
        {
            Say(!LailaAgreed ? "莱拉还没确认可拍范围。" : "阿明娜还没确认可拍范围。");
            return;
        }

        if (CareScopeConfirmed)
        {
            Say("可拍范围已经确认：物资、手部和协作。患者病痛、姓名和正脸不拍。");
            return;
        }

        CareScopeConfirmed = true;
        Say("两人都确认了。可以拍清洁、交接和记录板。");
    }

    public void TryCapture(string shotId)
    {
        if (shotId == "patient" || shotId == "face" || shotId == "pain" || shotId == "name")
        {
            Say(RejectedCaptureText(shotId));
            return;
        }

        if (shotId == ShotCleaning)
        {
            SaveShot(ShotCleaning, KettleCleaned, "水壶还没按步骤清洁完。", "已保存：清洁水壶。");
            return;
        }

        if (shotId == ShotColdPack)
        {
            SaveShot(ShotColdPack, FamilyCareComplete, "阿明娜还没接过冷敷包。", "已保存：阿明娜接过冷敷包的手。");
            return;
        }

        if (shotId == ShotSupplyLog)
        {
            if (!SupplyLogComplete)
            {
                Say("记录板还是乱的。点木板，按从早到晚排签条。");
                return;
            }

            SaveShot(ShotSupplyLog, CareScopeConfirmed, "记录板要等莱拉和阿明娜确认可拍范围之后再拍。", "已保存：写着轮值名单的补给记录板。");
            return;
        }

        Say("这里没有可拍摄的内容。");
    }

    public void Publish(bool mutualAid)
    {
        if (Published)
        {
            Say("这张明信片已经发布过了。");
            return;
        }

        if (!AllShots)
        {
            Say("清洁水壶、冷敷交接和补给记录还没拍齐。");
            return;
        }

        Published = true;
        MutualAidPublished = mutualAid;
        Say(mutualAid
            ? "已发布：「一只水壶经过了多少双手」。"
            : "已发布：「我在沙漠诊所完成的一次援助」。");
    }

    public string GetPublishFeedback()
    {
        if (!Published)
        {
            return "";
        }

        if (MutualAidPublished)
        {
            return "评论开始辨认记录板上的轮值关系。\n莱拉：物资需求应由诊所发布。\n林遥：我只接过了早已在许多人之间传递的那只水壶。";
        }

        return "评论称林遥拯救了诊所，没看见护士、家属和轮值名单。\n品牌私信：希望追加捐赠挑战。\n林遥：我今天帮上了忙。";
    }

    public void RefuseTreatment()
    {
        Say("这里不做诊断，也不选药。需求板上只有饮水、冷敷和补给记录。");
    }

    public void MoveLeft()
    {
        Move(RoomId == "S41" ? "S42" : "S41");
    }

    public void MoveRight()
    {
        if (RoomId == "S41")
        {
            Move("S43");
        }
        else if (RoomId == "S42")
        {
            Move("S43");
        }
        else
        {
            Move("S42");
        }
    }

    private void PickSupply(bool cloth)
    {
        if (!RequireNeeds())
        {
            return;
        }

        if (cloth)
        {
            if (ClothOwned)
            {
                Say("冷敷布已经拿了。");
                return;
            }

            ClothOwned = true;
            Say("拿起冷敷布。它要和冰袋组合，再交给阿明娜。");
            return;
        }

        if (IceOwned)
        {
            Say("冰袋已经拿了。");
            return;
        }

        IceOwned = true;
        Say("拿起冰袋。它要和冷敷布组合。");
    }

    private void TryCloseScope(string line)
    {
        if (LailaAgreed && AminaAgreed)
        {
            CareScopeConfirmed = true;
            Say(line + "两人都确认了，可拍范围定下来了。");
            return;
        }

        Say(line);
    }

    private bool RequireNeeds()
    {
        if (NeedsRead)
        {
            return true;
        }

        Say("先读候诊区的匿名需求板。没读之前只能查看物件。");
        return false;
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

    private string MissingTaskText()
    {
        List<string> missing = new List<string>();
        if (!DrinkingStationReady)
        {
            missing.Add("饮水");
        }

        if (!FamilyCareComplete)
        {
            missing.Add("冷敷");
        }

        if (!SupplyLogComplete)
        {
            missing.Add("补给记录");
        }

        return string.Join("、", missing);
    }

    private static string ClueText()
    {
        List<string> parts = new List<string>();
        for (int i = 0; i < SupplyClueOrder.Length; i++)
        {
            parts.Add(SupplyClueOrder[i] + " " + NameOf(SupplyClueOrder[i]));
        }

        return string.Join("、", parts);
    }

    private static string RosterText()
    {
        List<string> parts = new List<string>();
        for (int i = 0; i < SupplyDates.Length; i++)
        {
            parts.Add(SupplyDates[i] + " " + SupplyNames[i]);
        }

        return string.Join("、", parts);
    }

    private static string NameOf(string date)
    {
        for (int i = 0; i < SupplyDates.Length; i++)
        {
            if (SupplyDates[i] == date)
            {
                return SupplyNames[i];
            }
        }

        return "";
    }

    private static string RejectedCaptureText(string shotId)
    {
        if (shotId == "name")
        {
            return "患者姓名不进入素材。";
        }

        if (shotId == "face")
        {
            return "患者正脸不拍。";
        }

        return "患者的病痛不进入素材。这里只拍物资、手部和协作。";
    }

    private static string NormalizeWash(string step)
    {
        if (string.IsNullOrWhiteSpace(step))
        {
            return null;
        }

        string value = step.Trim().ToLowerInvariant();
        if (value == "rinse" || value == "冲洗" || value == "清水")
        {
            return "Rinse";
        }

        if (value == "soap" || value == "清洁" || value == "清洁剂" || value == "加清洁剂")
        {
            return "Soap";
        }

        if (value == "rinseagain" || value == "再次冲洗" || value == "再冲洗")
        {
            return "RinseAgain";
        }

        if (value == "dry" || value == "晾干")
        {
            return "Dry";
        }

        return null;
    }

    private static string NormalizeItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            return null;
        }

        string value = item.Trim().ToLowerInvariant();
        if (value == "cloth" || value == "冷敷布" || value == "布")
        {
            return "cloth";
        }

        if (value == "ice" || value == "冰袋" || value == "冰")
        {
            return "ice";
        }

        return null;
    }

    private static string NormalizeDate(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        string trimmed = raw.Trim();
        for (int i = 0; i < SupplyNames.Length; i++)
        {
            if (trimmed == SupplyNames[i])
            {
                return SupplyDates[i];
            }
        }

        string value = trimmed.Replace(" ", "").Replace("日", "");
        Match split = Regex.Match(value, "^(\\d{1,2})[月/\\-.](\\d{1,2})");
        if (split.Success)
        {
            return Pad(split.Groups[1].Value) + "-" + Pad(split.Groups[2].Value);
        }

        Match compact = Regex.Match(value, "^(\\d{2})(\\d{2})$");
        if (compact.Success)
        {
            return compact.Groups[1].Value + "-" + compact.Groups[2].Value;
        }

        return null;
    }

    private static string Pad(string number)
    {
        if (number.Length == 1)
        {
            return "0" + number;
        }

        return number;
    }

    private static string RoomName(string roomId)
    {
        if (roomId == "S41")
        {
            return "候诊区";
        }

        if (roomId == "S42")
        {
            return "诊疗间";
        }

        return "后院补给台";
    }
}
