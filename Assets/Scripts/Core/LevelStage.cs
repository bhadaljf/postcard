using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelStage
{
    public static readonly Color Ink = new Color(0.216f, 0.306f, 0.345f, 1f);
    public static readonly Color Accent = new Color(0.753f, 0.494f, 0.259f, 1f);
    public static readonly Color Paper = new Color(0.953f, 0.910f, 0.820f, 0.96f);
    public static readonly Color PaperDim = new Color(0.910f, 0.860f, 0.760f, 0.96f);

    public readonly Dictionary<string, GameObject> Rooms = new Dictionary<string, GameObject>();
    public readonly Dictionary<string, SpriteRenderer> Overlays = new Dictionary<string, SpriteRenderer>();
    public readonly List<string> Items = new List<string>();

    public Camera Camera;
    public bool UiBusy;
    public string RoomId;
    public string Selected;
    public bool ContextCopy;
    public TMP_Text Objective;
    public TMP_Text Feedback;

    private TMP_FontAsset font;
    private readonly Dictionary<string, Image> slotImages = new Dictionary<string, Image>();
    private readonly Dictionary<string, Image> slotIcons = new Dictionary<string, Image>();
    private readonly Dictionary<string, TMP_Text> slotLabels = new Dictionary<string, TMP_Text>();
    private readonly Dictionary<string, Sprite> itemSprites = new Dictionary<string, Sprite>();
    private readonly Dictionary<string, string> shortNames = new Dictionary<string, string>();
    private GameObject phonePanel;
    private GameObject editorPanel;
    private GameObject socialPanel;
    private GameObject menuPanel;
    private TMP_Text menuStatus;
    private TMP_Text menuSubtitle;
    private AudioSource narration;
    private GameObject editButton;
    private GameObject inventoryBar;
    private TMP_Text phoneBody;
    private readonly TMP_Text[] phoneTasks = new TMP_Text[3];
    private readonly TMP_Text[] phoneChecks = new TMP_Text[3];
    private bool inventoryRequested;
    private LevelOverlayUI reviewOverlay;
    private HotspotHighlight highlight;
    private GameObject leftDoorButton, rightDoorButton;
    private LevelHotspot queuedDoor;
    private Image publishedImage;
    private TMP_Text publishedCopy;
    private TMP_Text commentText;
    private TMP_Text brandText;
    private TMP_Text noteText;
    private Image sceneryChoice;
    private Image contextChoice;

    public void Boot(TMP_FontAsset sourceFont)
    {
        font = sourceFont;
        Camera = Camera.main;
        if (UnityEngine.Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject events = new GameObject("EventSystem");
            events.AddComponent<EventSystem>();
            events.AddComponent<StandaloneInputModule>();
        }
    }

    public bool TakeClick(out LevelHotspot hotspot, out bool right)
    {
        hotspot = null;
        right = false;
        bool busy = UiBusy || (reviewOverlay != null && reviewOverlay.IsOpen);
        if (leftDoorButton != null) leftDoorButton.SetActive(!busy && FindDoor(false) != null);
        if (rightDoorButton != null) rightDoorButton.SetActive(!busy && FindDoor(true) != null);
        if (inventoryBar != null) inventoryBar.SetActive(inventoryRequested && !busy);
        if (Objective != null) Objective.transform.parent.gameObject.SetActive(!busy);
        if (Feedback != null) Feedback.transform.parent.gameObject.SetActive(!busy);
        if (Camera == null || busy)
        {
            highlight?.Clear();
            return false;
        }
        if (queuedDoor != null) { hotspot = queuedDoor; queuedDoor = null; return true; }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            highlight?.Clear();
            return false;
        }

        Vector3 screen = Input.mousePosition;
        screen.z = Mathf.Abs(Camera.transform.position.z);
        Vector2 world = Camera.ScreenToWorldPoint(screen);
        hotspot = Smallest(Physics2D.OverlapPointAll(world));
        highlight?.Show(hotspot != null ? hotspot.GetComponent<Collider2D>() : null);
        if (!Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1)) return false;
        right = Input.GetMouseButtonDown(1);
        return hotspot != null;
    }

    public GameObject MakeRoom(string id, string path)
    {
        GameObject go = new GameObject("Room_" + id);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = Load(path);
        renderer.sortingOrder = -10;
        go.SetActive(false);
        Rooms[id] = go;
        return go;
    }

    public void ShowRoom(string id, string roomName)
    {
        highlight?.Clear();
        RoomId = id;
        foreach (KeyValuePair<string, GameObject> pair in Rooms)
        {
            pair.Value.SetActive(pair.Key == id);
        }

        Say("当前：" + roomName);
    }

    public LevelHotspot Hotspot(string room, string action, string data, string capture, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(action + "_" + data);
        go.transform.SetParent(Rooms[room].transform, false);
        go.transform.localPosition = position;
        BoxCollider2D box = go.AddComponent<BoxCollider2D>();
        box.size = size;
        LevelHotspot hotspot = go.AddComponent<LevelHotspot>();
        hotspot.action = action;
        hotspot.data = data;
        hotspot.captureId = capture;
        return hotspot;
    }

    public SpriteRenderer Overlay(string room, string key, string path, Vector2 position, float scale, int order, bool visible)
    {
        SpriteRenderer renderer = Sprite(Rooms[room].transform, key, path, position, scale, order);
        renderer.enabled = visible;
        Overlays[key] = renderer;
        return renderer;
    }

    public SpriteRenderer Sprite(Transform parent, string name, string path, Vector2 position, float scale, int order)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = new Vector3(scale, scale, 1f);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = Load(path);
        renderer.sortingOrder = order;
        return renderer;
    }

    public void BuildHud(string[] itemIds, Dictionary<string, Sprite> icons, Dictionary<string, string> names)
    {
        GameObject canvasGo = new GameObject("LevelCanvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        Objective = Label(Panel(canvasGo.transform, new Vector2(0f, 1f), new Vector2(36f, -28f), new Vector2(860f, 120f), new Vector2(0f, 1f)), "目标", 28);
        Objective.rectTransform.sizeDelta = new Vector2(790, 92);
        Objective.enableAutoSizing = true; Objective.fontSizeMin = 20; Objective.fontSizeMax = 28;
        Feedback = Label(Panel(canvasGo.transform, new Vector2(0f, 1f), new Vector2(36f, -164f), new Vector2(1180f, 88f), new Vector2(0f, 1f)), "", 26);
        MakeButton(canvasGo.transform, "手机", new Vector2(1f, 0f), new Vector2(-24f, 24f), new Vector2(150f, 64f), new Vector2(1f, 0f), OpenPhone);
        MakeButton(canvasGo.transform, "道具", new Vector2(1f, 0f), new Vector2(-190f, 24f), new Vector2(150f, 64f), new Vector2(1f, 0f), ToggleInventory);
        editButton = MakeButton(canvasGo.transform, "编辑明信片", new Vector2(1f, 0.5f), new Vector2(-150f, 0f), new Vector2(230f, 72f), new Vector2(1f, 0.5f), OpenEditor);
        editButton.SetActive(false);

        RectTransform bar = Panel(canvasGo.transform, new Vector2(1f, 0f), new Vector2(-24f, 104f), new Vector2(820f, 150f), new Vector2(1f, 0f));
        inventoryBar = bar.gameObject;
        inventoryBar.SetActive(false);
        for (int i = 0; i < itemIds.Length; i++)
        {
            string id = itemIds[i];
            itemSprites[id] = icons.ContainsKey(id) ? icons[id] : null;
            shortNames[id] = names.ContainsKey(id) ? names[id] : id;
            RectTransform slot = Panel(bar, new Vector2(0f, 0.5f), new Vector2(20f + (i % 4) * 200f, i < 4 ? 28f : -40f), new Vector2(180f, 64f), new Vector2(0f, 0.5f));
            slotImages[id] = slot.GetComponent<Image>();
            GameObject iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(slot, false);
            Image icon = iconGo.AddComponent<Image>();
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            icon.enabled = false;
            RectTransform iconRect = icon.rectTransform;
            iconRect.sizeDelta = new Vector2(48f, 48f);
            iconRect.anchoredPosition = new Vector2(-52f, 0f);
            slotIcons[id] = icon;
            TMP_Text slotLabel = Label(slot, "", 22);
            slotLabel.alignment = TextAlignmentOptions.Center;
            slotLabel.rectTransform.anchoredPosition = new Vector2(24f, 0f);
            slotLabels[id] = slotLabel;
            string captured = id;
            Button button = slot.gameObject.AddComponent<Button>();
            button.targetGraphic = slotImages[id];
            button.onClick.AddListener(() => Select(captured));
        }

        BuildPhone(canvasGo.transform);
        BuildSocial(canvasGo.transform);
        highlight = canvasGo.AddComponent<HotspotHighlight>();
        reviewOverlay = canvasGo.AddComponent<LevelOverlayUI>();
        reviewOverlay.Build(font, () => !UiBusy);
        leftDoorButton = MakeButton(canvasGo.transform, "‹", new Vector2(0, .5f), new Vector2(30, 0), new Vector2(84, 76), new Vector2(0, .5f), () => queuedDoor = FindDoor(false));
        rightDoorButton = MakeButton(canvasGo.transform, "›", new Vector2(1, .5f), new Vector2(-30, 0), new Vector2(84, 76), new Vector2(1, .5f), () => queuedDoor = FindDoor(true));
    }

    private LevelHotspot FindDoor(bool right)
    {
        if (RoomId == null || !Rooms.TryGetValue(RoomId, out var room)) return null;
        foreach (var hotspot in room.GetComponentsInChildren<LevelHotspot>())
            if (hotspot.action == "door" && (hotspot.transform.localPosition.x > 0) == right) return hotspot;
        return null;
    }

    public void Capture(string id, Action capture, Func<string> result)
    {
        string level = SceneManager.GetActiveScene().name.Substring(0, 3);
        string[] ids = level == "L03" ? new[] { "portfolio", "pack", "hands" } : level == "L04" ? new[] { "cleaning", "coldpack", "supply" } : level == "L05" ? new[] { "fence", "timeline", "play" } : new[] { "cards", "notes", "stamp" };
        int index = Array.IndexOf(ids, id);
        Sprite[] photos = Resources.LoadAll<Sprite>(level + "/CaptureShots");
        Array.Sort(photos, (a, b) => string.CompareOrdinal(a.name, b.name));
        var shots = new List<Sprite>();
        foreach (var photo in photos) if (photo.name.StartsWith("SHOT")) shots.Add(photo);
        reviewOverlay.OpenCamera(capture, result, index >= 0 && index < shots.Count ? shots[index] : null);
    }

    public void AddMenuPictures(params string[] paths)
    {
        if (menuPanel == null) return;
        // Recording menus already have a dedicated subtitle below the playback buttons.
        if (menuStatus != null) menuStatus.gameObject.SetActive(false);
        var rect = menuPanel.GetComponent<RectTransform>();
        rect.sizeDelta += new Vector2(0, 300);
        menuPanel.GetComponentInChildren<TMP_Text>().rectTransform.anchoredPosition = new Vector2(0, rect.sizeDelta.y / 2 - 150);
        menuPanel.GetComponentInChildren<TMP_Text>().alignment = TextAlignmentOptions.Center;
        foreach (var button in menuPanel.GetComponentsInChildren<Button>())
        {
            var buttonRect = button.GetComponent<RectTransform>();
            buttonRect.anchoredPosition += new Vector2(0, buttonRect.anchorMin.y == 1 ? -50 : 24);
        }
        int index = 0;
        foreach (string path in paths)
        {
            var go = new GameObject("RecordingWaveform", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(menuPanel.transform, false);
            var image = go.GetComponent<Image>(); image.sprite = Load(path); image.preserveAspect = true; image.raycastTarget = false;
            image.rectTransform.anchoredPosition = new Vector2((index - 1) * 240, -rect.sizeDelta.y / 2 + 220);
            image.rectTransform.sizeDelta = new Vector2(220, 120);
            var caption = Label(rect, new[] { "骆驼叫声", "围栏争执", "事后交谈" }[index], 22);
            caption.alignment = TextAlignmentOptions.Center;
            caption.rectTransform.anchoredPosition = new Vector2((index++ - 1) * 240, -rect.sizeDelta.y / 2 + 305);
            caption.rectTransform.sizeDelta = new Vector2(220, 45);
        }
        menuSubtitle = Label(rect, "旁白演示：选择一段播放。", 20);
        menuSubtitle.rectTransform.anchoredPosition = new Vector2(0, -72);
        menuSubtitle.rectTransform.sizeDelta = new Vector2(740, 70);
    }

    public void PlayNarration(string resourcePath)
    {
        AudioClip clip = Resources.Load<AudioClip>(resourcePath);
        if (clip == null) { Say("这段旁白还没有准备好。"); return; }
        if (narration == null)
        {
            narration = Objective.canvas.gameObject.AddComponent<AudioSource>();
            narration.playOnAwake = false; narration.spatialBlend = 0; narration.volume = .8f;
        }
        narration.Stop(); narration.clip = clip; narration.Play();
    }

    public void SetEditVisible(bool visible)
    {
        if (editButton != null)
        {
            editButton.SetActive(visible);
        }
    }

    public void BuildEditor(string left, string right, Action publish)
    {
        Transform canvas = Objective.canvas.transform;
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
        Array.Sort(previews, (a, b) => string.CompareOrdinal(a.name, b.name));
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
        sceneryChoice = MakeButton(panel, left, new Vector2(0.5f, 0.5f), new Vector2(-300f, -120f), new Vector2(500f, 120f), new Vector2(0.5f, 0.5f), () => Choose(false)).GetComponent<Image>();
        contextChoice = MakeButton(panel, right, new Vector2(0.5f, 0.5f), new Vector2(300f, -120f), new Vector2(500f, 120f), new Vector2(0.5f, 0.5f), () => Choose(true)).GetComponent<Image>();
        MakeButton(panel, "发布", new Vector2(0.5f, 0f), new Vector2(-120f, 84f), new Vector2(200f, 72f), new Vector2(0.5f, 0f), () => publish());
        MakeButton(panel, "返回", new Vector2(0.5f, 0f), new Vector2(120f, 84f), new Vector2(200f, 72f), new Vector2(0.5f, 0f), CloseEditor);
        Choose(false);
    }

    public void SetNextScene(string sceneName)
    {
        if (socialPanel == null || string.IsNullOrEmpty(sceneName))
        {
            return;
        }

        MakeButton(socialPanel.transform, "下一关", new Vector2(0.5f, 0f), new Vector2(140f, 84f), new Vector2(200f, 68f), new Vector2(0.5f, 0f), () => SceneManager.LoadScene(sceneName));
    }

    public void OpenMenu(string title, params (string label, Action action)[] entries)
    {
        CloseMenu();
        Transform canvas = Objective.canvas.transform;
        RectTransform panel = Panel(canvas, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(860f, 390f + entries.Length * 78f), new Vector2(0.5f, 0.5f));
        menuPanel = panel.gameObject;
        Label(panel, title, 30).rectTransform.anchoredPosition = new Vector2(0f, panel.sizeDelta.y * 0.5f - 110f);
        for (int i = 0; i < entries.Length; i++)
        {
            (string label, Action action) entry = entries[i];
            Action captured = entry.action;
            MakeButton(panel, entry.label, new Vector2(0.5f, 1f), new Vector2(0f, -170f - i * 76f), new Vector2(720f, 64f), new Vector2(0.5f, 1f), () => captured());
        }

        menuStatus = Label(panel, Feedback != null ? Feedback.text : "", 24);
        menuStatus.name = "MenuStatus";
        menuStatus.rectTransform.anchorMin = menuStatus.rectTransform.anchorMax = new Vector2(.5f, 0);
        menuStatus.rectTransform.anchoredPosition = new Vector2(0, 180);
        menuStatus.rectTransform.sizeDelta = new Vector2(740, 76);
        MakeButton(panel, "关闭", new Vector2(0.5f, 0f), new Vector2(0f, 80f), new Vector2(180f, 56f), new Vector2(0.5f, 0f), CloseMenu);
        UiBusy = true;
    }

    public void CloseMenu()
    {
        if (narration != null) narration.Stop();
        menuStatus = null;
        menuSubtitle = null;
        if (menuPanel != null)
        {
            UnityEngine.Object.Destroy(menuPanel);
            menuPanel = null;
        }

        UiBusy = (phonePanel != null && phonePanel.activeSelf) || (editorPanel != null && editorPanel.activeSelf) || (socialPanel != null && socialPanel.activeSelf);
    }

    public void Select(string id)
    {
        if (!Items.Contains(id))
        {
            Say("这一格是空的。");
            return;
        }

        Selected = Selected == id ? null : id;
        Say(Selected == null ? "取消选择。" : "已选中" + shortNames[id] + "。");
        RefreshItems();
        if (Selected != null && reviewOverlay != null)
            reviewOverlay.ShowMessage("道具 · " + shortNames[id], "已选中这件道具。\n关闭后，点击场景中对应的位置使用。", itemSprites[id]);
    }

    public void Hold(string id)
    {
        if (!Items.Contains(id))
        {
            Items.Add(id);
        }

        Selected = id;
        RefreshItems();
    }

    public void Drop(string id)
    {
        Items.Remove(id);
        if (Selected == id)
        {
            Selected = null;
        }

        RefreshItems();
    }

    public void RefreshItems()
    {
        foreach (KeyValuePair<string, Image> pair in slotImages)
        {
            bool owned = Items.Contains(pair.Key);
            pair.Value.color = Selected == pair.Key ? Accent : Paper;
            Image icon = slotIcons[pair.Key];
            icon.enabled = owned && itemSprites[pair.Key] != null;
            icon.sprite = owned ? itemSprites[pair.Key] : null;
            slotLabels[pair.Key].text = owned ? shortNames[pair.Key] : "";
        }
    }

    public void ToggleInventory()
    {
        if (inventoryBar != null)
        {
            inventoryRequested = !inventoryRequested;
            inventoryBar.SetActive(inventoryRequested && !UiBusy);
        }
    }

    public void SetPhone(string body)
    {
        if (phoneBody != null)
        {
            var intro = new List<string>();
            int row = 0;
            foreach (string line in body.Split('\n'))
            {
                if ((line.StartsWith("☐") || line.StartsWith("☑")) && row < 3)
                {
                    phoneTasks[row].text = line.Substring(1).Trim();
                    phoneChecks[row++].text = line.StartsWith("☑") ? "X" : "";
                }
                else if (!string.IsNullOrWhiteSpace(line)) intro.Add(line);
            }
            phoneBody.text = string.Join("\n", intro);
        }
    }

    public void Say(string message)
    {
        if (menuStatus != null) menuStatus.text = message;
        if (menuSubtitle != null) menuSubtitle.text = message;
        if (Feedback != null)
        {
            Feedback.text = message;
        }

        Debug.Log(message);
    }

    public void SetObjective(string text)
    {
        if (Objective != null)
        {
            Objective.text = "当前目标：" + text;
        }
    }

    public void ShowPublished(string copy, string feedback, Sprite photo)
    {
        if (editorPanel != null)
        {
            editorPanel.SetActive(false);
        }

        CloseMenu();
        publishedCopy.text = copy;
        var comments = new List<string>();
        var brands = new List<string>();
        var notes = new List<string>();
        foreach (string line in feedback.Split('\n'))
        {
            if (line.StartsWith("林遥")) notes.Add(line);
            else if (line.Contains("品牌")) brands.Add(line);
            else if (!string.IsNullOrWhiteSpace(line)) comments.Add(line);
        }
        commentText.text = "评论\n\n" + string.Join("\n", comments);
        brandText.text = "品牌反馈\n\n" + (brands.Count == 0 ? "暂无新消息" : string.Join("\n", brands));
        noteText.text = "林遥手记\n\n" + (notes.Count == 0 ? "暂无手记" : string.Join("\n", notes));
        publishedImage.sprite = photo;
        publishedImage.enabled = photo != null;
        socialPanel.SetActive(true);
        UiBusy = true;
    }

    public Sprite Load(string path)
    {
        Sprite sprite = Resources.Load<Sprite>(path);
        if (sprite == null)
        {
            Debug.LogError("缺少图片：" + path);
        }

        return sprite;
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
        publishedCopy = Label(panel, "", 30);
        publishedCopy.rectTransform.anchoredPosition = new Vector2(-450f, -100f);
        publishedCopy.rectTransform.sizeDelta = new Vector2(640f, 100f);
        commentText = Label(panel, "", 26);
        commentText.rectTransform.anchoredPosition = new Vector2(350f, 200f);
        commentText.rectTransform.sizeDelta = new Vector2(640f, 220f);
        commentText.alignment = TextAlignmentOptions.TopLeft;
        brandText = Label(panel, "", 26);
        brandText.rectTransform.anchoredPosition = new Vector2(350, -80);
        brandText.rectTransform.sizeDelta = new Vector2(640, 220);
        brandText.alignment = TextAlignmentOptions.TopLeft;
        noteText = Label(panel, "", 24);
        noteText.rectTransform.anchoredPosition = new Vector2(-450, -240);
        noteText.rectTransform.sizeDelta = new Vector2(640, 150);
        noteText.alignment = TextAlignmentOptions.TopLeft;
        MakeButton(panel, "继续", new Vector2(0.5f, 0f), new Vector2(-140f, 84f), new Vector2(200f, 68f), new Vector2(0.5f, 0f), CloseSocial);
    }

    private void OpenPhone()
    {
        phonePanel.SetActive(true);
        UiBusy = true;
    }

    private void ClosePhone()
    {
        phonePanel.SetActive(false);
        UiBusy = (editorPanel != null && editorPanel.activeSelf) || (socialPanel != null && socialPanel.activeSelf) || menuPanel != null;
    }

    private void OpenEditor()
    {
        editorPanel.SetActive(true);
        UiBusy = true;
    }

    private void CloseEditor()
    {
        editorPanel.SetActive(false);
        UiBusy = socialPanel.activeSelf || menuPanel != null;
    }

    private void CloseSocial()
    {
        socialPanel.SetActive(false);
        UiBusy = false;
    }

    private void Choose(bool context)
    {
        ContextCopy = context;
        if (sceneryChoice != null)
        {
            sceneryChoice.sprite = Resources.Load<Sprite>(context ? "ReviewUI/Button" : "ReviewUI/Selected");
        }

        if (contextChoice != null)
        {
            contextChoice.sprite = Resources.Load<Sprite>(context ? "ReviewUI/Selected" : "ReviewUI/Button");
        }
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
        float width = parent.sizeDelta.x > 80f ? parent.sizeDelta.x - 36f : 720f;
        rect.sizeDelta = new Vector2(width, size + 36f);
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
        TMP_Text label = Label(rect, text, 26);
        label.alignment = TextAlignmentOptions.Center;
        return go;
    }

    private static LevelHotspot Smallest(Collider2D[] hits)
    {
        LevelHotspot best = null;
        float bestArea = float.MaxValue;
        if (hits == null)
        {
            return null;
        }

        for (int i = 0; i < hits.Length; i++)
        {
            LevelHotspot hotspot = hits[i].GetComponent<LevelHotspot>();
            if (hotspot == null)
            {
                continue;
            }

            Vector3 size = hits[i].bounds.size;
            float area = Mathf.Abs(size.x * size.y);
            if (area < bestArea)
            {
                bestArea = area;
                best = hotspot;
            }
        }

        return best;
    }
}

public class LevelHotspot : MonoBehaviour
{
    public string action;
    public string data;
    public string captureId;
}
