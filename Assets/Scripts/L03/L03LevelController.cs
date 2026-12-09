using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class L03LevelController : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset font;

    private readonly L03Rules rules = new L03Rules();
    private readonly LevelStage stage = new LevelStage();
    private readonly HashSet<string> pickedCodes = new HashSet<string>();

    private void Start()
    {
        stage.Boot(font);
        BuildWorld();
        Dictionary<string, Sprite> icons = new Dictionary<string, Sprite>();
        icons["portfolio"] = stage.Load("L03/Objects/I32_PortfolioBag");
        icons["transcript"] = stage.Load("L03/Objects/I34_Transcript");
        Dictionary<string, string> names = new Dictionary<string, string>();
        names["portfolio"] = "作品";
        names["transcript"] = "成绩";
        stage.BuildHud(new[] { "portfolio", "transcript" }, icons, names);
        stage.BuildEditor("被藏起来的沙漠女孩梦想", "这一次，由她写下自己的下一站", Publish);
        stage.SetNextScene("L04_Main");
        rules.ReadPhone();
        rules.Changed += Refresh;
        stage.ShowRoom("S31", "娜迪娅的房间");
        stage.Say("先看墙上的旧明信片，或打开床尾的申请箱。左右边缘可以去客厅和屋顶。");
        stage.SetObjective(rules.GetObjective());
        stage.SetPhone("品牌要拍被藏起来的梦想。\n\n☐ 作品局部\n☐ 申请包\n☐ 签名的手");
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
        else if (hotspot.action == "catalog")
        {
            rules.ReadCatalog();
        }
        else if (hotspot.action == "folder")
        {
            OpenFolder();
        }
        else if (hotspot.action == "code")
        {
            OpenCode();
        }
        else if (hotspot.action == "bills")
        {
            rules.ReadBills();
        }
        else if (hotspot.action == "cabinet")
        {
            OpenCabinet();
        }
        else if (hotspot.action == "nadia")
        {
            Talk();
        }
    }

    private void BuildWorld()
    {
        stage.MakeRoom("S31", "L03/Backgrounds/S31_NadiaRoom_BG");
        stage.MakeRoom("S32", "L03/Backgrounds/S32_FamilyLivingRoom_BG");
        stage.MakeRoom("S33", "L03/Backgrounds/S33_Rooftop_BG");
        Doors("S31", "S32", "S33");
        Doors("S32", "S31", "S33");
        Doors("S33", "S31", "S32");

        stage.Sprite(stage.Rooms["S31"].transform, "Nadia", "L03/Characters/C31_Nadia", new Vector2(-2.4f, -1.35f), 0.46f, 8);
        stage.Hotspot("S31", "nadia", "", "hands", new Vector2(-2.2f, -0.7f), new Vector2(2.6f, 3.6f));
        stage.Hotspot("S31", "nadia", "", "face", new Vector2(-2.0f, 0.7f), new Vector2(1.1f, 1.1f));
        stage.Hotspot("S31", "postcard", "", "", new Vector2(3.3f, 2.15f), new Vector2(1.8f, 2.2f));
        stage.Overlay("S31", "catalog", "L03/Objects/I31_PortfolioCatalog", new Vector2(4.7f, -1.15f), 0.22f, 6, false);
        stage.Hotspot("S31", "catalog", "", "", new Vector2(4.7f, -1.15f), new Vector2(1.5f, 1.1f));
        stage.Hotspot("S31", "folder", "", "pack", new Vector2(-1.15f, -2.35f), new Vector2(2.4f, 1.3f));

        stage.Overlay("S32", "bills", "L03/Objects/I33_HouseholdBills", new Vector2(-1.7f, 0.55f), 0.24f, 6, false);
        stage.Hotspot("S32", "bills", "", "bills", new Vector2(-1.7f, 0.55f), new Vector2(1.5f, 1.2f));
        stage.Overlay("S32", "cabinet", "L03/Objects/O31_FileCabinet_Open", new Vector2(0.1f, -0.35f), 0.42f, 6, false);
        stage.Hotspot("S32", "cabinet", "", "", new Vector2(0.2f, -0.7f), new Vector2(3.6f, 2.4f));

        stage.Hotspot("S33", "code", "", "portfolio", new Vector2(2.15f, 1.55f), new Vector2(1.8f, 1.5f));
        stage.Overlay("S33", "bag", "L03/Objects/I32_PortfolioBag", new Vector2(2.15f, 1.35f), 0.22f, 6, false);
        stage.Overlay("S33", "sealed", "L03/Objects/O33_Envelope_Sealed", new Vector2(2.15f, 1.45f), 0.28f, 7, false);
    }

    private void OpenFolder()
    {
        rules.OpenFolder();
        stage.OpenMenu(
            "申请夹",
            ("放入作品", () => rules.PlacePortfolio()),
            ("放入成绩证明", () => rules.PlaceTranscript()),
            ("封装信封", () => rules.SealEnvelope()));
    }

    private void OpenCode()
    {
        if (!rules.CatalogRead)
        {
            stage.Say("先看房间书桌上的作品目录。");
            return;
        }

        if (rules.PortfolioFound)
        {
            stage.Say("作品袋已经找到了。");
            return;
        }

        List<(string, System.Action)> entries = new List<(string, System.Action)>();
        string[] numbers = { "01", "02", "03", "04", "05", "06" };
        for (int i = 0; i < numbers.Length; i++)
        {
            string number = numbers[i];
            string mark = pickedCodes.Contains(number) ? "  ✓" : "";
            entries.Add((number + mark, () => ToggleCode(number)));
        }

        entries.Add(("提交编号", SubmitCode));
        stage.OpenMenu("晾绳上的作品袋。点出目录里缺的编号。", entries.ToArray());
    }

    private void ToggleCode(string number)
    {
        if (!pickedCodes.Add(number))
        {
            pickedCodes.Remove(number);
        }

        OpenCode();
    }

    private void SubmitCode()
    {
        List<string> list = new List<string>(pickedCodes);
        rules.SubmitPortfolioCode(string.Join(" ", list.ToArray()));
        if (rules.PortfolioFound)
        {
            stage.Hold("portfolio");
            stage.CloseMenu();
        }
    }

    private void OpenCabinet()
    {
        if (!rules.BillsRead)
        {
            stage.Say("先看柜子上的家庭账单。");
            return;
        }

        if (rules.TranscriptFound)
        {
            stage.Say("文件柜已经打开了。");
            return;
        }

        stage.OpenMenu(
            "按账单从后往前的颜色点锁",
            ("蓝", () => rules.PressCabinetColor("Blue")),
            ("灰", () => rules.PressCabinetColor("Gray")),
            ("黄", () => rules.PressCabinetColor("Yellow")),
            ("米", () => rules.PressCabinetColor("Cream")));
    }

    private void Talk()
    {
        if (!rules.DraftReturned)
        {
            rules.ReturnDraft();
            return;
        }

        if (rules.ApplicationPacked && !rules.PublicScopeConfirmed)
        {
            rules.ConfirmPublicScope();
            return;
        }

        rules.TalkToNadia();
    }

    private void Publish()
    {
        rules.Publish(stage.ContextCopy);
        if (!rules.Published)
        {
            return;
        }

        stage.ShowPublished(
            stage.ContextCopy ? "这一次，由她写下自己的下一站" : "被藏起来的沙漠女孩梦想",
            rules.GetPublishFeedback(),
            stage.Load(stage.ContextCopy ? "L03/CaptureShots/SHOT33_SigningHands_Photo" : "L03/CaptureShots/SHOT31_PortfolioDetail_Photo"));
    }

    private void Refresh()
    {
        stage.Say(rules.LastMessage);
        stage.SetObjective(rules.GetObjective());
        stage.SetEditVisible(rules.CanPublish);
        stage.SetPhone("品牌要拍被藏起来的梦想。\n\n" + Mark(rules.HasPortfolioShot) + " 作品局部\n" + Mark(rules.HasPackShot) + " 申请包\n" + Mark(rules.HasHandsShot) + " 签名的手");
        stage.Overlays["catalog"].enabled = rules.CatalogRead;
        stage.Overlays["bills"].enabled = rules.BillsRead;
        stage.Overlays["cabinet"].enabled = rules.TranscriptFound;
        stage.Overlays["bag"].enabled = rules.PortfolioFound && !rules.ApplicationPacked;
        stage.Overlays["sealed"].enabled = rules.ApplicationPacked;

        if (rules.TranscriptFound && !stage.Items.Contains("transcript"))
        {
            stage.Hold("transcript");
        }
    }

    private static void Doors(LevelStage stage, string room, string left, string right)
    {
        stage.Hotspot(room, "door", left, "", new Vector2(-8.4f, 0.2f), new Vector2(1.7f, 6.2f));
        stage.Hotspot(room, "door", right, "", new Vector2(8.5f, 0.2f), new Vector2(1.6f, 6.2f));
    }

    private void Doors(string room, string left, string right)
    {
        Doors(stage, room, left, right);
    }

    private static string Mark(bool on)
    {
        return on ? "☑" : "☐";
    }

    private static string RoomName(string id)
    {
        if (id == "S31") return "娜迪娅的房间";
        if (id == "S32") return "家庭客厅";
        return "屋顶晾台";
    }
}
