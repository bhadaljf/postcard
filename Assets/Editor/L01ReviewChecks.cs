using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Deliberately opt-in: exercises UI state transitions without changing saved gameplay progress.
[InitializeOnLoad]
public static class L01ReviewChecks
{
    private static double readyAt;
    static L01ReviewChecks() { EditorApplication.update += Tick; }

    [MenuItem("Tools/Postcard/Run L01 UI Checks")]
    public static void Run()
    {
        if (EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "L01_Main")
            throw new InvalidOperationException("Open L01_Main outside Play mode before running checks.");
        if (SceneManager.GetActiveScene().isDirty) throw new InvalidOperationException("Save scene changes before checks.");
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene(SceneManager.GetActiveScene().path);
        SessionState.SetBool("Postcard.UiChecks", true);
        EditorApplication.isPlaying = true;
    }
    private static void Require(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }
    private static GameObject Find(string name)
    {
        foreach (var t in UnityEngine.Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == name) return t.gameObject;
        throw new Exception("Missing UI: " + name);
    }
    private static void Tick()
    {
        if (!EditorApplication.isPlaying && !EditorApplication.isCompiling && File.Exists(".local/preview-ui"))
        {
            string level = File.ReadAllText(".local/preview-ui").Trim();
            File.Delete(".local/preview-ui");
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/" + level + "_Main.unity");
            if (level == "L01") return;
            SessionState.SetString("Postcard.UiPreview", level);
            readyAt = 0;
            EditorApplication.isPlaying = true;
            return;
        }
        string preview = SessionState.GetString("Postcard.UiPreview", "");
        if (!string.IsNullOrEmpty(preview) && EditorApplication.isPlaying && !EditorApplication.isCompiling)
        {
            if (readyAt == 0) { readyAt = EditorApplication.timeSinceStartup + 4; return; }
            if (EditorApplication.timeSinceStartup < readyAt) return;
            SessionState.SetString("Postcard.UiPreview", "");
            foreach (var component in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                if (component.GetType().Name == preview + "LevelController")
                {
                    if (preview == "L05")
                    {
                        var rules = (L05Rules)component.GetType().GetField("rules", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(component);
                        rules.InspectPostcard(); rules.PickUpRecorder(); rules.PickUpTape(); rules.PickUpPencil(); rules.UseTape(); rules.UsePencil();
                    }
                    component.GetType().GetMethod(preview == "L05" ? "OpenListen" : "OpenPhone", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.Invoke(component, null);
                }
            return;
        }
        if (!EditorApplication.isPlaying && !EditorApplication.isCompiling && File.Exists(".local/run-l01-ui-checks"))
        {
            SessionState.SetBool("Postcard.UiCheckScenery", File.ReadAllText(".local/run-l01-ui-checks").Trim() == "scenery");
            File.Delete(".local/run-l01-ui-checks");
            Run();
            return;
        }
        if (!SessionState.GetBool("Postcard.UiChecks", false)) return;
        if (!EditorApplication.isPlaying || EditorApplication.isCompiling) { readyAt = 0; return; }
        if (readyAt == 0) { readyAt = EditorApplication.timeSinceStartup + 3; return; }
        if (EditorApplication.timeSinceStartup < readyAt) return;
        SessionState.SetBool("Postcard.UiChecks", false);
        string outcome;
        try
        {
            var ui = UnityEngine.Object.FindFirstObjectByType<L01ReviewUI>();
            Require(ui != null, "Review UI attached");
            Require(Find("TaskPhonePanel").activeSelf, "Opening phone");
            Require(Find("TitleText").GetComponent<TMP_Text>().text == "手机", "Player-facing title");
            Require(L01ReviewUI.BlocksWorld, "Phone blocks world input");
            Find("TaskPhonePanel").SetActive(false);
            ui.ShowPause(); Require(Time.timeScale == 0, "Pause");
            ui.CloseDetails(); Require(Time.timeScale == 1, "Resume");
            ui.ShowInventory(); Require(L01ReviewUI.BlocksWorld, "Inventory blocks world"); ui.CloseDetails();
            CheckHighlight(ui);
            InteractionObject drink = null;
            foreach (var item in UnityEngine.Object.FindObjectsByType<InteractionObject>(FindObjectsSortMode.None))
                if (item.DisplayName.Contains("柠檬")) drink = item;
            Require(drink != null && L01ReviewUI.RequestCapture(drink), "Capture view opens");
            Require(L01ReviewUI.BlocksWorld, "Camera blocks world");
            Find("FeedbackPanel").SetActive(false);
            ui.CaptureSelected();
            Require(GameStateManager.Instance.GetState("ShotDrink"), "Shutter captures target");
            Require(Find("ReviewDetailOverlay").activeSelf, "Saved shot preview");
            Require(Find("FeedbackText").GetComponent<TMP_Text>().text.Contains("已拍摄柠檬"), "Feedback receives messages while hidden");
            ui.CloseDetails();
            var state = GameStateManager.Instance;
            state.SetState("RepairKitOwned", true);
            Require(Find("RepairKitIcon").GetComponent<Image>().enabled, "Collected kit icon");
            CheckRepair(ui);
            Require(Find("InventoryStatus").GetComponent<TMP_Text>().text.Contains("已使用"), "Used kit status");
            Require(!L01ReviewUI.PlayerMessage("已拍摄餐桌，解锁片段 shot_table。").Contains("shot_"), "No clip IDs in player feedback");
            Require(!L01ReviewUI.PlayerMessage("当前房间：储物间（S03）").Contains("S03"), "No room IDs in player feedback");
            state.SetState("ShotDrink", true); state.SetState("ShotTable", true); state.SetState("ShotWork", true);
            Require(Find("PostcardEditorPanel").activeSelf, "All clips open editor");
            var editor = Find("PostcardEditorPanel").GetComponent<PostcardEditorUI>();
            bool scenery = SessionState.GetBool("Postcard.UiCheckScenery", false);
            if (scenery) editor.SelectScenery(); else editor.SelectContext();
            editor.Publish();
            Require(state.GetState("VideoPublished"), "Publish state");
            Require(Find("SocialFeedbackPanel").activeSelf, "Feedback opens");
            Require(!Find("PostcardEditorPanel").activeSelf, "Editor closes");
            Require(Find("PublishedCopyText").GetComponent<TMP_Text>().text.Contains(scenery ? "治愈" : "一桶水"), "Matching result");
            CheckSharedStages(Find("PublishedCopyText").GetComponent<TMP_Text>().font);
            LevelFlowChecks.Run(Find("PublishedCopyText").GetComponent<TMP_Text>().font);
            outcome = "PASS: opening, hover/restore, modal input, camera/shutter/preview, pause/resume, inventory, state labels, player text, editor and " + (scenery ? "scenery" : "context") + " publication.";
            Debug.Log(outcome);
        }
        catch (Exception error) { outcome = "FAIL: " + error; Debug.LogError(outcome); }
        Directory.CreateDirectory(".local");
        File.WriteAllText(".local/l01-ui-checks" + (SessionState.GetBool("Postcard.UiCheckScenery", false) ? "-scenery" : "") + ".txt", outcome);
        EditorApplication.isPlaying = false;
    }

    private static void CheckRepair(L01ReviewUI ui)
    {
        var state = GameStateManager.Instance;
        state.SetState("WaterProblemKnown", true);
        var puzzle = WaterRepairPuzzle.Instance;
        puzzle.TryOpen(); Require(puzzle.IsOpen, "Repair opens");
        var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var late = typeof(L01ReviewUI).GetMethod("LateUpdate", flags);
        late.Invoke(ui, null);
        GameObject room = null;
        foreach (var root in ui.gameObject.scene.GetRootGameObjects()) if (root.name == "RoomRoot") room = root;
        Require(room != null && !room.activeSelf, "Repair hides the room artwork");
        var parts = (Array)typeof(WaterRepairPuzzle).GetField("parts", flags).GetValue(puzzle);
        var socket = (Vector3)typeof(WaterRepairPuzzle).GetField("socket", flags).GetValue(puzzle);
        var press = typeof(WaterRepairPuzzle).GetMethod("Press", flags);
        var release = typeof(WaterRepairPuzzle).GetMethod("FinishPointer", flags);
        for (int i = 0; i < 3; i++)
        {
            var part = parts.GetValue(i);
            var root = (Transform)part.GetType().GetField("Root").GetValue(part);
            Physics2D.SyncTransforms();
            Vector2 home = root.position;
            press.Invoke(puzzle, new object[] { home });
            if (i == 1) release.Invoke(puzzle, new object[] { (Vector2)socket });
            else { release.Invoke(puzzle, new object[] { home }); press.Invoke(puzzle, new object[] { (Vector2)socket }); }
            Require(!root.gameObject.activeSelf, "Repair installs part " + i);
        }
        Require(state.GetState("WaterRestored"), "Both repair input paths finish the puzzle");
        typeof(WaterRepairPuzzle).GetMethod("Close", flags).Invoke(puzzle, null);
        late.Invoke(ui, null); Require(room.activeSelf, "Leaving repair restores the room");
    }

    private static void CheckHighlight(L01ReviewUI ui)
    {
        Shader shader = Resources.Load<Shader>("ReviewUI/HotspotGlow");
        Require(shader != null && shader.isSupported && !ShaderUtil.ShaderHasError(shader), "Highlight shader compiles");
        var manager = InteractionManager.Instance;
        var highlight = manager.GetComponent<HotspotHighlight>();
        Require(highlight != null, "Hover renderer attached");
        var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
        var findVisual = typeof(InteractionManager).GetMethod("FindVisual", flags);
        int count = UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int tested = 0;
        var required = new System.Collections.Generic.HashSet<string> { "L01-02", "L01-03", "L01-05" };
        foreach (var item in UnityEngine.Object.FindObjectsByType<InteractionObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (item.gameObject.scene != ui.gameObject.scene) continue;
            string room = "S01";
            for (var parent = item.transform; parent != null; parent = parent.parent)
                if (parent.name.StartsWith("Room_S")) { room = parent.name.Substring(5, 3); break; }
            RoomManager.Instance.ShowRoom(room);
            var collider = item.GetComponentInChildren<Collider2D>();
            if (collider == null || !collider.enabled) continue;
            tested++;
            required.Remove(item.ObjectId);
            var renderers = UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
            var materials = new Material[renderers.Length];
            var colors = new Color[renderers.Length];
            var scales = new Vector3[renderers.Length];
            for (int i = 0; i < renderers.Length; i++) { materials[i] = renderers[i].sharedMaterial; colors[i] = renderers[i].color; scales[i] = renderers[i].transform.localScale; }
            Bounds bounds = collider.bounds;
            highlight.Show(collider, (SpriteRenderer)findVisual.Invoke(null, new object[] { item }));
            Require(highlight.IsShowing, "Visible hover for " + item.ObjectId);
            Require(UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length == count, "Hover creates no duplicate artwork");
            highlight.Clear();
            for (int i = 0; i < renderers.Length; i++)
                Require(renderers[i].sharedMaterial == materials[i] && renderers[i].color == colors[i] && renderers[i].transform.localScale == scales[i], "Hover restores original art");
            Require(collider.bounds == bounds, "Hover does not move the click area");
            highlight.Show(collider);
            ui.ShowInventory();
            typeof(InteractionManager).GetMethod("Update", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(manager, null);
            Require(!highlight.IsShowing, "Modal clears hover");
            ui.CloseDetails();
        }
        RoomManager.Instance.ShowRoom("S01");
        Require(required.Count == 0, "Drink, baked table and repair kit all checked");
        CheckArtworkChangesDuringHover();
        Debug.Log("PASS: " + tested + " enabled L01 targets highlight, restore artwork, preserve colliders, and clear behind modal UI.");
    }

    private static void CheckArtworkChangesDuringHover()
    {
        var room = new GameObject("ChangingArtworkCheck");
        var firstTexture = new Texture2D(2, 2);
        var nextTexture = new Texture2D(2, 2);
        var first = Sprite.Create(firstTexture, new Rect(0, 0, 2, 2), Vector2.one * .5f);
        var next = Sprite.Create(nextTexture, new Rect(0, 0, 2, 2), Vector2.one * .5f);
        try
        {
            var renderer = room.AddComponent<SpriteRenderer>();
            var target = new GameObject("Target"); target.transform.SetParent(room.transform);
            var collider = target.AddComponent<BoxCollider2D>();
            var highlight = room.AddComponent<HotspotHighlight>();
            Material original = renderer.sharedMaterial;
            foreach (bool wholeSprite in new[] { true, false })
            {
                renderer.sprite = first;
                var properties = new MaterialPropertyBlock();
                properties.SetTexture("_MainTex", firstTexture);
                properties.SetFloat("_ArtworkRevision", 1);
                renderer.SetPropertyBlock(properties);
                Physics2D.SyncTransforms();
                highlight.Show(collider, wholeSprite ? renderer : null);
                Require(highlight.IsShowing, "Changing artwork is highlighted");
                Require(renderer.sharedMaterial.GetFloat("_WholeSprite") == (wholeSprite ? 1 : 0), "Highlight mode reaches the shader");
                renderer.sprite = next;
                // A puzzle or SpriteRenderer can refresh per-renderer data before hover ends.
                renderer.GetPropertyBlock(properties);
                properties.SetTexture("_MainTex", nextTexture);
                properties.SetFloat("_ArtworkRevision", 2);
                renderer.SetPropertyBlock(properties);
                highlight.Clear();
                renderer.GetPropertyBlock(properties);
                Require(renderer.sprite == next && renderer.sharedMaterial == original, "Hover keeps the new sprite and restores its material");
                Require(properties.GetTexture("_MainTex") == nextTexture && properties.GetFloat("_ArtworkRevision") == 2,
                    "Hover does not roll back updated texture or renderer data");
            }
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(room);
            UnityEngine.Object.DestroyImmediate(first); UnityEngine.Object.DestroyImmediate(next);
            UnityEngine.Object.DestroyImmediate(firstTexture); UnityEngine.Object.DestroyImmediate(nextTexture);
        }
        Debug.Log("PASS: sprite and renderer data changes survive both whole-sprite and regional hover.");
    }

    private static void CheckSharedStages(TMP_FontAsset font)
    {
        var original = SceneManager.GetActiveScene();
        var second = SceneManager.CreateScene("L02_UI_Check");
        SceneManager.SetActiveScene(second);
        var controller = new GameObject("SecondLevelCheck").AddComponent<L02LevelController>();
        controller.enabled = false;
        var privateFields = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        typeof(L02LevelController).GetField("font", privateFields).SetValue(controller, font);
        typeof(L02LevelController).GetMethod("Start", privateFields).Invoke(controller, null);
        var secondOverlay = controller.gameObject.scene.GetRootGameObjects();
        bool secondControls = false;
        foreach (var root in secondOverlay)
            if (root.GetComponent<LevelOverlayUI>() != null) secondControls = true;
        Require(secondControls, "L02 boot builds shared controls");
        SceneManager.SetActiveScene(original);
        SceneManager.UnloadSceneAsync(second);
        for (int level = 3; level <= 6; level++)
        {
            var scene = SceneManager.CreateScene("L0" + level + "_UI_Check");
            SceneManager.SetActiveScene(scene);
            var stage = new LevelStage();
            stage.Boot(font);
            stage.BuildHud(new string[0], new System.Collections.Generic.Dictionary<string, Sprite>(), new System.Collections.Generic.Dictionary<string, string>());
            stage.BuildEditor("文案一", "文案二", () => { });
            stage.SetPhone("测试任务\n\n☑ 第一项\n☐ 第二项\n☐ 第三项");
            var phoneRows = (TMP_Text[])typeof(LevelStage).GetField("phoneChecks", privateFields).GetValue(stage);
            Require(phoneRows[0].text == "X" && phoneRows[1].text == "", "Phone rows reflect progress without checkbox glyphs");
            LevelOverlayUI overlay = stage.Objective.canvas.GetComponent<LevelOverlayUI>();
            Require(overlay != null, "Shared camera and pause controls");
            overlay.Pause(); Require(Time.timeScale == 0 && AudioListener.pause && overlay.IsOpen, "Shared pause");
            overlay.Close(); Require(Time.timeScale == 1 && !AudioListener.pause && !overlay.IsOpen, "Shared resume");
            stage.OpenMenu("操作反馈检查", ("执行", () => stage.Say("已完成当前操作")));
            stage.TakeClick(out _, out _);
            Require(!stage.Feedback.transform.parent.gameObject.activeSelf, "Menu hides background feedback");
            foreach (var button in stage.Objective.canvas.GetComponentsInChildren<Button>())
                if (button.name == "执行") { button.onClick.Invoke(); break; }
            var menuStatus = (TMP_Text)typeof(LevelStage).GetField("menuStatus", privateFields).GetValue(stage);
            Require(menuStatus.gameObject.activeInHierarchy && menuStatus.text == "已完成当前操作", "Menu shows action feedback while HUD is hidden");
            stage.CloseMenu();
            bool captured = false;
            overlay.OpenCamera(() => captured = true, () => "已保存：测试素材", null);
            Require(!captured && overlay.IsOpen, "Capture waits for shutter");
            stage.TakeClick(out _, out _);
            Require(!stage.Objective.transform.parent.gameObject.activeSelf, "Camera hides objective");
            foreach (var button in overlay.GetComponentsInChildren<Button>())
                if (button.name == "拍摄") { button.onClick.Invoke(); break; }
            Require(captured && overlay.IsOpen, "Shutter opens result preview");
            overlay.Close();
            int previews = 0;
            foreach (var image in UnityEngine.Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (image.gameObject.scene == scene && image.name.StartsWith("ClipPreview"))
                { Require(image.sprite != null, "Shared editor photo"); previews++; }
            Require(previews == 3, "Three preview slots for L0" + level);
            stage.ShowPublished("文案", "评论称林遥帮助了诊所\n品牌：消息\n林遥：手记", null);
            Require(((TMP_Text)typeof(LevelStage).GetField("commentText", privateFields).GetValue(stage)).text.Contains("评论称林遥"), "Comments mentioning Lin Yao stay in comments");
            stage.TakeClick(out _, out _);
            Require(!stage.Objective.transform.parent.gameObject.activeSelf, "Shared modal hides objective");
            SceneManager.SetActiveScene(original);
            SceneManager.UnloadSceneAsync(scene);
        }
        Debug.Log("PASS: L03-L06 shared editor previews, feedback layout and modal visibility.");
    }
}
