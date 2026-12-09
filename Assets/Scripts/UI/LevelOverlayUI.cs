using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shared presentation for levels 2-6. Capture validation remains in each level's rules.
public class LevelOverlayUI : MonoBehaviour
{
    private TMP_FontAsset font;
    private Func<bool> canOpen;
    private GameObject toolbar, overlay;
    private float resumeScale = 1;
    private bool paused;
    private bool resumeAudioPause;
    public bool IsOpen => overlay != null;

    public void Build(TMP_FontAsset sourceFont, Func<bool> available)
    {
        font = sourceFont; canOpen = available;
        toolbar = Box(transform, "ReviewToolbar", new Vector2(-680, -480), new Vector2(470, 66), false);
        Button(toolbar.transform, "操作说明", new Vector2(-110, 0), new Vector2(240, 60), () => ShowMessage("操作说明", "左键：调查、交谈、拾取和使用道具。\n右键：对可拍摄的内容取景，再点击快门。\n道具栏：先选中物品，再点击使用位置。\n点击房间两侧的门洞切换场景。\n素材齐全并取得同意后，编辑并发布明信片。", null));
        Button(toolbar.transform, "暂停", new Vector2(130, 0), new Vector2(170, 60), Pause);
    }

    private void Update()
    {
        if (toolbar == null || canOpen == null) return;
        toolbar.SetActive(!IsOpen && canOpen());
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsOpen) Close();
            else if (canOpen()) Pause();
        }
    }

    public void Pause()
    {
        if (IsOpen || !canOpen()) return;
        resumeScale = Time.timeScale; paused = true; Time.timeScale = 0;
        resumeAudioPause = AudioListener.pause; AudioListener.pause = true;
        ShowMessage("游戏已暂停", "进度已保留在本次游戏中。\n点击继续或按 Esc 返回。", null);
    }

    public void OpenCamera(Action capture, Func<string> result, Sprite photo)
    {
        if (IsOpen || !canOpen()) return;
        NewOverlay();
        var frame = Box(overlay.transform, "Viewfinder", Vector2.zero, new Vector2(1800, 1012), false);
        frame.GetComponent<Image>().sprite = Resources.Load<Sprite>("ReviewUI/Viewfinder");
        frame.GetComponent<Image>().raycastTarget = false;
        var hint = Box(overlay.transform, "CameraHint", new Vector2(0, 430), new Vector2(1060, 64), false);
        Text(hint.transform, "取景中 · 点击拍摄；按 Esc 或退出返回", Vector2.zero, new Vector2(1000, 58), 28);
        Button(overlay.transform, "拍摄", new Vector2(0, -420), new Vector2(220, 76), () =>
        {
            Close(); capture();
            string message = result();
            ShowMessage(message.StartsWith("已保存") ? "素材已保存" : "拍摄提示", message, message.StartsWith("已保存") ? photo : null);
        });
        Button(overlay.transform, "退出取景", new Vector2(700, -420), new Vector2(220, 76), Close);
    }

    public void ShowMessage(string title, string message, Sprite image)
    {
        if (overlay != null) Close();
        NewOverlay();
        var paper = Box(overlay.transform, "DetailPaper", Vector2.zero, new Vector2(1100, 660), false);
        Text(paper.transform, title, new Vector2(0, 225), new Vector2(960, 70), 36);
        Text(paper.transform, message, new Vector2(image == null ? 0 : 220, 15), new Vector2(image == null ? 960 : 480, 360), 28);
        if (image != null)
        {
            var picture = Box(paper.transform, "DetailImage", new Vector2(-280, 15), new Vector2(460, 330), false).GetComponent<Image>();
            picture.sprite = image; picture.preserveAspect = true; picture.raycastTarget = false;
        }
        Button(paper.transform, "继续", new Vector2(0, -250), new Vector2(220, 72), Close);
    }

    private void NewOverlay()
    {
        overlay = Box(transform, "LevelReviewOverlay", Vector2.zero, Vector2.zero, true);
        overlay.transform.SetAsLastSibling();
    }

    public void Close()
    {
        if (overlay != null) { overlay.SetActive(false); Destroy(overlay); overlay = null; }
        if (paused) { Time.timeScale = resumeScale; AudioListener.pause = resumeAudioPause; paused = false; }
    }
    private void OnDestroy() { if (paused) { Time.timeScale = resumeScale; AudioListener.pause = resumeAudioPause; } }

    private GameObject Box(Transform parent, string name, Vector2 position, Vector2 size, bool full)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>(); rect.sizeDelta = size; rect.anchoredPosition = position;
        var image = go.GetComponent<Image>();
        if (full) { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; image.color = new Color(0, 0, 0, .5f); }
        else image.sprite = Resources.Load<Sprite>("ReviewUI/Frame");
        return go;
    }
    private void Text(Transform parent, string text, Vector2 position, Vector2 size, int fontSize)
    {
        var go = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI)); go.transform.SetParent(parent, false);
        var label = go.GetComponent<TextMeshProUGUI>(); label.font = font; label.fontSize = fontSize; label.text = text;
        label.color = LevelStage.Ink; label.textWrappingMode = TextWrappingModes.Normal; label.raycastTarget = false;
        label.rectTransform.anchoredPosition = position; label.rectTransform.sizeDelta = size;
    }
    private void Button(Transform parent, string text, Vector2 position, Vector2 size, Action action)
    {
        var go = Box(parent, text, position, size, false);
        var image = go.GetComponent<Image>(); image.sprite = Resources.Load<Sprite>("ReviewUI/Button");
        var button = go.AddComponent<Button>(); button.targetGraphic = image; button.onClick.AddListener(() => action());
        Text(go.transform, text, Vector2.zero, size - new Vector2(24, 12), 26);
        go.GetComponentInChildren<TMP_Text>().alignment = TextAlignmentOptions.Center;
    }
}
