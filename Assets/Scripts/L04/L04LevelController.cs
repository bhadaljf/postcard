using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class L04LevelController : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset font;

    private readonly L04Rules rules = new L04Rules();
    private readonly LevelStage stage = new LevelStage();

    private void Start()
    {
        stage.Boot(font);
        BuildWorld();
        Dictionary<string, Sprite> icons = new Dictionary<string, Sprite>();
        icons["kettle"] = stage.Load("L04/Objects/O42_Kettle_00_Dirty");
        icons["cloth"] = stage.Load("L04/Objects/I42_ColdCloth");
        icons["ice"] = stage.Load("L04/Objects/I43_IcePack");
        Dictionary<string, string> names = new Dictionary<string, string>();
        names["kettle"] = "水壶";
        names["cloth"] = "冷敷布";
        names["ice"] = "冰袋";
        stage.BuildHud(new[] { "kettle", "cloth", "ice" }, icons, names);
        stage.BuildEditor("我在沙漠诊所完成的一次援助", "一只水壶经过了多少双手", Publish);
        stage.SetNextScene("L05_Main");
        rules.ReadPhone();
        rules.Changed += Refresh;
        stage.ShowRoom("S41", "候诊区");
        stage.Say("先看墙上的需求板。左右边缘可以去诊疗间和后院。");
        stage.SetObjective(rules.GetObjective());
        stage.SetPhone("品牌要拍「我为诊所送水」。\n\n☐ 清洁水壶\n☐ 冷敷交接\n☐ 补给记录");
    }

    private void Update()
    {
        if (!stage.TakeClick(out LevelHotspot hotspot, out bool right))
        {
            return;
        }

        if (right)
        {
            if (hotspot.action == "tags" && !rules.SupplyLogComplete)
            {
                OpenTags();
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

        if (hotspot.action == "needs")
        {
            rules.ReadNeeds();
        }
        else if (hotspot.action == "postcard")
        {
            rules.InspectPostcard();
        }
        else if (hotspot.action == "card")
        {
            rules.ReadWashCard();
        }
        else if (hotspot.action == "kettle")
        {
            rules.PickUpKettle();
        }
        else if (hotspot.action == "cloth")
        {
            rules.PickUpColdCloth();
        }
        else if (hotspot.action == "ice")
        {
            rules.PickUpIcePack();
        }
        else if (hotspot.action == "basin")
        {
            OpenWash();
        }
        else if (hotspot.action == "barrel")
        {
            rules.DrawWater();
        }
        else if (hotspot.action == "rack")
        {
            rules.PlaceOnCupRack();
        }
        else if (hotspot.action == "tags")
        {
            OpenTags();
        }
        else if (hotspot.action == "amina")
        {
            if (rules.FamilyCareComplete)
            {
                rules.TalkToAmina();
            }
            else if (rules.ColdPackReady)
            {
                rules.GiveColdPackToAmina();
            }
            else if (stage.Items.Contains("cloth") && stage.Items.Contains("ice"))
            {
                rules.CombineColdPack();
            }
            else
            {
                rules.TalkToAmina();
            }
        }
        else if (hotspot.action == "laila")
        {
            rules.TalkToLaila();
        }
    }

    private void BuildWorld()
    {
        stage.MakeRoom("S41", "L04/Backgrounds/S41_WaitingArea_BG");
        stage.MakeRoom("S42", "L04/Backgrounds/S42_ConsultRoom_BG");
        stage.MakeRoom("S43", "L04/Backgrounds/S43_BackyardSupply_BG");
        Doors("S41", "S42", "S43");
        Doors("S42", "S41", "S43");
        Doors("S43", "S41", "S42");

        stage.Overlay("S41", "needs", "L04/Objects/O41_NeedsBoard", new Vector2(0.4f, 1.85f), 0.34f, 6, false);
        stage.Hotspot("S41", "needs", "", "", new Vector2(0.4f, 1.85f), new Vector2(3.4f, 1.6f));
        stage.Overlay("S41", "postcard", "L04/Objects/I45_OldPostcard_Kettle", new Vector2(-6.4f, 0.85f), 0.16f, 6, false);
        stage.Hotspot("S41", "postcard", "", "", new Vector2(-6.4f, 0.85f), new Vector2(1.1f, 1.4f));
        stage.Overlay("S41", "rack", "L04/Objects/O43_CupRack", new Vector2(5.15f, -0.15f), 0.22f, 6, false);
        stage.Hotspot("S41", "rack", "", "", new Vector2(5.15f, -0.55f), new Vector2(1.8f, 1.8f));
        stage.Sprite(stage.Rooms["S41"].transform, "Amina", "L04/Characters/C42_Amina", new Vector2(2.3f, -1.7f), 0.42f, 8);
        stage.Hotspot("S41", "amina", "", "coldpack", new Vector2(2.5f, -1.3f), new Vector2(2.4f, 3.2f));

        stage.Hotspot("S42", "kettle", "", "cleaning", new Vector2(0.15f, -0.35f), new Vector2(1.3f, 1.3f));
        stage.Hotspot("S42", "card", "", "", new Vector2(1.55f, -0.15f), new Vector2(0.9f, 1.3f));
        stage.Hotspot("S42", "cloth", "", "", new Vector2(2.7f, -0.55f), new Vector2(1.2f, 0.8f));
        stage.Sprite(stage.Rooms["S42"].transform, "Laila", "L04/Characters/C41_Laila", new Vector2(-4.6f, -1.15f), 0.44f, 8);
        stage.Hotspot("S42", "laila", "", "patient", new Vector2(-4.2f, -0.8f), new Vector2(2.4f, 3.4f));

        stage.Hotspot("S43", "barrel", "", "", new Vector2(-2.15f, -0.15f), new Vector2(1.6f, 2.2f));
        stage.Hotspot("S43", "basin", "", "", new Vector2(0.15f, -0.35f), new Vector2(1.8f, 1.2f));
        stage.Overlay("S43", "kettle", "L04/Objects/O42_Kettle_01_Rinsed", new Vector2(0.15f, -0.15f), 0.22f, 7, false);
        stage.Hotspot("S43", "ice", "", "", new Vector2(0.4f, -2.15f), new Vector2(3.4f, 1.2f));
        stage.Hotspot("S43", "tags", "", "supply", new Vector2(6.1f, 2.55f), new Vector2(2.4f, 2.2f));
        stage.Overlay("S43", "log", "L04/Objects/O44_LogBoard", new Vector2(6.1f, 2.45f), 0.28f, 7, false);
    }

    private void OpenWash()
    {
        if (rules.KettleCleaned)
        {
            stage.Say("水壶已经清洁完，去水桶取水。");
            return;
        }

        stage.OpenMenu(
            "清洁步骤。要按卡片上的顺序来。",
            ("冲洗", () => rules.Rinse()),
            ("清洁", () => rules.ApplySoap()),
            ("再次冲洗", () => rules.RinseAgain()),
            ("晾干", () => rules.Dry()));
    }

    private void OpenTags()
    {
        if (rules.SupplyLogComplete)
        {
            stage.Say("轮值已经排好了。");
            return;
        }

        string[] dates = L04Rules.SupplyClueOrder;
        List<(string, System.Action)> entries = new List<(string, System.Action)>();
        for (int i = 0; i < dates.Length; i++)
        {
            string date = dates[i];
            entries.Add((date + " " + NameOf(date), () => rules.SubmitSupplyDate(date)));
        }

        stage.OpenMenu("签条是乱的。按从早到晚点。", entries.ToArray());
    }

    private void Publish()
    {
        rules.Publish(stage.ContextCopy);
        if (!rules.Published)
        {
            return;
        }

        stage.ShowPublished(
            stage.ContextCopy ? "一只水壶经过了多少双手" : "我在沙漠诊所完成的一次援助",
            rules.GetPublishFeedback(),
            stage.Load(stage.ContextCopy ? "L04/CaptureShots/SHOT43_SupplyLog_Photo" : "L04/CaptureShots/SHOT41_KettleCleaning_Photo"));
    }

    private void Refresh()
    {
        stage.Say(rules.LastMessage);
        stage.SetObjective(rules.GetObjective());
        stage.SetEditVisible(rules.CanPublish);
        stage.SetPhone("品牌要拍「我为诊所送水」。\n\n" + Mark(rules.HasCleaningShot) + " 清洁水壶\n" + Mark(rules.HasColdPackShot) + " 冷敷交接\n" + Mark(rules.HasSupplyShot) + " 补给记录");
        if (rules.KettleOwned && !stage.Items.Contains("kettle"))
        {
            stage.Hold("kettle");
        }

        if (rules.ClothOwned && !rules.FamilyCareComplete && !stage.Items.Contains("cloth"))
        {
            stage.Hold("cloth");
        }

        if (rules.IceOwned && !rules.FamilyCareComplete && !stage.Items.Contains("ice"))
        {
            stage.Hold("ice");
        }

        if (rules.FamilyCareComplete)
        {
            if (stage.Items.Contains("cloth"))
            {
                stage.Drop("cloth");
            }

            if (stage.Items.Contains("ice"))
            {
                stage.Drop("ice");
            }
        }

        stage.Overlays["needs"].enabled = rules.NeedsRead;
        stage.Overlays["postcard"].enabled = rules.PostcardRead;
        stage.Overlays["rack"].enabled = rules.DrinkingStationReady;
        stage.Overlays["log"].enabled = rules.SupplyLogComplete;
        bool showKettle = rules.WashProgress > 0 && !rules.DrinkingStationReady;
        stage.Overlays["kettle"].enabled = showKettle;
        if (showKettle)
        {
            string path = "L04/Objects/O42_Kettle_01_Rinsed";
            if (rules.WashProgress == 2)
            {
                path = "L04/Objects/O42_Kettle_02_Soaped";
            }

            if (rules.WashProgress >= 3)
            {
                path = "L04/Objects/O42_Kettle_03_Drying";
            }

            stage.Overlays["kettle"].sprite = stage.Load(path);
        }
    }

    private void Doors(string room, string left, string right)
    {
        stage.Hotspot(room, "door", left, "", new Vector2(-8.4f, 0.2f), new Vector2(1.7f, 6.2f));
        stage.Hotspot(room, "door", right, "", new Vector2(8.5f, 0.2f), new Vector2(1.6f, 6.2f));
    }

    private static string NameOf(string date)
    {
        for (int i = 0; i < L04Rules.SupplyDates.Length; i++)
        {
            if (L04Rules.SupplyDates[i] == date)
            {
                return L04Rules.SupplyNames[i];
            }
        }

        return "";
    }

    private static string Mark(bool on)
    {
        return on ? "☑" : "☐";
    }

    private static string RoomName(string id)
    {
        if (id == "S41") return "候诊区";
        if (id == "S42") return "诊疗间";
        return "后院补给台";
    }
}
