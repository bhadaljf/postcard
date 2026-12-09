using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class L06LevelController : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset font;

    private readonly L06Rules rules = new L06Rules();
    private readonly LevelStage stage = new LevelStage();
    private string pendingNote;

    private static readonly string[] Cards = { "lemon", "sewing", "brush", "kettle", "tape", "postbag" };
    private static readonly string[] CardLabels = { "柠檬杯", "缝纫盒", "画笔", "水壶", "录音带", "邮袋" };

    private void Start()
    {
        stage.Boot(font);
        BuildWorld();
        Dictionary<string, Sprite> icons = new Dictionary<string, Sprite>();
        Dictionary<string, string> names = new Dictionary<string, string>();
        for (int i = 0; i < Cards.Length; i++)
        {
            names[Cards[i]] = CardLabels[i];
        }

        stage.BuildHud(Cards, icons, names);
        stage.BuildEditor("六关爆款合集", "寄给远方的人", Publish);
        rules.ReadPhone();
        rules.Changed += Refresh;
        stage.ShowRoom("S61", "档案室");
        stage.Say("先点台灯下那本棕色小册子。左右边缘可以去冲印间和夜里的寄件台。");
        stage.SetObjective(rules.GetObjective());
        stage.SetPhone("品牌催「六关爆款合集」。\n\n☐ 六张卡片\n☐ 便签配对\n☐ 盖章的手");
    }

    private void Update()
    {
        if (!stage.TakeClick(out LevelHotspot hotspot, out bool right))
        {
            return;
        }

        if (right)
        {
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

        if (hotspot.action == "postcard")
        {
            rules.InspectPostcard();
        }
        else if (hotspot.action == "card")
        {
            TakeCard(hotspot.data);
        }
        else if (hotspot.action == "slot")
        {
            Place(int.Parse(hotspot.data));
        }
        else if (hotspot.action == "notes")
        {
            OpenNotes();
        }
        else if (hotspot.action == "stamp")
        {
            UseStamp();
        }
        else if (hotspot.action == "form")
        {
            rules.FillPostalForm();
        }
        else if (hotspot.action == "bag")
        {
            rules.PackMail();
        }
        else if (hotspot.action == "photos")
        {
            stage.Say(rules.PostcardRead ? "晾绳上是前五关留下的照片。" : "先看第六张旧明信片。现在只能翻看这些照片。");
        }
    }

    private void BuildWorld()
    {
        stage.MakeRoom("S61", "L06/Backgrounds/S61_ArchiveRoom_BG");
        stage.MakeRoom("S62", "L06/Backgrounds/S62_PhotoLab_BG");
        stage.MakeRoom("S63", "L06/Backgrounds/S63_NightPost_BG");
        Doors("S61", "S62", "S63");
        Doors("S62", "S61", "S63");
        Doors("S63", "S61", "S62");

        stage.Overlay("S61", "postcard", "L06/Objects/I61_OldPostcard_Postbag", new Vector2(-4.25f, -2.05f), 0.18f, 6, false);
        stage.Hotspot("S61", "postcard", "", "", new Vector2(-4.25f, -2.05f), new Vector2(1.5f, 0.9f));
        stage.Overlay("S61", "board", "L06/Objects/O62_ArchiveBoard_Partial", new Vector2(1.1f, 1.75f), 0.42f, 5, false);
        float[] cardX = { -1.55f, 0.2f, 2.2f };
        float[] slotX = { -1.34f, 1.22f, 3.46f };
        for (int i = 0; i < 6; i++)
        {
            int col = i % 3;
            float cardY = i < 3 ? -1.55f : -2.35f;
            // Keep adjacent cards independently clickable, including the lower row.
            Vector2 cardSize = new Vector2(1.6f, 0.7f);
            stage.Hotspot("S61", "card", Cards[i], "", new Vector2(cardX[col], cardY), cardSize);
            float slotY = i < 3 ? 2.85f : 1.15f;
            stage.Hotspot("S61", "slot", (i + 1).ToString(), "cards", new Vector2(slotX[col], slotY), new Vector2(2.0f, 1.35f));
        }

        stage.Overlay("S61", "notes", "L06/Objects/I63_Notes_Sheet", new Vector2(4.5f, -1.9f), 0.22f, 6, false);
        stage.Hotspot("S61", "notes", "", "notes", new Vector2(4.5f, -1.9f), new Vector2(1.5f, 1.0f));
        stage.Overlay("S61", "stamp", "L06/Objects/O64_CoSignatureStamp", new Vector2(3.25f, -1.1f), 0.18f, 6, false);
        stage.Hotspot("S61", "stamp", "", "stamp", new Vector2(3.25f, -1.1f), new Vector2(1.0f, 1.1f));

        stage.Hotspot("S62", "photos", "", "", new Vector2(-0.9f, 1.35f), new Vector2(13.2f, 2.2f));
        stage.Hotspot("S62", "photos", "", "", new Vector2(-7.7f, 1.35f), new Vector2(2.4f, 2.2f));

        stage.Overlay("S63", "form", "L06/Objects/I66_PostalForm", new Vector2(4.35f, -4.15f), 0.2f, 6, false);
        stage.Hotspot("S63", "form", "", "", new Vector2(4.35f, -4.15f), new Vector2(2.2f, 0.9f));
        stage.Overlay("S63", "bag", "L06/Objects/O65_MailBag", new Vector2(4.95f, -2.45f), 0.32f, 6, false);
        stage.Hotspot("S63", "bag", "", "", new Vector2(4.95f, -2.45f), new Vector2(3.4f, 4.6f));
    }

    private void TakeCard(string card)
    {
        if (!rules.PostcardRead)
        {
            stage.Say("先看第六张旧明信片。现在只能翻看冲印好的照片。");
            return;
        }

        if (rules.IsCardPlaced(card))
        {
            stage.Say("这张已经在档案板上。");
            return;
        }

        if (!stage.Items.Contains(card))
        {
            stage.Hold(card);
        }
        else
        {
            stage.Select(card);
        }

        stage.Say("已拿起" + LabelOf(card) + "。点墙上对应的格子。");
    }

    private void Place(int slot)
    {
        if (string.IsNullOrEmpty(stage.Selected))
        {
            stage.Say("先从桌上拿起一张卡片。");
            return;
        }

        string card = stage.Selected;
        rules.PlaceCard(card, slot);
        if (rules.IsCardPlaced(card))
        {
            stage.Drop(card);
        }
    }

    private void OpenNotes()
    {
        if (!rules.CardsPlaced)
        {
            stage.Say("先把六张卡片放上软木板。放齐后，墨水瓶右边会出现一叠便签。");
            return;
        }

        if (rules.NotesMatched)
        {
            stage.Say("五张便签都配对完了。");
            return;
        }

        if (string.IsNullOrEmpty(pendingNote))
        {
            List<(string, System.Action)> entries = new List<(string, System.Action)>();
            for (int i = 0; i < 5; i++)
            {
                string id = Cards[i];
                if (rules.IsNoteMatched(id))
                {
                    continue;
                }

                string captured = id;
                entries.Add((CardLabels[i], () => ChooseNote(captured)));
            }

            stage.OpenMenu("先选一张便签。", entries.ToArray());
            return;
        }

        string note = pendingNote;
        List<(string, System.Action)> objects = new List<(string, System.Action)>();
        for (int i = 0; i < 5; i++)
        {
            string id = Cards[i];
            string captured = id;
            objects.Add((CardLabels[i], () => Match(note, captured)));
        }

        stage.OpenMenu("这张便签配哪一件？", objects.ToArray());
    }

    private void ChooseNote(string note)
    {
        pendingNote = note;
        OpenNotes();
    }

    private void Match(string note, string item)
    {
        pendingNote = null;
        rules.MatchNote(note, item);
        stage.CloseMenu();
    }

    private void UseStamp()
    {
        if (!rules.CoSignatureApplied)
        {
            rules.Stamp();
            return;
        }

        if (!rules.SeriesRenamed)
        {
            stage.OpenMenu(
                "专题改成哪个名字？",
                ("六关爆款合集", () => rules.RenameSeries("六关爆款合集")),
                ("寄给远方的人", () => rules.RenameSeries("寄给远方的人")));
            return;
        }

        stage.Say("共同署名已经盖上，专题也改好了。去夜里的寄件台。");
    }

    private void Publish()
    {
        rules.Publish(stage.ContextCopy);
        if (!rules.Published)
        {
            return;
        }

        stage.ShowPublished(
            "寄给远方的人",
            rules.GetPublishFeedback(),
            stage.Load("L06/CaptureShots/SHOT61_SixCards_Photo"));
    }

    private void Refresh()
    {
        stage.Say(rules.LastMessage);
        stage.SetObjective(rules.GetObjective());
        stage.SetEditVisible(rules.CanPublish);
        stage.SetPhone("品牌催「六关爆款合集」。\n\n" + Mark(rules.HasCardsShot) + " 六张卡片\n" + Mark(rules.HasNotesShot) + " 便签配对\n" + Mark(rules.HasStampShot) + " 盖章的手");
        stage.Overlays["postcard"].enabled = rules.PostcardRead;
        stage.Overlays["notes"].enabled = rules.CardsPlaced;
        stage.Overlays["stamp"].enabled = rules.NotesMatched;
        stage.Overlays["form"].enabled = rules.FormFilled;
        stage.Overlays["bag"].enabled = rules.Mailed;
        stage.Overlays["board"].enabled = rules.CardCount > 0;
        if (rules.CardCount > 0)
        {
            string path = rules.CardsPlaced
                ? "L06/Objects/O62_ArchiveBoard_Full"
                : "L06/Objects/O62_ArchiveBoard_Partial";
            stage.Overlays["board"].sprite = stage.Load(path);
        }
    }

    private void Doors(string room, string left, string right)
    {
        stage.Hotspot(room, "door", left, "", new Vector2(-8.4f, 0.2f), new Vector2(1.7f, 6.2f));
        stage.Hotspot(room, "door", right, "", new Vector2(8.5f, 0.2f), new Vector2(1.6f, 6.2f));
    }

    private static string LabelOf(string card)
    {
        for (int i = 0; i < Cards.Length; i++)
        {
            if (Cards[i] == card)
            {
                return CardLabels[i];
            }
        }

        return card;
    }

    private static string Mark(bool on)
    {
        return on ? "☑" : "☐";
    }

    private static string RoomName(string id)
    {
        if (id == "S61") return "档案室";
        if (id == "S62") return "冲印间";
        return "夜里的寄件台";
    }
}
