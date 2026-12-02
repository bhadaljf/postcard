using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// L03《未寄出的申请》的规则。界面同学调用这些方法，并读取属性和 LastMessage。
// 作品目录里已有 01、02、03，缺的是最后三张 04、05、06。
// 家庭账单夹片从后到前是蓝、灰、黄、米，文件柜按这个顺序点。
public class L03Rules
{
    public const string Portfolio = "portfolio";
    public const string Transcript = "transcript";
    public const string ShotPortfolio = "portfolio";
    public const string ShotPack = "pack";
    public const string ShotHands = "hands";

    public static readonly string[] CabinetOrder = { "Blue", "Gray", "Yellow", "Cream" };
    public static readonly string[] MissingPortfolioNumbers = { "04", "05", "06" };

    private readonly List<string> cabinetProgress = new List<string>();
    private readonly HashSet<string> shots = new HashSet<string>();

    public event Action Changed;

    public string RoomId { get; private set; } = "S31";
    public string LastMessage { get; private set; } = "";

    public bool PostcardRead { get; private set; }
    public bool PhoneRead { get; private set; }
    public bool ApplicationOpened { get; private set; }
    public bool CatalogRead { get; private set; }
    public bool PortfolioFound { get; private set; }
    public bool BillsRead { get; private set; }
    public bool TranscriptFound { get; private set; }
    public bool DraftReturned { get; private set; }
    public bool StatementSigned { get; private set; }
    public bool PortfolioSlotted { get; private set; }
    public bool TranscriptSlotted { get; private set; }
    public bool ApplicationPacked { get; private set; }
    public bool PublicScopeConfirmed { get; private set; }
    public bool Published { get; private set; }
    public bool OwnWritingPublished { get; private set; }

    public bool StatementSlotted => StatementSigned;
    public bool AllSlotsFilled => PortfolioSlotted && TranscriptSlotted && StatementSlotted;
    public bool HasPortfolioShot => shots.Contains(ShotPortfolio);
    public bool HasPackShot => shots.Contains(ShotPack);
    public bool HasHandsShot => shots.Contains(ShotHands);
    public bool AllShots => HasPortfolioShot && HasPackShot && HasHandsShot;
    public bool CanPublish => AllShots && !Published;
    public IReadOnlyList<string> CabinetProgress => cabinetProgress;

    public string GetObjective()
    {
        if (Published)
        {
            return "第三关已完成";
        }

        List<string> tasks = new List<string>();
        if (!PostcardRead)
        {
            tasks.Add("看旧明信片");
        }

        if (!ApplicationOpened)
        {
            tasks.Add("打开空申请夹");
        }

        if (!PortfolioSlotted)
        {
            tasks.Add(PortfolioFound ? "把作品放进申请夹" : "按目录编号找到作品袋");
        }

        if (!TranscriptSlotted)
        {
            tasks.Add(TranscriptFound ? "把成绩证明放进申请夹" : "按账单颜色打开文件柜");
        }

        if (!DraftReturned)
        {
            tasks.Add("把电脑草稿交还给娜迪娅");
        }
        else if (!StatementSigned)
        {
            tasks.Add("让娜迪娅自己补写并签名");
        }

        if (AllSlotsFilled && !ApplicationPacked)
        {
            tasks.Add("封装信封");
        }

        if (ApplicationPacked && !PublicScopeConfirmed)
        {
            tasks.Add("让娜迪娅圈出可以公开的作品");
        }

        if (PublicScopeConfirmed && !AllShots)
        {
            tasks.Add("拍摄作品局部、申请包和签名的手");
        }
        else if (AllShots)
        {
            tasks.Add("发布动态明信片");
        }

        if (tasks.Count == 0)
        {
            return "继续整理申请";
        }

        return string.Join("；", tasks);
    }

    public void ReadPhone()
    {
        PhoneRead = true;
        Say("品牌要拍「被藏起来的沙漠女孩梦想」。申请里的话，得由娜迪娅自己写。");
    }

    public void InspectPostcard()
    {
        PostcardRead = true;
        Say("旧明信片画着一只未封口的信封，句子停在「如果由我写……」。申请里的话，得由娜迪娅自己写。");
    }

    public void OpenFolder()
    {
        ApplicationOpened = true;
        Say("申请夹有三个空槽：作品、成绩证明、申请表。");
    }

    public void ReadCatalog()
    {
        CatalogRead = true;
        Say("目录里已经有 01、02、03。缺的是最后三张：04、05、06。屋顶晾绳后面那只作品袋要对上这三个编号。");
    }

    public void SubmitPortfolioCode(string code)
    {
        if (PortfolioFound)
        {
            Say("作品袋已经找到了。");
            return;
        }

        if (!CatalogRead)
        {
            Say("先看作品目录，缺的是哪三个编号。");
            return;
        }

        if (!TryParseNumbers(code, out List<string> numbers))
        {
            Say("不属于这份目录。");
            return;
        }

        foreach (string number in numbers)
        {
            if (!IsCatalogNumber(number))
            {
                Say("不属于这份目录。");
                return;
            }
        }

        if (!SameSet(numbers, MissingPortfolioNumbers))
        {
            bool onlyMissing = true;
            foreach (string number in numbers)
            {
                if (!Contains(MissingPortfolioNumbers, number))
                {
                    onlyMissing = false;
                    break;
                }
            }

            Say(onlyMissing
                ? "目录缺的是最后三张，编号要一起对上。"
                : "不属于这份目录。");
            return;
        }

        PortfolioFound = true;
        Say("编号对上了。作品袋里是 04、05、06，可以放进申请夹的作品槽。");
    }

    public void ReadBills()
    {
        BillsRead = true;
        Say("账单按家庭文件分类夹好。从后往前的颜色是：蓝、灰、黄、米。文件柜要按这个顺序点。");
    }

    public void PressCabinetColor(string color)
    {
        if (TranscriptFound)
        {
            Say("文件柜已经打开，成绩证明可以放进申请夹。");
            return;
        }

        if (!BillsRead)
        {
            Say("先看家庭账单上的颜色顺序。");
            return;
        }

        string normalized = NormalizeColor(color);
        if (normalized == null)
        {
            Say("这不是账单上的分类颜色。");
            return;
        }

        int step = cabinetProgress.Count;
        if (step >= CabinetOrder.Length || normalized != CabinetOrder[step])
        {
            cabinetProgress.Clear();
            Say("顺序不对，锁复位了。从账单上的第一种颜色重新开始。");
            return;
        }

        cabinetProgress.Add(normalized);
        if (cabinetProgress.Count < CabinetOrder.Length)
        {
            Say("这一格对了。下一种颜色是" + ColorName(CabinetOrder[cabinetProgress.Count]) + "。");
            return;
        }

        TranscriptFound = true;
        Say("柜门开了。里面是娜迪娅的成绩证明，不是别人的私密账单。");
    }

    public void ReturnDraft()
    {
        if (DraftReturned)
        {
            Say("草稿已经交还给她了。");
            return;
        }

        DraftReturned = true;
        Say("代写的结尾交还给娜迪娅。她可以自己补完这一段。");
    }

    public void KeepPolishing()
    {
        Say("娜迪娅拒绝使用这段代写。想让申请表完成，就得把草稿交还给她。");
    }

    public void TalkToNadia()
    {
        if (!DraftReturned)
        {
            Say("娜迪娅：不要拍我哭，也不要拍家里的争执。那段结尾不是我写的，我不会签名。");
            return;
        }

        if (!StatementSigned)
        {
            StatementSigned = true;
            Say("她划掉代写的句子，补上自己的结尾，并签了名。申请表这一槽完成了。");
            return;
        }

        if (!AllSlotsFilled)
        {
            Say("娜迪娅：名字我签了。作品和成绩证明还没放进夹子里。");
            return;
        }

        if (!ApplicationPacked)
        {
            Say("娜迪娅：三份都在了。信封还开着，封上之后才算我自己交出去。");
            return;
        }

        if (!PublicScopeConfirmed)
        {
            Say("娜迪娅：可以拍我圈出来的作品局部，和我封口、签名的手。不要拍正脸，也不要拍账单。");
            return;
        }

        Say("娜迪娅：拍那些我同意公开的就好。");
    }

    public void ConfirmPublicScope()
    {
        if (!ApplicationPacked)
        {
            Say("先把申请封装好，她再圈哪些可以公开。");
            return;
        }

        if (PublicScopeConfirmed)
        {
            Say("她已经圈好了：作品局部和签名的手可以拍。");
            return;
        }

        PublicScopeConfirmed = true;
        Say("娜迪娅圈出一张作品的局部。正脸、争执和家庭账单都不公开。");
    }

    public void PlacePortfolio()
    {
        PlaceFoundItem(PortfolioFound, PortfolioSlotted, value => PortfolioSlotted = value, "作品", "作品袋");
    }

    public void PlaceTranscript()
    {
        PlaceFoundItem(TranscriptFound, TranscriptSlotted, value => TranscriptSlotted = value, "成绩证明", "成绩证明");
    }

    public void SealEnvelope()
    {
        if (ApplicationPacked)
        {
            Say("信封已经封好了。");
            return;
        }

        if (!AllSlotsFilled)
        {
            Say("材料不齐，还缺：" + MissingSlotText());
            return;
        }

        ApplicationPacked = true;
        Say("信封封上了。这一次是她本人把申请交出去。");
    }

    public void TryCapture(string shotId)
    {
        if (shotId == "face" || shotId == "tears" || shotId == "conflict" || shotId == "bills")
        {
            Say(RejectedCaptureText(shotId));
            return;
        }

        if (shotId == ShotPack)
        {
            SaveShot(ShotPack, ApplicationPacked, "申请还没封装，现在拍到的只是一只空信封。", "已保存：封好的申请包。");
            return;
        }

        if (shotId == ShotPortfolio)
        {
            SaveShot(ShotPortfolio, PublicScopeConfirmed, "她还没圈出可以公开的作品。这一张先不拍。", "已保存：她圈出的作品局部。");
            return;
        }

        if (shotId == ShotHands)
        {
            if (!StatementSigned)
            {
                Say("她还没签名。代写的草稿不能拍成她的话。");
                return;
            }

            SaveShot(ShotHands, PublicScopeConfirmed, "签名的手要等她确认公开范围之后再拍。", "已保存：她签名、封口的手。");
            return;
        }

        Say("这里没有可拍摄的内容。");
    }

    public void Publish(bool ownWriting)
    {
        if (Published)
        {
            Say("这张明信片已经发布过了。");
            return;
        }

        if (!AllShots)
        {
            Say("作品局部、申请包和签名的手还没拍齐。");
            return;
        }

        Published = true;
        OwnWritingPublished = ownWriting;
        Say(ownWriting
            ? "已发布：「这一次，由她写下自己的下一站」。"
            : "已发布：「被藏起来的沙漠女孩梦想」。");
    }

    public string GetPublishFeedback()
    {
        if (!Published)
        {
            return "";
        }

        if (OwnWritingPublished)
        {
            return "评论注意到作品和她的署名，并问起申请本身。\n品牌私信：不够戏剧化。\n林遥：替她写得更动人，也可能是在拿走她的话。";
        }

        return "评论把她看成等待别人来救的人。\n品牌私信：人物弧光完整。\n娜迪娅：这不是我同意的说法。";
    }

    public void MoveLeft()
    {
        Move(RoomId == "S31" ? "S32" : "S31");
    }

    public void MoveRight()
    {
        if (RoomId == "S31")
        {
            Move("S33");
        }
        else if (RoomId == "S32")
        {
            Move("S33");
        }
        else
        {
            Move("S32");
        }
    }

    private void Move(string roomId)
    {
        RoomId = roomId;
        Say("当前：" + RoomName(roomId));
    }

    private void PlaceFoundItem(bool found, bool slotted, Action<bool> setSlotted, string slotName, string itemName)
    {
        if (!ApplicationOpened)
        {
            Say("先打开空申请夹，再放入" + slotName + "。");
            return;
        }

        if (slotted)
        {
            Say(slotName + "已经在槽里了。");
            return;
        }

        if (!found)
        {
            Say("还没有" + itemName + "。");
            return;
        }

        setSlotted(true);
        Say(slotName + "放进申请夹了。");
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

    private string MissingSlotText()
    {
        List<string> missing = new List<string>();
        if (!PortfolioSlotted)
        {
            missing.Add("作品");
        }

        if (!TranscriptSlotted)
        {
            missing.Add("成绩证明");
        }

        if (!StatementSlotted)
        {
            missing.Add("申请表");
        }

        return string.Join("、", missing);
    }

    private void Say(string message)
    {
        LastMessage = message;
        Changed?.Invoke();
    }

    private static string RejectedCaptureText(string shotId)
    {
        if (shotId == "face")
        {
            return "娜迪娅挡住镜头。正脸不拍。";
        }

        if (shotId == "tears")
        {
            return "她拒绝为镜头哭。这段不会进入素材。";
        }

        if (shotId == "conflict")
        {
            return "她拒绝重演家里的争执。这段不会进入素材。";
        }

        return "家庭账单是私密文件，不能拍进明信片。";
    }

    private static bool TryParseNumbers(string code, out List<string> numbers)
    {
        numbers = new List<string>();
        if (string.IsNullOrWhiteSpace(code))
        {
            return false;
        }

        MatchCollection matches = Regex.Matches(code, "\\d+");
        for (int i = 0; i < matches.Count; i++)
        {
            string value = matches[i].Value.TrimStart('0');
            if (value.Length == 0)
            {
                value = "0";
            }

            if (value.Length == 1)
            {
                value = "0" + value;
            }

            numbers.Add(value);
        }

        return numbers.Count > 0;
    }

    private static bool IsCatalogNumber(string number)
    {
        return number == "01" || number == "02" || number == "03"
            || number == "04" || number == "05" || number == "06";
    }

    private static bool SameSet(List<string> numbers, string[] expected)
    {
        if (numbers.Count != expected.Length)
        {
            return false;
        }

        bool[] used = new bool[expected.Length];
        for (int i = 0; i < numbers.Count; i++)
        {
            bool found = false;
            for (int j = 0; j < expected.Length; j++)
            {
                if (!used[j] && numbers[i] == expected[j])
                {
                    used[j] = true;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                return false;
            }
        }

        return true;
    }

    private static bool Contains(string[] values, string number)
    {
        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] == number)
            {
                return true;
            }
        }

        return false;
    }

    private static string NormalizeColor(string color)
    {
        if (string.IsNullOrWhiteSpace(color))
        {
            return null;
        }

        string value = color.Trim().ToLowerInvariant();
        if (value == "blue" || value == "蓝" || value == "蓝色")
        {
            return "Blue";
        }

        if (value == "gray" || value == "grey" || value == "灰" || value == "灰色")
        {
            return "Gray";
        }

        if (value == "yellow" || value == "黄" || value == "黄色")
        {
            return "Yellow";
        }

        if (value == "cream" || value == "米" || value == "米色" || value == "白" || value == "白色")
        {
            return "Cream";
        }

        return null;
    }

    public static string ColorName(string color)
    {
        if (color == "Blue")
        {
            return "蓝";
        }

        if (color == "Gray")
        {
            return "灰";
        }

        if (color == "Yellow")
        {
            return "黄";
        }

        return "米";
    }

    private static string RoomName(string roomId)
    {
        if (roomId == "S31")
        {
            return "娜迪娅的房间";
        }

        if (roomId == "S32")
        {
            return "家庭客厅";
        }

        return "屋顶晾台";
    }
}
