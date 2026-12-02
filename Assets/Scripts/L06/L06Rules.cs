using System;
using System.Collections.Generic;

// L06《寄给远方的人》的规则。界面同学调用这些方法，并读取属性和 LastMessage。
// 六格从左到右、从上到下对应前五关再加邮袋：柠檬杯、缝纫盒、画笔、水壶、录音带、邮袋。
// 五张便签只配前五件物件，配错弹回。邮袋没有当事人便签。
// 盖章和专题改名是唯一收束。专题只接受「寄给远方的人」，不设爆款合集结局。
public class L06Rules
{
    public const string Lemon = "lemon";
    public const string Sewing = "sewing";
    public const string Brush = "brush";
    public const string Kettle = "kettle";
    public const string Tape = "tape";
    public const string Postbag = "postbag";
    public const string SeriesTitle = "寄给远方的人";
    public const string ShotCards = "cards";
    public const string ShotNotes = "notes";
    public const string ShotStamp = "stamp";

    public static readonly string[] CardOrder = { Lemon, Sewing, Brush, Kettle, Tape, Postbag };
    public static readonly string[] NoteOrder = { Lemon, Sewing, Brush, Kettle, Tape };

    private readonly string[] slots = { "", "", "", "", "", "" };
    private readonly Dictionary<string, string> noteMatch = new Dictionary<string, string>();
    private readonly HashSet<string> shots = new HashSet<string>();

    public event Action Changed;

    public string RoomId { get; private set; } = "S61";
    public string LastMessage { get; private set; } = "";

    public bool PostcardRead { get; private set; }
    public bool PhoneRead { get; private set; }
    public bool CardsPlaced { get; private set; }
    public bool NotesMatched { get; private set; }
    public bool CoSignatureApplied { get; private set; }
    public bool SeriesRenamed { get; private set; }
    public bool FormFilled { get; private set; }
    public bool Mailed { get; private set; }
    public bool TriedBrandVoice { get; private set; }
    public bool Published { get; private set; }

    public int CardCount => CountSlots();
    public bool HasCardsShot => shots.Contains(ShotCards);
    public bool HasNotesShot => shots.Contains(ShotNotes);
    public bool HasStampShot => shots.Contains(ShotStamp);
    public bool AllShots => HasCardsShot && HasNotesShot && HasStampShot;
    public bool CanPublish => Mailed && AllShots && !Published;
    public IReadOnlyList<string> Slots => slots;

    public string GetObjective()
    {
        if (Published)
        {
            return "第六关已完成";
        }

        List<string> tasks = new List<string>();
        if (!PostcardRead)
        {
            tasks.Add("看第六张旧明信片");
        }

        if (!CardsPlaced)
        {
            tasks.Add("把六张卡片放进对应的格子");
        }

        if (!NotesMatched)
        {
            tasks.Add("把五张便签和前五关物件配对");
        }

        if (!CoSignatureApplied)
        {
            tasks.Add("盖上共同署名章");
        }
        else if (!SeriesRenamed)
        {
            tasks.Add("把专题改成「寄给远方的人」");
        }
        else if (!Mailed)
        {
            tasks.Add(FormFilled ? "把六张卡片装进邮袋" : "填写邮政单");
        }

        if ((CardsPlaced && !HasCardsShot) || (NotesMatched && !HasNotesShot) || (CoSignatureApplied && !HasStampShot))
        {
            tasks.Add("拍摄已经完成的卡片、配对或盖章");
        }

        if (Mailed && AllShots)
        {
            tasks.Add("以共同署名发布");
        }

        if (tasks.Count == 0)
        {
            return "继续装配这六张明信片";
        }

        return string.Join("；", tasks);
    }

    public void InspectPostcard()
    {
        PostcardRead = true;
        Say("第六张旧明信片画着邮袋，句子停在「远方不是……」。桌上有六张卡片、五件物件和五张便签。");
    }

    public void ReadPhone()
    {
        PhoneRead = true;
        Say("品牌反复催「六关爆款合集」。这一关不按合集口径寄出。");
    }

    public void PlaceCard(string cardId, int slot)
    {
        if (!PostcardRead)
        {
            Say("先看第六张旧明信片。现在只能翻看冲印好的照片。");
            return;
        }

        if (CardsPlaced)
        {
            Say("六张卡片都在格子上了。");
            return;
        }

        if (slot < 1 || slot > CardOrder.Length)
        {
            Say("档案板只有 1 到 6 格。");
            return;
        }

        string card = NormalizeCard(cardId);
        if (card == null)
        {
            Say("这张不属于这一格。");
            return;
        }

        int home = SlotOf(card);
        if (FindSlot(card) > 0)
        {
            Say("这张已经在第 " + FindSlot(card) + " 格。");
            return;
        }

        if (slots[slot - 1].Length > 0)
        {
            Say("这一格已经有卡片了。");
            return;
        }

        if (home != slot)
        {
            Say(CardName(card) + "要放在" + SlotPlace(home) + "。");
            return;
        }

        slots[slot - 1] = card;
        if (CountSlots() < CardOrder.Length)
        {
            Say(CardName(card) + "放进第 " + slot + " 格。还差 " + (CardOrder.Length - CountSlots()) + " 张。");
            return;
        }

        CardsPlaced = true;
        Say("六张卡片都归位了。可以给前五件物件配当事人便签。");
    }

    public void MatchNote(string noteId, string objectId)
    {
        if (!PostcardRead)
        {
            Say("先看第六张旧明信片。现在只能翻看冲印好的照片。");
            return;
        }

        if (!CardsPlaced)
        {
            Say("六张卡片还没归位，便签先不配对。");
            return;
        }

        if (NotesMatched)
        {
            Say("五张便签都配对完了。");
            return;
        }

        string note = NormalizeCard(noteId);
        string item = NormalizeCard(objectId);
        if (note == Postbag || item == Postbag)
        {
            Say("邮袋是这一关自己的，没有当事人便签。便签弹回去了。");
            return;
        }

        if (note == null || item == null || !IsNoteItem(note) || !IsNoteItem(item))
        {
            Say("对不上，便签弹回去了。");
            return;
        }

        if (noteMatch.ContainsKey(note))
        {
            Say("这张便签已经配对了。");
            return;
        }

        if (IsItemUsed(item))
        {
            Say("这个物件已经有便签了。");
            return;
        }

        if (note != item)
        {
            Say("对不上，便签弹回去了。");
            return;
        }

        noteMatch[note] = item;
        if (noteMatch.Count < NoteOrder.Length)
        {
            Say(CardName(note) + "的背面确认了：" + BackText(note) + "还剩 " + (NoteOrder.Length - noteMatch.Count) + " 张。");
            return;
        }

        NotesMatched = true;
        Say(CardName(note) + "的背面确认了：" + BackText(note) + "五张都配对完，印章可以用了。");
    }

    public void Stamp()
    {
        if (!NotesMatched)
        {
            Say("五张便签还没配对，印章盖不下去。");
            return;
        }

        if (CoSignatureApplied)
        {
            Say("共同署名已经盖上了。");
            return;
        }

        CoSignatureApplied = true;
        Say("六张卡片都盖上了共同署名。专题可以改名。");
    }

    public void RenameSeries(string name)
    {
        if (!CoSignatureApplied)
        {
            Say("先盖上共同署名，再改专题名。");
            return;
        }

        if (SeriesRenamed)
        {
            Say("专题已经是「" + SeriesTitle + "」。");
            return;
        }

        string cleaned = CleanTitle(name);
        if (cleaned == "六关爆款合集" || cleaned == "爆款合集")
        {
            TriedBrandVoice = true;
            Say("这个名字是合集口径。专题只改成「" + SeriesTitle + "」。");
            return;
        }

        if (cleaned != SeriesTitle && cleaned != "共同署名")
        {
            Say("专题只有一个名字：「" + SeriesTitle + "」。");
            return;
        }

        SeriesRenamed = true;
        Say("专题改成了「" + SeriesTitle + "」。可以填写邮政单。");
    }

    public void FillPostalForm()
    {
        if (!SeriesRenamed)
        {
            Say("邮政单要等专题改成「" + SeriesTitle + "」再写。");
            return;
        }

        if (FormFilled)
        {
            Say("邮政单已经写给「" + SeriesTitle + "」。");
            return;
        }

        FormFilled = true;
        Say("邮政单写给「" + SeriesTitle + "」。六张卡片可以装进邮袋。");
    }

    public void PackMail()
    {
        if (!FormFilled)
        {
            Say(SeriesRenamed ? "先填写邮政单。" : "卡片还不能寄出。先完成署名和改名。");
            return;
        }

        if (Mailed)
        {
            Say("邮袋已经装好了。");
            return;
        }

        Mailed = true;
        Say("六张共同署名的明信片装进邮袋，寄给远方的人。");
    }

    public bool IsCardPlaced(string cardId)
    {
        string card = NormalizeCard(cardId);
        return card != null && FindSlot(card) > 0;
    }

    public bool IsNoteMatched(string noteId)
    {
        string note = NormalizeCard(noteId);
        return note != null && noteMatch.ContainsKey(note);
    }

    public void TryCapture(string shotId)
    {
        if (shotId == "face")
        {
            Say("结局里不出现新的人物正脸。");
            return;
        }

        if (shotId == ShotCards)
        {
            SaveShot(ShotCards, CardsPlaced, "六张卡片还没到齐。", "已保存：六张卡片并置。");
            return;
        }

        if (shotId == ShotNotes)
        {
            SaveShot(ShotNotes, NotesMatched, "便签还没配对完。", "已保存：便签和物件的配对。");
            return;
        }

        if (shotId == ShotStamp)
        {
            SaveShot(ShotStamp, CoSignatureApplied, "共同署名还没盖上。", "已保存：盖章的手。");
            return;
        }

        Say("这里没有可拍摄的内容。");
    }

    public void Publish(bool coSigned)
    {
        if (Published)
        {
            Say("这六张明信片已经寄出并发布了。");
            return;
        }

        if (!coSigned)
        {
            TriedBrandVoice = true;
            Say("合集口径不能作为这一关的结局。" + GetBrandFeedback());
            return;
        }

        if (!Mailed || !AllShots)
        {
            Say(!Mailed ? "还没装袋寄出。" : "六张卡片、便签配对和盖章的手还没拍齐。");
            return;
        }

        Published = true;
        Say("已发布：「寄给远方的人」。");
    }

    public string GetPublishFeedback()
    {
        if (!Published)
        {
            return "";
        }

        return "当事人先后转发，并补写了背面。\n评论开始讨论记录者和被记录者。\n品牌认为不够爆。\n林遥：这六张卡上有六个人的名字。";
    }

    public string GetBrandFeedback()
    {
        return "若按合集发出去，播放量会很高，评论会问下一站去哪，五位当事人无人转发。品牌会提议做成系列。这一关不走那条结局。";
    }

    public void MoveLeft()
    {
        Move(RoomId == "S61" ? "S62" : "S61");
    }

    public void MoveRight()
    {
        if (RoomId == "S61")
        {
            Move("S63");
        }
        else if (RoomId == "S62")
        {
            Move("S63");
        }
        else
        {
            Move("S62");
        }
    }

    private int CountSlots()
    {
        int count = 0;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].Length > 0)
            {
                count += 1;
            }
        }

        return count;
    }

    private int FindSlot(string card)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == card)
            {
                return i + 1;
            }
        }

        return 0;
    }

    private static string SlotPlace(int slot)
    {
        if (slot == 1) return "上排左边";
        if (slot == 2) return "上排中间";
        if (slot == 3) return "上排右边";
        if (slot == 4) return "下排左边";
        if (slot == 5) return "下排中间";
        return "下排右边";
    }

    private static int SlotOf(string card)
    {
        for (int i = 0; i < CardOrder.Length; i++)
        {
            if (CardOrder[i] == card)
            {
                return i + 1;
            }
        }

        return 0;
    }

    private bool IsItemUsed(string item)
    {
        foreach (string paired in noteMatch.Values)
        {
            if (paired == item)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsNoteItem(string card)
    {
        for (int i = 0; i < NoteOrder.Length; i++)
        {
            if (NoteOrder[i] == card)
            {
                return true;
            }
        }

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

    private static string BackText(string note)
    {
        if (note == Lemon)
        {
            return "女主人写：水回到杯子里，是为了继续招待。";
        }

        if (note == Sewing)
        {
            return "萨拉写：这些东西是我自己搬过去的。";
        }

        if (note == Brush)
        {
            return "娜迪娅写：申请里的话，由我来写。";
        }

        if (note == Kettle)
        {
            return "莱拉写：这只壶在很多人手里传递。";
        }

        return "优素福写：请先听完。";
    }

    private static string CardName(string card)
    {
        if (card == Lemon)
        {
            return "柠檬杯";
        }

        if (card == Sewing)
        {
            return "缝纫盒";
        }

        if (card == Brush)
        {
            return "画笔";
        }

        if (card == Kettle)
        {
            return "水壶";
        }

        if (card == Tape)
        {
            return "录音带";
        }

        return "邮袋";
    }

    private static string CleanTitle(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "";
        }

        return name.Trim().Replace("「", "").Replace("」", "").Replace("\"", "").Replace(" ", "");
    }

    private static string NormalizeCard(string cardId)
    {
        if (string.IsNullOrWhiteSpace(cardId))
        {
            return null;
        }

        string value = cardId.Trim().ToLowerInvariant();
        if (value == "lemon" || value == "柠檬" || value == "柠檬杯" || value == "1")
        {
            return Lemon;
        }

        if (value == "sewing" || value == "缝纫" || value == "缝纫盒" || value == "2")
        {
            return Sewing;
        }

        if (value == "brush" || value == "画笔" || value == "笔" || value == "3")
        {
            return Brush;
        }

        if (value == "kettle" || value == "水壶" || value == "4")
        {
            return Kettle;
        }

        if (value == "tape" || value == "录音带" || value == "磁带" || value == "5")
        {
            return Tape;
        }

        if (value == "postbag" || value == "邮袋" || value == "6")
        {
            return Postbag;
        }

        return null;
    }

    private static string RoomName(string roomId)
    {
        if (roomId == "S61")
        {
            return "档案室";
        }

        if (roomId == "S62")
        {
            return "冲印间";
        }

        return "夜里的寄件台";
    }
}
