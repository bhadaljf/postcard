using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class L02LevelController : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset font;

    private const string Sewing = "sewing";
    private const string Lamp = "lamp";
    private const string Kettle = "kettle";
    private const string Radio = "radio";

    private static readonly Color Ink = new Color(0.216f, 0.306f, 0.345f, 1f);
    private static readonly Color Accent = new Color(0.753f, 0.494f, 0.259f, 1f);
    private static readonly Color Paper = new Color(0.953f, 0.910f, 0.820f, 0.96f);
    private static readonly Color PaperDim = new Color(0.910f, 0.860f, 0.760f, 0.96f);

    private readonly HashSet<string> flags = new HashSet<string>();
    private readonly List<string> inventory = new List<string>();

    private Camera mainCamera;
    private string roomId = "S21";
    private string selectedItem;
    private bool contextCopy;
    private bool published;
    private bool brandWarned;
    private bool uiBusy;

    private readonly Dictionary<string, GameObject> rooms = new Dictionary<string, GameObject>();
    private readonly Dictionary<string, SpriteRenderer> overlays = new Dictionary<string, SpriteRenderer>();
    private readonly Dictionary<string, Image> slotImages = new Dictionary<string, Image>();
    private readonly Dictionary<string, Image> slotIcons = new Dictionary<string, Image>();
    private readonly Dictionary<string, TMP_Text> slotLabels = new Dictionary<string, TMP_Text>();
    private readonly Dictionary<string, Sprite> itemSprites = new Dictionary<string, Sprite>();
    private readonly Dictionary<string, Sprite> shotSprites = new Dictionary<string, Sprite>();

    private TMP_Text objectiveText;
    private TMP_Text feedbackText;
    private TMP_Text phoneBody;
    private readonly TMP_Text[] phoneTasks = new TMP_Text[3];
    private readonly TMP_Text[] phoneChecks = new TMP_Text[3];
    private GameObject phonePanel;
    private GameObject editorPanel;
    private GameObject socialPanel;
    private Image sceneryChoice;
    private Image contextChoice;
    private Image publishedImage;
    private TMP_Text publishedCopy;
    private TMP_Text commentOne;
    private TMP_Text commentTwo;
    private TMP_Text brandText;
    private TMP_Text noteText;
    private GameObject editButton;
    private GameObject inventoryBar;
    private LevelOverlayUI reviewOverlay;
    private HotspotHighlight highlight;
    private GameObject leftDoorButton, rightDoorButton;

    private void Start()
    {
        mainCamera = Camera.main;
        BuildWorld();
        BuildUi();
        ShowRoom("S21");
        Say("这是正在被搬空的旧屋。先看品牌任务，或去门廊核对搬迁清单。");
        RefreshObjective();
    }

    private void Update()
    {
        bool busy = uiBusy || (reviewOverlay != null && reviewOverlay.IsOpen);
        if (leftDoorButton != null) leftDoorButton.SetActive(!busy);
        if (rightDoorButton != null) rightDoorButton.SetActive(!busy);
        if (inventoryBar != null) inventoryBar.SetActive(!busy);
        if (objectiveText != null) objectiveText.transform.parent.gameObject.SetActive(!busy);
        if (feedbackText != null) feedbackText.transform.parent.gameObject.SetActive(!busy);
        if (mainCamera == null || busy)
        {
            highlight?.Clear();
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            highlight?.Clear();
            return;
        }

        Vector3 screen = Input.mousePosition;
        screen.z = Mathf.Abs(mainCamera.transform.position.z);
        Vector2 world = mainCamera.ScreenToWorldPoint(screen);
        Collider2D[] hits = Physics2D.OverlapPointAll(world);
        L02Hotspot hotspot = Smallest(hits);
        highlight?.Show(hotspot != null ? hotspot.GetComponent<Collider2D>() : null);
        if (!Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1)) return;
        if (hotspot == null)
        {
            return;
        }

        if (Input.GetMouseButtonDown(1))
        {
            Sprite photo = shotSprites.TryGetValue(hotspot.captureId, out var shot) ? shot : null;
            reviewOverlay.OpenCamera(() => Capture(hotspot), () => feedbackText.text, photo);
        }
        else
        {
            Use(hotspot);
        }
    }

    private void BuildWorld()
    {
        rooms["S21"] = Room("S21", "L02/Backgrounds/S21_OldHouse_BG");
        rooms["S22"] = Room("S22", "L02/Backgrounds/S22_TemporaryHome_BG");
        rooms["S23"] = Room("S23", "L02/Backgrounds/S23_MovingPorch_BG");

        Sprite sara = Load("L02/Characters/C21_Sara_Neutral");
        SpriteObject(rooms["S23"].transform, "Sara", sara, new Vector3(3.2f, -0.35f, 0f), 0.42f, 8);
        Hotspot(rooms["S23"], "S23", "talk", "", "hands", new Vector2(3.2f, -0.35f), new Vector2(3.5f, 4.0f));

        overlays["sewing"] = Overlay("S22", "SewingDone", "L02/Objects/O23_SewingCorner_Done", new Vector2(-6.4f, -1.7f), 0.28f);
        overlays["lamp"] = Overlay("S22", "DeskLit", "L02/Objects/O24_DeskCorner_Lit", new Vector2(4.0f, -1.0f), 0.32f);
        overlays["kettle"] = Overlay("S22", "TeaSet", "L02/Objects/O25_TeaTray_Set", new Vector2(7.0f, -2.4f), 0.26f);
        overlays["cabinet"] = Overlay("S21", "CabinetOpen", "L02/Objects/O22_Cabinet_Open", new Vector2(2.65f, 2.0f), 0.38f);

        itemSprites[Sewing] = Load("L02/Objects/I21_SewingBox");
        itemSprites[Lamp] = Load("L02/Objects/I22_DeskLamp");
        itemSprites[Kettle] = Load("L02/Objects/I23_Teapot");
        itemSprites[Radio] = Load("L02/Objects/O27_OldRadio");
        shotSprites["empty"] = Load("L02/CaptureShots/SHOT21_EmptyHouse_Photo");
        shotSprites["study"] = Load("L02/CaptureShots/SHOT22_StudyCorner_Photo");
        shotSprites["hands"] = Load("L02/CaptureShots/SHOT23_HandsPacking_Photo");

        Hotspot(rooms["S21"], "S21", "door", "S22", "", new Vector2(-8.4f, 0.0f), new Vector2(1.6f, 6.2f));
        Hotspot(rooms["S21"], "S21", "door", "S23", "", new Vector2(8.6f, 0.0f), new Vector2(1.4f, 6.0f));
        Hotspot(rooms["S21"], "S21", "inspect", "wall", "empty", new Vector2(-3.1f, 1.5f), new Vector2(5.0f, 3.6f));
        Hotspot(rooms["S21"], "S21", "cabinet", "", "", new Vector2(2.65f, 2.0f), new Vector2(4.6f, 4.8f));

        Hotspot(rooms["S22"], "S22", "door", "S21", "", new Vector2(-8.4f, 0.0f), new Vector2(1.6f, 6.2f));
        Hotspot(rooms["S22"], "S22", "door", "S23", "", new Vector2(8.7f, -0.1f), new Vector2(1.3f, 6.0f));
        Hotspot(rooms["S22"], "S22", "place", Sewing, "", new Vector2(-6.4f, -1.7f), new Vector2(2.4f, 2.8f));
        Hotspot(rooms["S22"], "S22", "place", Lamp, "study", new Vector2(4.0f, -1.0f), new Vector2(3.4f, 2.6f));
        Hotspot(rooms["S22"], "S22", "inspect", "postcard", "study", new Vector2(4.0f, -0.4f), new Vector2(1.6f, 0.6f));
        Hotspot(rooms["S22"], "S22", "place", Kettle, "", new Vector2(7.0f, -2.5f), new Vector2(2.4f, 1.6f));

        Hotspot(rooms["S23"], "S23", "door", "S21", "", new Vector2(-8.4f, 0.2f), new Vector2(1.8f, 6.0f));
        Hotspot(rooms["S23"], "S23", "door", "S22", "", new Vector2(7.8f, 2.2f), new Vector2(2.0f, 4.0f));
        Hotspot(rooms["S23"], "S23", "inspect", "list", "", new Vector2(-1.5f, 0.4f), new Vector2(3.0f, 2.8f));
        Hotspot(rooms["S23"], "S23", "pickup", Sewing, "", new Vector2(2.4f, -3.3f), new Vector2(1.8f, 1.6f));
        Hotspot(rooms["S23"], "S23", "pickup", Lamp, "", new Vector2(4.4f, -3.3f), new Vector2(1.8f, 1.6f));
        Hotspot(rooms["S23"], "S23", "pickup", Kettle, "", new Vector2(6.4f, -3.3f), new Vector2(1.8f, 1.6f));
    }

    private void Use(L02Hotspot hotspot)
    {
        switch (hotspot.action)
        {
            case "door":
                ShowRoom(hotspot.data);
                break;
            case "inspect":
                Inspect(hotspot.data);
                break;
            case "pickup":
                Pickup(hotspot.data);
                break;
            case "place":
                Place(hotspot.data);
                break;
            case "cabinet":
                OpenCabinet();
                break;
            case "talk":
                Talk();
                break;
        }
    }

    private void Inspect(string id)
    {
        if (id == "list")
        {
            flags.Add("MoveListRead");
            Say("清单上只剩三处字迹：针线、放学、客人。把对应的东西放回还在使用的位置。");
            RefreshObjective();
            return;
        }

        if (id == "postcard")
        {
            flags.Add("PostcardRead");
            Say("旧明信片画着收音机旋钮，句子停在「家不是……」。要找的是那台旧收音机。");
            return;
        }

        Say("墙上留着家具挪走后的褪色印子。房间正在被清空。");
    }

    private void Pickup(string itemId)
    {
        if (!flags.Contains("MoveListRead"))
        {
            Say("先看货车里的搬迁清单，确认哪些东西不能弄丢。");
            return;
        }

        if (flags.Contains(PlacedFlag(itemId)) || inventory.Contains(itemId))
        {
            Say(ItemName(itemId) + "已经拿起来了。");
            return;
        }

        inventory.Add(itemId);
        selectedItem = itemId;
        Say("获得" + ItemName(itemId) + "。选中它，放到临时住所里对应的位置。");
        RefreshInventory();
        RefreshObjective();
    }

    private void Place(string expected)
    {
        if (!flags.Contains("MoveListRead"))
        {
            Say("先确认清单，再决定每样东西该回到哪里。");
            return;
        }

        if (flags.Contains(PlacedFlag(expected)))
        {
            Say(PlaceDoneText(expected));
            return;
        }

        if (string.IsNullOrEmpty(selectedItem) || !inventory.Contains(selectedItem))
        {
            Say("先在道具栏选中要放回去的东西。");
            return;
        }

        if (selectedItem != expected)
        {
            Say("这里用不上。再看看它原来和谁在一起。");
            return;
        }

        inventory.Remove(selectedItem);
        selectedItem = null;
        flags.Add(PlacedFlag(expected));
        if (overlays.TryGetValue(expected, out SpriteRenderer overlay))
        {
            overlay.enabled = true;
        }

        string done = PlaceDoneText(expected);
        if (AllPlaced())
        {
            flags.Add("CabinetHintComplete");
            done += "三张标签合上了，旧屋墙柜可以打开。";
        }

        Say(done);

        RefreshInventory();
        RefreshObjective();
    }

    private void OpenCabinet()
    {
        if (flags.Contains("RadioRecovered"))
        {
            Say("收音机已经在道具栏里。里面是一家人的说话声。");
            return;
        }

        if (!AllPlaced())
        {
            Say(flags.Contains("PostcardRead")
                ? "柜门还锁着。明信片指向这台收音机，但三样生活用品还没全部归位。"
                : "柜门还锁着。先把清单上的东西放回它们原来的位置。");
            return;
        }

        flags.Add("RadioRecovered");
        if (!inventory.Contains(Radio))
        {
            inventory.Add(Radio);
        }

        if (overlays.TryGetValue("cabinet", out SpriteRenderer overlay))
        {
            overlay.enabled = true;
        }

        Say("锁开了。柜里是一台旧收音机，磁带里留着家里人的声音。");
        RefreshInventory();
        RefreshObjective();
    }

    private void Talk()
    {
        if (!flags.Contains("MoveListRead"))
        {
            Say("萨拉：这些箱子先别当成风景拍。空屋不是我们选的生活方式。先看清单。");
            return;
        }

        if (!AllPlaced())
        {
            Say("萨拉：针线、台灯、茶壶，按它们原来的用处放回去。家不是空出来的墙。");
            return;
        }

        if (!flags.Contains("RadioRecovered"))
        {
            Say("萨拉：墙柜里还有一台收音机。三样东西回去以后，锁才能打开。");
            return;
        }

        if (!flags.Contains("HomeCaptureAuthorized"))
        {
            flags.Add("HomeCaptureAuthorized");
            Say("萨拉：可以拍整理东西的手、临时住所的作业角，还有收音机。不要拍孩子的正脸，也不要把空屋说成我们主动断舍离。");
            RefreshObjective();
            return;
        }

        Say("萨拉：拍那些还在被使用的地方就好。");
    }

    private void Capture(L02Hotspot hotspot)
    {
        if (string.IsNullOrEmpty(hotspot.captureId))
        {
            Say("这里没有需要拍摄的内容。");
            return;
        }

        string shot = hotspot.captureId;
        if (shot != "empty" && !flags.Contains("HomeCaptureAuthorized"))
        {
            Say("她抬手挡住镜头。先听萨拉说完，哪些可以拍。");
            return;
        }

        if (shot == "study" && !flags.Contains("LampPlaced"))
        {
            Say("作业角还是暗的。台灯回去以后，这里才算一个能用的角落。");
            return;
        }

        if (shot == "hands" && !AllPlaced())
        {
            Say("东西还没归位，现在拍到的只有纸箱。");
            return;
        }

        string flag = ShotFlag(shot);
        if (flags.Contains(flag))
        {
            Say("这段已经拍过了。");
            return;
        }

        flags.Add(flag);
        Say(ShotSavedText(shot));
        if (shot == "empty" && !brandWarned)
        {
            brandWarned = true;
            Say("已保存：空旧屋。品牌私信：最好再拍得更落后一点。");
        }

        RefreshPhone();
        RefreshObjective();
        RefreshEditorButton();
    }

    private void Publish()
    {
        if (published || !ReadyToEdit())
        {
            Say("三段素材还没齐，或者还没有萨拉的确认。");
            return;
        }

        published = true;
        flags.Add("L02Published");
        editorPanel.SetActive(false);
        socialPanel.SetActive(true);
        uiBusy = true;

        if (contextCopy)
        {
            publishedImage.sprite = shotSprites["study"];
            publishedCopy.text = "家被搬走以后，还留下什么";
            commentOne.text = "作业角和待客的杯子还在，听得见家里的声音。";
            commentTwo.text = "空了的是房间，不是这些一起生活的习惯。";
            brandText.text = "品牌私信：改造前后的反差不够，画面太平。";
            noteText.text = "林遥：房间空了，但关系没有被清空。";
        }
        else
        {
            publishedImage.sprite = shotSprites["empty"];
            publishedCopy.text = "沙漠旧屋改造前后";
            commentOne.text = "好极简，这种断舍离真让人向往。";
            commentTwo.text = "复古旧屋太有感觉了，想去住一晚。";
            brandText.text = "品牌私信：再强化一点改造前后的对比。";
            noteText.text = "萨拉：这不是我们主动选择的生活方式。";
        }

        RefreshObjective();
    }

    private void ShowRoom(string nextRoom)
    {
        roomId = nextRoom;
        foreach (KeyValuePair<string, GameObject> pair in rooms)
        {
            pair.Value.SetActive(pair.Key == nextRoom);
        }

        Say("当前：" + RoomName(nextRoom));
    }

    private void BuildUi()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject events = new GameObject("EventSystem");
            events.AddComponent<EventSystem>();
            events.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasGo = new GameObject("L02Canvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        objectiveText = Label(Panel(canvasGo.transform, new Vector2(0f, 1f), new Vector2(36f, -28f), new Vector2(760f, 88f), new Vector2(0f, 1f)), "目标", 30);
        feedbackText = Label(Panel(canvasGo.transform, new Vector2(0f, 1f), new Vector2(36f, -124f), new Vector2(1100f, 108f), new Vector2(0f, 1f)), "", 26);

        MakeButton(canvasGo.transform, "手机", new Vector2(1f, 1f), new Vector2(-110f, -70f), new Vector2(150f, 64f), new Vector2(1f, 1f), OpenPhone);
        editButton = MakeButton(canvasGo.transform, "编辑明信片", new Vector2(1f, 0.5f), new Vector2(-150f, 0f), new Vector2(230f, 72f), new Vector2(1f, 0.5f), OpenEditor);
        editButton.SetActive(false);

        BuildInventory(canvasGo.transform);
        BuildPhone(canvasGo.transform);
        BuildEditor(canvasGo.transform);
        BuildSocial(canvasGo.transform);
        RefreshInventory();
        RefreshPhone();
        highlight = canvasGo.AddComponent<HotspotHighlight>();
        reviewOverlay = canvasGo.AddComponent<LevelOverlayUI>();
        reviewOverlay.Build(font, () => !uiBusy);
        leftDoorButton = MakeButton(canvasGo.transform, "‹", new Vector2(0, .5f), new Vector2(30, 0), new Vector2(84, 76), new Vector2(0, .5f), () => Navigate(false));
        rightDoorButton = MakeButton(canvasGo.transform, "›", new Vector2(1, .5f), new Vector2(-30, 0), new Vector2(84, 76), new Vector2(1, .5f), () => Navigate(true));
    }

    private void Navigate(bool right)
    {
        foreach (var hotspot in rooms[roomId].GetComponentsInChildren<L02Hotspot>())
            if (hotspot.action == "door" && (hotspot.transform.localPosition.x > 0) == right) { ShowRoom(hotspot.data); return; }
    }

    private void BuildInventory(Transform canvas)
    {
        RectTransform bar = Panel(canvas, new Vector2(1f, 1f), new Vector2(-24f, -210f), new Vector2(760f, 110f), new Vector2(1f, 1f));
        inventoryBar = bar.gameObject;
        string[] ids = { Sewing, Lamp, Kettle, Radio };
        for (int i = 0; i < ids.Length; i++)
        {
            string id = ids[i];
            RectTransform slot = Panel(bar, new Vector2(0f, 0.5f), new Vector2(28f + i * 184f, 0f), new Vector2(160f, 96f), new Vector2(0f, 0.5f));
            Image frame = slot.GetComponent<Image>();
            slotImages[id] = frame;
            GameObject iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(slot, false);
            Image icon = iconGo.AddComponent<Image>();
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            icon.enabled = false;
            RectTransform iconRect = icon.rectTransform;
            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            iconRect.sizeDelta = new Vector2(72f, 72f);
            iconRect.anchoredPosition = new Vector2(-30f, 0f);
            slotIcons[id] = icon;
            TMP_Text slotLabel = Label(slot, "", 24);
            slotLabel.rectTransform.anchoredPosition = new Vector2(34f, 0f);
            slotLabel.rectTransform.sizeDelta = new Vector2(80f, 64f);
            slotLabel.alignment = TextAlignmentOptions.Center;
            slotLabels[id] = slotLabel;
            string captured = id;
            Button button = slot.gameObject.AddComponent<Button>();
            button.targetGraphic = frame;
            button.onClick.AddListener(() => SelectItem(captured));
        }
    }

    private void BuildPhone(Transform canvas)
    {
        RectTransform panel = Panel(canvas, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600f, 920f), new Vector2(0.5f, 0.5f));
        panel.GetComponent<Image>().sprite = Resources.Load<Sprite>("ReviewUI/Phone");
        phonePanel = panel.gameObject;
        phonePanel.SetActive(false);
        var title = Label(panel, "手机", 36);
        title.rectTransform.anchoredPosition = new Vector2(0f, 365f); title.alignment = TextAlignmentOptions.Center;
        for (int i = 0; i < 3; i++)
        {
            phoneTasks[i] = Label(panel, "", 25);
            phoneTasks[i].rectTransform.anchoredPosition = new Vector2(60, 265 - i * 180);
            phoneTasks[i].rectTransform.sizeDelta = new Vector2(330, 110);
            phoneChecks[i] = Label(panel, "", 34);
            phoneChecks[i].alignment = TextAlignmentOptions.Center;
            phoneChecks[i].rectTransform.anchoredPosition = new Vector2(-172, 265 - i * 180);
            phoneChecks[i].rectTransform.sizeDelta = new Vector2(50, 70);
        }
        phoneBody = Label(panel, "", 22);
        phoneBody.rectTransform.anchoredPosition = new Vector2(0, -240);
        phoneBody.rectTransform.sizeDelta = new Vector2(440, 140);
        phoneBody.alignment = TextAlignmentOptions.TopLeft;
        MakeButton(panel, "关闭", new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(180f, 64f), new Vector2(0.5f, 0f), ClosePhone);
    }

    private void BuildEditor(Transform canvas)
    {
        RectTransform panel = Panel(canvas, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.one;
        panel.offsetMin = new Vector2(80f, 80f);
        panel.offsetMax = new Vector2(-80f, -80f);
        editorPanel = panel.gameObject;
        editorPanel.SetActive(false);
        var editorTitle = Label(panel, "动态明信片", 40);
        editorTitle.rectTransform.anchoredPosition = new Vector2(0f, 330f);
        editorTitle.alignment = TextAlignmentOptions.Center;
        string level = SceneManager.GetActiveScene().name.Substring(0, 3);
        Sprite[] previews = Resources.LoadAll<Sprite>(level + "/CaptureShots");
        System.Array.Sort(previews, (a, b) => string.CompareOrdinal(a.name, b.name));
        int previewIndex = 0;
        foreach (Sprite preview in previews)
        {
            if (!preview.name.StartsWith("TH") || previewIndex >= 3) continue;
            GameObject go = new GameObject("ClipPreview" + previewIndex, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(panel, false);
            Image image = go.GetComponent<Image>(); image.sprite = preview; image.preserveAspect = true; image.raycastTarget = false;
            image.rectTransform.anchoredPosition = new Vector2((previewIndex - 1) * 510, 140);
            image.rectTransform.sizeDelta = new Vector2(460, 259);
            previewIndex++;
        }

        sceneryChoice = MakeButton(panel, "沙漠旧屋改造前后", new Vector2(0.5f, 0.5f), new Vector2(-300f, -140f), new Vector2(460f, 110f), new Vector2(0.5f, 0.5f), () => ChooseCopy(false)).GetComponent<Image>();
        contextChoice = MakeButton(panel, "家被搬走以后，还留下什么", new Vector2(0.5f, 0.5f), new Vector2(300f, -140f), new Vector2(460f, 110f), new Vector2(0.5f, 0.5f), () => ChooseCopy(true)).GetComponent<Image>();
        MakeButton(panel, "发布", new Vector2(0.5f, 0f), new Vector2(-120f, 84f), new Vector2(200f, 72f), new Vector2(0.5f, 0f), Publish);
        MakeButton(panel, "返回", new Vector2(0.5f, 0f), new Vector2(120f, 84f), new Vector2(200f, 72f), new Vector2(0.5f, 0f), CloseEditor);
        RefreshCopyChoice();
    }

    private void BuildSocial(Transform canvas)
    {
        RectTransform panel = Panel(canvas, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.one;
        panel.offsetMin = new Vector2(120f, 80f);
        panel.offsetMax = new Vector2(-120f, -80f);
        socialPanel = panel.gameObject;
        socialPanel.SetActive(false);
        var socialTitle = Label(panel, "发布反馈", 40);
        socialTitle.rectTransform.anchoredPosition = new Vector2(0f, 330f);
        socialTitle.alignment = TextAlignmentOptions.Center;
        GameObject photo = new GameObject("Photo");
        photo.transform.SetParent(panel, false);
        publishedImage = photo.AddComponent<Image>();
        publishedImage.preserveAspect = true;
        RectTransform photoRect = publishedImage.rectTransform;
        photoRect.anchorMin = new Vector2(0f, 1f);
        photoRect.anchorMax = new Vector2(0f, 1f);
        photoRect.pivot = new Vector2(0f, 1f);
        photoRect.anchoredPosition = new Vector2(72f, -180f);
        photoRect.sizeDelta = new Vector2(640f, 360f);
        publishedCopy = Label(panel, "", 32);
        publishedCopy.rectTransform.anchoredPosition = new Vector2(-450, -110);
        publishedCopy.rectTransform.sizeDelta = new Vector2(640, 100);
        commentOne = Label(panel, "", 28);
        commentOne.rectTransform.anchoredPosition = new Vector2(350, 240);
        commentOne.rectTransform.sizeDelta = new Vector2(640, 140);
        commentTwo = Label(panel, "", 28);
        commentTwo.rectTransform.anchoredPosition = new Vector2(350, 70);
        commentTwo.rectTransform.sizeDelta = new Vector2(640, 140);
        brandText = Label(panel, "", 26);
        brandText.rectTransform.anchoredPosition = new Vector2(350, -110);
        brandText.rectTransform.sizeDelta = new Vector2(640, 150);
        noteText = Label(panel, "", 26);
        noteText.rectTransform.anchoredPosition = new Vector2(-450, -250);
        noteText.rectTransform.sizeDelta = new Vector2(640, 140);
        MakeButton(panel, "继续", new Vector2(0.5f, 0f), new Vector2(-120f, 84f), new Vector2(200f, 68f), new Vector2(0.5f, 0f), CloseSocial);
        MakeButton(panel, "下一关", new Vector2(0.5f, 0f), new Vector2(120f, 84f), new Vector2(200f, 68f), new Vector2(0.5f, 0f), () => SceneManager.LoadScene("L03_Main"));
    }

    private void SelectItem(string itemId)
    {
        if (!inventory.Contains(itemId))
        {
            Say("这一格是空的。");
            return;
        }

        if (itemId == Radio)
        {
            Say("录音里是一家人的说话声。家被搬走以后，这些声音还在。");
            return;
        }

        selectedItem = selectedItem == itemId ? null : itemId;
        Say(selectedItem == null ? "取消选择。" : "已选中" + ItemName(itemId) + "。");
        if (selectedItem != null)
            reviewOverlay.ShowMessage("道具 · " + ItemName(itemId), "已选中这件物品。\n关闭后，点击场景中对应的位置使用。", itemSprites[itemId]);
        RefreshInventory();
    }

    private void OpenPhone()
    {
        RefreshPhone();
        phonePanel.SetActive(true);
        uiBusy = true;
    }

    private void ClosePhone()
    {
        phonePanel.SetActive(false);
        uiBusy = editorPanel.activeSelf || socialPanel.activeSelf;
    }

    private void OpenEditor()
    {
        if (!ReadyToEdit())
        {
            Say("还不能编辑。需要三段素材，以及萨拉确认的拍摄范围。");
            return;
        }

        editorPanel.SetActive(true);
        uiBusy = true;
        RefreshCopyChoice();
    }

    private void CloseEditor()
    {
        editorPanel.SetActive(false);
        uiBusy = false;
    }

    private void CloseSocial()
    {
        socialPanel.SetActive(false);
        uiBusy = false;
        Say("第二关完成。");
        RefreshObjective();
    }

    private void ChooseCopy(bool context)
    {
        contextCopy = context;
        RefreshCopyChoice();
    }

    private void RefreshCopyChoice()
    {
        if (sceneryChoice != null)
        {
            sceneryChoice.sprite = Resources.Load<Sprite>(contextCopy ? "ReviewUI/Button" : "ReviewUI/Selected");
        }

        if (contextChoice != null)
        {
            contextChoice.sprite = Resources.Load<Sprite>(contextCopy ? "ReviewUI/Selected" : "ReviewUI/Button");
        }
    }

    private void RefreshInventory()
    {
        foreach (KeyValuePair<string, Image> pair in slotImages)
        {
            bool owned = inventory.Contains(pair.Key);
            pair.Value.color = selectedItem == pair.Key ? Accent : Paper;
            Image icon = slotIcons[pair.Key];
            icon.enabled = owned && itemSprites.ContainsKey(pair.Key) && itemSprites[pair.Key] != null;
            icon.sprite = owned ? itemSprites[pair.Key] : null;
            slotLabels[pair.Key].text = owned ? ShortName(pair.Key) : "";
        }
    }

    private void RefreshPhone()
    {
        if (phoneBody == null)
        {
            return;
        }

        string[] states = { "ShotEmptyHouse", "ShotStudyCorner", "ShotHandsPacking" };
        string[] tasks = { "拍摄空旧屋", "拍摄临时住所的作业角", "取得同意后拍摄整理的手" };
        for (int i = 0; i < 3; i++)
        {
            phoneTasks[i].text = tasks[i];
            phoneChecks[i].text = flags.Contains(states[i]) ? "X" : "";
        }
        phoneBody.text = brandWarned ? "品牌私信：最好再拍得更落后一点。" : "品牌要的是改造前后的视觉反差。";
    }

    private void RefreshObjective()
    {
        if (objectiveText == null)
        {
            return;
        }

        string message;
        if (published)
        {
            message = "第二关已完成";
        }
        else if (!flags.Contains("MoveListRead"))
        {
            message = "到搬迁车旁查看清单";
        }
        else if (!AllPlaced())
        {
            message = "归位：" + RemainText();
        }
        else if (!flags.Contains("RadioRecovered"))
        {
            message = "打开旧屋墙柜，找回收音机";
        }
        else if (!flags.Contains("HomeCaptureAuthorized"))
        {
            message = "和萨拉确认可以拍摄的范围";
        }
        else if (!AllShots())
        {
            message = "拍摄空屋、作业角和整理的手";
        }
        else
        {
            message = "编辑并发布动态明信片";
        }

        objectiveText.text = "当前目标：" + message;
        RefreshEditorButton();
    }

    private void RefreshEditorButton()
    {
        if (editButton != null)
        {
            editButton.SetActive(ReadyToEdit() && !published);
        }
    }

    private void Say(string message)
    {
        if (feedbackText != null)
        {
            feedbackText.text = message;
        }

        Debug.Log(message);
    }

    private bool AllPlaced()
    {
        return flags.Contains("SewingPlaced") && flags.Contains("LampPlaced") && flags.Contains("KettlePlaced");
    }

    private bool AllShots()
    {
        return flags.Contains("ShotEmptyHouse") && flags.Contains("ShotStudyCorner") && flags.Contains("ShotHandsPacking");
    }

    private bool ReadyToEdit()
    {
        return AllShots() && flags.Contains("HomeCaptureAuthorized") && flags.Contains("RadioRecovered") && !published;
    }

    private string RemainText()
    {
        List<string> left = new List<string>();
        if (!flags.Contains("SewingPlaced")) left.Add("针线盒");
        if (!flags.Contains("LampPlaced")) left.Add("台灯");
        if (!flags.Contains("KettlePlaced")) left.Add("茶壶");
        return string.Join("、", left);
    }

    private string Mark(string flag)
    {
        return flags.Contains(flag) ? "☑" : "☐";
    }

    private static string PlacedFlag(string itemId)
    {
        if (itemId == Sewing) return "SewingPlaced";
        if (itemId == Lamp) return "LampPlaced";
        return "KettlePlaced";
    }

    private static string ShotFlag(string shot)
    {
        if (shot == "empty") return "ShotEmptyHouse";
        if (shot == "study") return "ShotStudyCorner";
        return "ShotHandsPacking";
    }

    private static string ItemName(string itemId)
    {
        if (itemId == Sewing) return "针线盒";
        if (itemId == Lamp) return "台灯";
        if (itemId == Kettle) return "茶壶";
        return "旧收音机";
    }

    private static string ShortName(string itemId)
    {
        if (itemId == Sewing) return "针线";
        if (itemId == Lamp) return "台灯";
        if (itemId == Kettle) return "茶壶";
        return "收音机";
    }

    private static string PlaceDoneText(string itemId)
    {
        if (itemId == Sewing) return "针线盒放回藤篮。能听见母亲补衣服时的针脚声。";
        if (itemId == Lamp) return "台灯亮了。作业角露出半张钥匙标签。";
        return "茶壶回到茶盘上。另一半标签也对上了。";
    }

    private static string ShotSavedText(string shot)
    {
        if (shot == "empty") return "已保存：空旧屋。";
        if (shot == "study") return "已保存：临时住所的作业角。";
        return "已保存：整理物品的手。";
    }

    private static string RoomName(string id)
    {
        if (id == "S21") return "旧屋主室";
        if (id == "S22") return "临时住所";
        return "搬迁车与门廊";
    }

    private GameObject Room(string id, string spritePath)
    {
        GameObject go = new GameObject("Room_" + id);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = Load(spritePath);
        renderer.sortingOrder = -10;
        go.SetActive(false);
        return go;
    }

    private SpriteRenderer Overlay(string room, string name, string spritePath, Vector2 position, float scale)
    {
        SpriteRenderer renderer = SpriteObject(rooms[room].transform, name, Load(spritePath), position, scale, 5);
        renderer.enabled = false;
        return renderer;
    }

    private static SpriteRenderer SpriteObject(Transform parent, string name, Sprite sprite, Vector3 position, float scale, int order)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = new Vector3(scale, scale, 1f);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        return renderer;
    }

    private static L02Hotspot Hotspot(GameObject parent, string roomId, string action, string data, string captureId, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(action + "_" + data + captureId);
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = position;
        BoxCollider2D box = go.AddComponent<BoxCollider2D>();
        box.size = size;
        L02Hotspot hotspot = go.AddComponent<L02Hotspot>();
        hotspot.roomId = roomId;
        hotspot.action = action;
        hotspot.data = data;
        hotspot.captureId = captureId;
        return hotspot;
    }

    private static L02Hotspot Smallest(Collider2D[] hits)
    {
        L02Hotspot best = null;
        float bestArea = float.MaxValue;
        if (hits == null)
        {
            return null;
        }

        for (int i = 0; i < hits.Length; i++)
        {
            L02Hotspot hotspot = hits[i].GetComponent<L02Hotspot>();
            if (hotspot == null)
            {
                continue;
            }

            Vector3 size = hits[i].bounds.size;
            float area = size.x * size.y;
            if (area < bestArea)
            {
                bestArea = area;
                best = hotspot;
            }
        }

        return best;
    }

    private Sprite Load(string path)
    {
        Sprite sprite = Resources.Load<Sprite>(path);
        if (sprite == null)
        {
            Debug.LogError("缺少图片：" + path);
        }

        return sprite;
    }

    private RectTransform Panel(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Vector2 pivot)
    {
        GameObject go = new GameObject("Panel");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Image image = go.AddComponent<Image>();
        image.sprite = Resources.Load<Sprite>("ReviewUI/Frame");
        image.color = Color.white;
        return rect;
    }

    private TMP_Text Label(RectTransform parent, string text, float size)
    {
        GameObject go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        float width = parent.sizeDelta.x > 80f ? parent.sizeDelta.x - 32f : 640f;
        rect.sizeDelta = new Vector2(width, size + 28f);
        TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.text = text;
        label.fontSize = size;
        label.color = Ink;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.raycastTarget = false;
        return label;
    }

    private GameObject MakeButton(Transform parent, string text, Vector2 anchor, Vector2 position, Vector2 size, Vector2 pivot, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject(text);
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Image image = go.AddComponent<Image>();
        image.sprite = Resources.Load<Sprite>("ReviewUI/Button");
        image.color = Color.white;
        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(onClick);
        TMP_Text label = Label(rect, text, 28);
        label.alignment = TextAlignmentOptions.Center;
        return go;
    }
}

public class L02Hotspot : MonoBehaviour
{
    public string roomId;
    public string action;
    public string data;
    public string captureId;
}
