using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>First-level presentation only; gameplay state remains owned by GameStateManager.</summary>
[DefaultExecutionOrder(200)]
public class L01ReviewUI : MonoBehaviour
{
    [SerializeField] private Sprite kitSprite;
    [SerializeField] private Sprite cardSprite;
    [SerializeField] private Sprite frameSprite;
    [SerializeField] private Sprite viewfinderSprite;
    [SerializeField] private Sprite drinkPhoto;
    [SerializeField] private Sprite tablePhoto;
    [SerializeField] private Sprite workPhoto;
    private GameObject cameraPanel;
    private InteractionObject cameraTarget;
    private GameObject phone, editor, social, objective, feedback, tools, details;
    private TMP_Text detailText, inventoryText, category;
    private TMP_Text feedbackBody;
    private GameObject roomRoot;
    private bool repairHidesRoom, roomWasActive;
    private Image inventoryIcon;
    private Image detailIcon;
    private GameObject leftArrow, rightArrow, phoneOpener;
    private TMP_FontAsset font;
    private GameStateManager state;
    private InteractionManager interactions;
    private float previousTimeScale = 1f;
    private bool paused;
    private static L01ReviewUI current;
    public static bool BlocksWorld => current != null && current.Modal;
    private bool RepairOpen => WaterRepairPuzzle.Instance != null && WaterRepairPuzzle.Instance.IsOpen;
    private bool Modal => Active(phone) || Active(editor) || Active(social) || Active(details) || Active(cameraPanel);
    private static bool Active(GameObject go) => go != null && go.activeInHierarchy;

    private void Start()
    {
        current = this;
        phone = Find("TaskPhonePanel"); editor = Find("PostcardEditorPanel");
        social = Find("SocialFeedbackPanel"); objective = Find("ObjectivePanel");
        feedback = Find("FeedbackPanel");
        phoneOpener = Find("OpenPhoneButton");
        state = GameStateManager.Instance;
        interactions = InteractionManager.Instance;
        var original = Find("FeedbackText");
        foreach (var root in gameObject.scene.GetRootGameObjects()) if (root.name == "RoomRoot") roomRoot = root;
        font = original != null ? original.GetComponent<TMP_Text>().font : TMP_Settings.defaultFontAsset;
        SetText("TitleText", "手机");
        SetText("InstructionText", "左键查看、交谈、拾取；右键取景。\n先拍饮料和餐桌，再去厨房交谈。\n修好供水、取得同意后拍配饮台。\n点击门洞或两侧箭头切换房间。");
        var instructions = Find("InstructionText");
        if (instructions != null) instructions.GetComponent<TMP_Text>().fontSize = 20;
        if (original != null)
        {
            var text = original.GetComponent<TMP_Text>();
            feedbackBody = text;
            text.text = "先拍摄桌上的柠檬饮料和餐桌，再去厨房与女主人交谈。";
            text.fontSize = 28;
            text.rectTransform.anchoredPosition = new Vector2(0, -12);
            text.rectTransform.sizeDelta = new Vector2(1100, 92);
        }
        category = Label(feedback.transform, "FeedbackCategory", "探索提示", new Vector2(-510, 54), new Vector2(120, 28), 20);
        category.color = new Color(1f, .83f, .5f);
        BuildTools();
        BuildDetails();
        BuildCamera();
        leftArrow = Find("ReviewLeftArrow"); rightArrow = Find("ReviewRightArrow");
        if (state != null) state.OnStateChanged += StateChanged;
        if (interactions != null) interactions.OnInteractionFeedback += FeedbackChanged;
        RefreshInventory();
    }

    private GameObject Find(string name)
    {
        foreach (var rect in FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (rect.name.Replace(" ", "") == name.Replace(" ", "") && rect.gameObject.scene == gameObject.scene) return rect.gameObject;
        return null;
    }

    private void SetText(string name, string value)
    {
        var go = Find(name);
        if (go != null && go.TryGetComponent<TMP_Text>(out var text)) text.text = value;
    }

    private void BuildTools()
    {
        tools = Panel(transform, "ReviewTools", new Vector2(.5f, 0), new Vector2(0, 48), new Vector2(880, 76), new Color(.95f, .91f, .82f, .98f));
        Button(tools.transform, "InventoryButton", "道具", new Vector2(-340, 0), new Vector2(150, 60), ShowInventory);
        var iconGo = new GameObject("RepairKitIcon", typeof(RectTransform), typeof(Image));
        iconGo.transform.SetParent(tools.transform, false);
        inventoryIcon = iconGo.GetComponent<Image>(); inventoryIcon.sprite = kitSprite; inventoryIcon.preserveAspect = true; inventoryIcon.raycastTarget = false;
        iconGo.GetComponent<RectTransform>().sizeDelta = new Vector2(62, 62);
        iconGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(-205, 0);
        inventoryText = Label(tools.transform, "InventoryStatus", "", new Vector2(-30, 0), new Vector2(280, 64), 22);
        Button(tools.transform, "ControlsButton", "操作说明", new Vector2(195, 0), new Vector2(170, 60), ShowHelp);
        Button(tools.transform, "PauseButton", "暂停", new Vector2(360, 0), new Vector2(120, 60), ShowPause);
        Button(transform, "ReviewLeftArrow", "‹ 返回", new Vector2(-1, 0), new Vector2(160, 70), () => Navigate(false));
        Button(transform, "ReviewRightArrow", "前往 ›", new Vector2(1, 0), new Vector2(160, 70), () => Navigate(true));
        var left = Find("ReviewLeftArrow").GetComponent<RectTransform>(); left.anchorMin = left.anchorMax = new Vector2(0, .5f); left.anchoredPosition = new Vector2(100, 0);
        var right = Find("ReviewRightArrow").GetComponent<RectTransform>(); right.anchorMin = right.anchorMax = new Vector2(1, .5f); right.anchoredPosition = new Vector2(-100, 0);
    }

    private void BuildDetails()
    {
        details = Panel(transform, "ReviewDetailOverlay", new Vector2(.5f,.5f), Vector2.zero, Vector2.zero, new Color(0,0,0,.72f));
        var full = details.GetComponent<RectTransform>(); full.anchorMin = Vector2.zero; full.anchorMax = Vector2.one; full.sizeDelta = Vector2.zero;
        var paper = Panel(details.transform, "Paper", new Vector2(.5f,.5f), Vector2.zero, new Vector2(880, 540), new Color(.97f,.93f,.84f));
        detailText = Label(paper.transform, "DetailBody", "", new Vector2(0,50), new Vector2(760,340), 28);
        var icon = new GameObject("DetailIcon", typeof(RectTransform), typeof(Image));
        icon.transform.SetParent(paper.transform, false);
        detailIcon = icon.GetComponent<Image>(); detailIcon.preserveAspect = true; detailIcon.raycastTarget = false;
        icon.GetComponent<RectTransform>().sizeDelta = new Vector2(220, 240);
        icon.GetComponent<RectTransform>().anchoredPosition = new Vector2(-270, 30);
        Button(paper.transform, "CloseDetails", "返回游戏", new Vector2(0,-190), new Vector2(220,64), CloseDetails);
        details.SetActive(false);
    }

    private void BuildCamera()
    {
        cameraPanel = Panel(transform, "ReviewCamera", new Vector2(.5f,.5f), Vector2.zero, Vector2.zero, new Color(0,0,0,.15f));
        var rect = cameraPanel.GetComponent<RectTransform>(); rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.sizeDelta = Vector2.zero;
        var frame = Panel(cameraPanel.transform, "Viewfinder", new Vector2(.5f,.5f), Vector2.zero, new Vector2(1600,900), Color.white);
        frame.GetComponent<Image>().sprite = viewfinderSprite; frame.GetComponent<Image>().raycastTarget = false;
        Label(cameraPanel.transform, "CameraHint", "对准素材，点击快门拍摄；未获同意时无法拍摄配饮台。", new Vector2(0,360), new Vector2(1000,60), 26);
        Button(cameraPanel.transform, "Shutter", "拍摄", new Vector2(0,-360), new Vector2(200,72), CaptureSelected);
        Button(cameraPanel.transform, "ExitCamera", "退出取景", new Vector2(650,-360), new Vector2(200,72), () => cameraPanel.SetActive(false));
        cameraPanel.SetActive(false);
    }
    public static bool RequestCapture(InteractionObject target)
    {
        if (current == null) return false;
        current.cameraTarget = target;
        current.cameraPanel.SetActive(true);
        current.cameraPanel.transform.SetAsLastSibling();
        return true;
    }
    public void CaptureSelected()
    {
        if (cameraTarget == null) return;
        cameraPanel.SetActive(false);
        string message = cameraTarget.Capture();
        bool saved = message.StartsWith("已拍摄");
        if (interactions != null) interactions.Report(message);
        ShowDetails((saved ? "素材已保存" : "拍摄提示") + "\n\n" + PlayerMessage(message));
        if (saved)
        {
            Sprite photo = cameraTarget.DisplayName.Contains("柠檬") ? drinkPhoto : cameraTarget.DisplayName.Contains("餐桌") ? tablePhoto : workPhoto;
            ShowDetailImage(photo);
        }
    }

    public void ShowHelp() => ShowDetails("操作说明\n\n左键：查看物品、与人物交谈、拾取道具。\n右键：拍摄可记录的素材。\n点击门洞或两侧箭头切换房间。\n维修时：拖到圆圈，或点选零件再点圆圈；右键退出。\n三段素材齐全后，选择文案并发布明信片。");
    public void ShowInventory()
    {
        bool owned = state != null && state.GetState("RepairKitOwned");
        bool used = state != null && state.GetState("WaterRestored");
        ShowDetails(used ? "道具 · 修复套件\n\n已经用于连接备用供水，饭店恢复了用水。\n接下来回厨房，与女主人交谈取得拍摄同意。" : owned ? "道具 · 修复套件\n\n包含密封圈、软管和卡箍。\n在储物间点击备用水桶，进入维修特写，按提示安装。" : "道具栏\n\n还没有获得道具。\n与厨房女主人交谈后，去储物间的工具箱寻找修复套件。");
        if (owned) ShowDetailImage(kitSprite);
    }
    public void ShowPause()
    {
        previousTimeScale = Time.timeScale; Time.timeScale = 0; paused = true;
        ShowDetails("游戏已暂停\n\n点击下方按钮或按 Esc 继续。\n当前拍摄与维修进度会保留。");
    }
    private void ShowDetails(string text)
    {
        detailText.text = text; detailIcon.enabled = false;
        detailText.rectTransform.anchoredPosition = new Vector2(0,50);
        detailText.rectTransform.sizeDelta = new Vector2(760,340);
        details.SetActive(true); details.transform.SetAsLastSibling();
    }
    private void ShowDetailImage(Sprite sprite)
    {
        detailIcon.sprite = sprite; detailIcon.enabled = sprite != null;
        detailText.rectTransform.anchoredPosition = new Vector2(120,50);
        detailText.rectTransform.sizeDelta = new Vector2(480,340);
    }
    public void CloseDetails()
    {
        if (paused) { Time.timeScale = previousTimeScale; paused = false; }
        details.SetActive(false);
    }
    private void Navigate(bool forward)
    {
        string room = RoomManager.Instance.CurrentRoomId;
        string target = forward ? (room == "S01" ? "S02" : "S03") : (room == "S03" ? "S02" : "S01");
        RoomManager.Instance.ShowRoom(target);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !RepairOpen)
        {
            if (Active(details)) CloseDetails();
            else if (!Modal) ShowPause();
        }
    }
    private void LateUpdate()
    {
        if (roomRoot != null && RepairOpen != repairHidesRoom)
        {
            if (RepairOpen) { roomWasActive = roomRoot.activeSelf; roomRoot.SetActive(false); }
            else roomRoot.SetActive(roomWasActive);
            repairHidesRoom = RepairOpen;
        }
        bool hidden = Modal || RepairOpen;
        if (objective != null) objective.SetActive(!hidden);
        if (feedback != null) feedback.SetActive(!Modal);
        tools.SetActive(!hidden);
        string room = RoomManager.Instance != null ? RoomManager.Instance.CurrentRoomId : "S01";
        leftArrow.SetActive(!hidden && room != "S01");
        rightArrow.SetActive(!hidden && room != "S03");
        // Keep the phone unavailable while a repair/detail view is covering the room.
        if (phoneOpener != null) phoneOpener.SetActive(!hidden);
    }
    private void StateChanged(string id, bool value) => RefreshInventory();
    private void RefreshInventory()
    {
        bool owned = state != null && state.GetState("RepairKitOwned");
        bool used = state != null && state.GetState("WaterRestored");
        inventoryIcon.enabled = owned;
        inventoryText.text = !owned ? "尚未获得道具" : used ? "修复套件 · 已使用" : "修复套件 · 可使用";
    }
    private void FeedbackChanged(string message)
    {
        if (feedbackBody != null) feedbackBody.text = PlayerMessage(message);
        category.text = message.Contains("拍摄") ? "拍摄提示" : message.Contains("获得") || message.Contains("道具") ? "道具提示" : message.Contains("女主人") ? "人物交谈" : "探索提示";
        if (message.StartsWith("餐桌：") && cardSprite != null && !RepairOpen && !Modal)
        {
            ShowDetails("调查 · 餐桌上的旧明信片\n\n" + PlayerMessage(message));
            ShowDetailImage(cardSprite);
        }
    }
    private void OnDestroy()
    {
        if (state != null) state.OnStateChanged -= StateChanged;
        if (interactions != null) interactions.OnInteractionFeedback -= FeedbackChanged;
        if (paused) Time.timeScale = previousTimeScale;
        if (repairHidesRoom && roomRoot != null) roomRoot.SetActive(roomWasActive);
        if (current == this) current = null;
    }
    private GameObject Panel(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = anchor; rect.anchoredPosition = position; rect.sizeDelta = size;
        var image = go.GetComponent<Image>(); image.color = color;
        if (frameSprite != null && name != "ReviewDetailOverlay" && name != "ReviewCamera") image.sprite = frameSprite;
        return go;
    }
    private TMP_Text Label(Transform parent, string name, string text, Vector2 position, Vector2 size, int fontSize)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)); go.transform.SetParent(parent, false);
        var label = go.GetComponent<TextMeshProUGUI>(); label.font = font; label.fontSize = fontSize; label.text = text;
        label.color = new Color(.25f,.21f,.18f); label.alignment = TextAlignmentOptions.MidlineLeft; label.textWrappingMode = TextWrappingModes.Normal; label.raycastTarget = false;
        label.rectTransform.anchoredPosition = position; label.rectTransform.sizeDelta = size; return label;
    }
    private void Button(Transform parent, string name, string text, Vector2 position, Vector2 size, Action action)
    {
        var go = Panel(parent, name, new Vector2(.5f,.5f), position, size, Color.white);
        var button = go.AddComponent<Button>(); button.targetGraphic = go.GetComponent<Image>(); button.onClick.AddListener(() => action());
        Label(go.transform, "Label", text, Vector2.zero, size - new Vector2(16,8), 24).alignment = TextAlignmentOptions.Center;
    }
    public static string PlayerMessage(string message)
    {
        if (string.IsNullOrEmpty(message)) return "";
        message = Regex.Replace(message, @"[（(]S\d+[）)]", "");
        message = Regex.Replace(message, @"[，,]?\s*解锁片段\s+shot_\w+[。.]?", "");
        return message.Trim();
    }
}
