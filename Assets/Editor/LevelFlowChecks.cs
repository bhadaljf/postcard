using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Controller/rules/UI integration checks. Does not simulate mouse placement or puzzle dragging.
public static class LevelFlowChecks
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static object Get(object target, string field) => target.GetType().GetField(field, Private).GetValue(target);
    private static object Call(object target, string method, params object[] args) => target.GetType().GetMethod(method, Private).Invoke(target, args);
    private static void Require(bool value, string label) { if (!value) throw new Exception(label); }
    private static void Click(GameObject root, string name)
    {
        foreach (var button in root.GetComponentsInChildren<Button>(true))
            if (button.name == name && button.gameObject.activeInHierarchy) { button.onClick.Invoke(); return; }
        throw new Exception("Missing button: " + name);
    }

    public static void Run(TMP_FontAsset font)
    {
        Directory.CreateDirectory(".local");
        var original = SceneManager.GetActiveScene();
        var results = new List<string>();
        var errors = new List<string>();
        Application.LogCallback captureError = (message, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors.Add(message); };
        Application.logMessageReceived += captureError;
        try
        {
            for (int level = 2; level <= 6; level++)
            for (int branch = 0; branch < (level == 6 ? 1 : 2); branch++)
            {
                string prefix = "L0" + level;
                Require(SceneUtility.GetBuildIndexByScenePath("Assets/Scenes/" + prefix + "_Main.unity") >= 0, "Scene included in build: " + prefix);
                var scene = SceneManager.CreateScene(prefix + "_Flow" + branch);
                SceneManager.SetActiveScene(scene);
                try
                {
                    Type type = typeof(L02LevelController).Assembly.GetType(prefix + "LevelController");
                    var controller = (MonoBehaviour)new GameObject("FlowController").AddComponent(type);
                    controller.enabled = false;
                    type.GetField("font", Private).SetValue(controller, font);
                    Call(controller, "Start");
                    LevelStage stage = level == 2 ? null : (LevelStage)Get(controller, "stage");
                    if (level == 6)
                    {
                        var cards = new List<Collider2D>();
                        foreach (var hotspot in stage.Rooms["S61"].GetComponentsInChildren<LevelHotspot>(true))
                            if (hotspot.action == "card") cards.Add(hotspot.GetComponent<Collider2D>());
                        Require(cards.Count == 6, "L06 has six card click areas");
                        Physics2D.SyncTransforms();
                        for (int i = 0; i < cards.Count; i++)
                        for (int j = i + 1; j < cards.Count; j++)
                            Require(!cards[i].bounds.Intersects(cards[j].bounds), "L06 adjacent card click areas do not overlap");
                    }
                    GameObject editor = level == 2 ? (GameObject)Get(controller, "editorPanel") : (GameObject)Get(stage, "editorPanel");
                    var overlay = editor.GetComponentInParent<LevelOverlayUI>(true);
                    Require(overlay != null, prefix + " camera attached");
                    Action<string> capture;
                    Func<string> last;
                    Func<bool> published;
                    string[] shots;
                    Action prepare;
                    if (level == 2)
                    {
                        var target = new GameObject("CaptureTarget").AddComponent<L02Hotspot>();
                        capture = id => { target.captureId = id; Call(controller, "Capture", target); };
                        last = () => ((TMP_Text)Get(controller, "feedbackText")).text;
                        published = () => (bool)Get(controller, "published");
                        shots = new[] { "empty", "study", "hands" };
                        prepare = () =>
                        {
                            Call(controller, "Inspect", "list"); Call(controller, "Inspect", "postcard");
                            foreach (string item in new[] { "sewing", "lamp", "kettle" }) { Call(controller, "Pickup", item); Call(controller, "Place", item); }
                            Call(controller, "OpenCabinet"); Call(controller, "Talk");
                        };
                    }
                    else if (level == 3)
                    {
                        var rules = (L03Rules)Get(controller, "rules");
                        capture = rules.TryCapture; last = () => rules.LastMessage; published = () => rules.Published;
                        shots = new[] { "portfolio", "pack", "hands" };
                        prepare = () =>
                        {
                            rules.InspectPostcard(); rules.OpenFolder(); rules.ReadCatalog(); rules.SubmitPortfolioCode("04 05 06");
                            rules.ReadBills(); foreach (string color in L03Rules.CabinetOrder) rules.PressCabinetColor(color);
                            rules.ReturnDraft(); rules.TalkToNadia(); rules.PlacePortfolio(); rules.PlaceTranscript(); rules.SealEnvelope(); rules.ConfirmPublicScope();
                            Require(rules.ApplicationPacked && rules.PublicScopeConfirmed, "L03 application and consent");
                        };
                    }
                    else if (level == 4)
                    {
                        var rules = (L04Rules)Get(controller, "rules");
                        capture = rules.TryCapture; last = () => rules.LastMessage; published = () => rules.Published;
                        shots = new[] { "cleaning", "coldpack", "supply" };
                        prepare = () =>
                        {
                            rules.ReadNeeds(); rules.ReadWashCard(); rules.PickUpKettle();
                            foreach (string step in L04Rules.WashOrder) rules.WashStep(step);
                            rules.DrawWater(); rules.PlaceOnCupRack(); rules.PickUpColdCloth(); rules.PickUpIcePack(); rules.CombineColdPack(); rules.GiveColdPackToAmina();
                            rules.ReadSupplyTags(); foreach (string date in L04Rules.SupplyDates) rules.SubmitSupplyDate(date);
                            rules.TalkToLaila(); rules.TalkToAmina(); rules.ConfirmCareScope();
                            Require(rules.AllTasks && rules.CareScopeConfirmed, "L04 care tasks and consent");
                        };
                    }
                    else if (level == 5)
                    {
                        var rules = (L05Rules)Get(controller, "rules");
                        capture = rules.TryCapture; last = () => rules.LastMessage; published = () => rules.Published;
                        shots = new[] { "fence", "timeline", "play" };
                        prepare = () =>
                        {
                            Call(controller, "OpenListen");
                            Click((GameObject)Get(stage, "menuPanel"), "骆驼叫声");
                            Require(!rules.ClipsRecovered && Get(stage, "narration") == null, "L05 broken recorder cannot play");
                            stage.CloseMenu();
                            rules.InspectPostcard(); rules.PickUpRecorder(); rules.PickUpTape(); rules.PickUpPencil(); rules.UseTape(); rules.UsePencil();
                            Call(controller, "OpenListen");
                            string[] labels = { "骆驼叫声", "围栏争执", "事后交谈" };
                            string[] clips = { "NarrationCamel", "NarrationQuarrel", "NarrationCalm" };
                            for (int i = 0; i < labels.Length; i++)
                            {
                                Click((GameObject)Get(stage, "menuPanel"), labels[i]);
                                var audio = (AudioSource)Get(stage, "narration");
                                Require(audio != null && audio.clip != null && audio.clip.name == clips[i] && audio.clip.length > 1, "L05 recording button selects audio");
                                Require(audio.isPlaying, "L05 audio playback starts");
                                Require(((TMP_Text)Get(stage, "menuSubtitle")).text == rules.LastMessage, "L05 visible recording subtitle");
                            }
                            stage.CloseMenu(); Require(!((AudioSource)Get(stage, "narration")).isPlaying, "L05 close stops recording");
                            rules.ReadAlbum();
                            rules.MatchPhoto("early", "camel"); rules.MatchPhoto("middle", "quarrel"); rules.MatchPhoto("late", "calm"); rules.ReadShopPhone();
                            for (int i = 0; i < 3; i++) rules.PlaceTimeline(i + 1, L05Rules.TimelineOrder[i]);
                            rules.PlayFullVersion(); rules.TalkToYusuf(); rules.ConfirmConsent();
                            Call(controller, "OpenListen"); Click((GameObject)Get(stage, "menuPanel"), "播放完整版");
                            Require(((AudioSource)Get(stage, "narration")).clip.name == "NarrationFull", "L05 full recording button");
                            stage.CloseMenu();
                            Require(rules.TrueVersionRestored && rules.ConsentScopeConfirmed, "L05 timeline and consent");
                        };
                    }
                    else
                    {
                        var rules = (L06Rules)Get(controller, "rules");
                        capture = rules.TryCapture; last = () => rules.LastMessage; published = () => rules.Published;
                        shots = new[] { "cards", "notes", "stamp" };
                        prepare = () =>
                        {
                            rules.InspectPostcard(); for (int i = 0; i < 6; i++) rules.PlaceCard(L06Rules.CardOrder[i], i + 1);
                            foreach (string note in L06Rules.NoteOrder) rules.MatchNote(note, note);
                            rules.Stamp(); rules.RenameSeries(L06Rules.SeriesTitle); rules.FillPostalForm(); rules.PackMail();
                            Require(rules.Mailed && rules.CoSignatureApplied, "L06 co-signature and mail");
                        };
                    }

                    Action<string> openCamera = id =>
                    {
                        if (stage != null) stage.Capture(id, () => capture(id), last);
                        else overlay.OpenCamera(() => capture(id), last, Resources.Load<Sprite>("L02/CaptureShots/SHOT2" + (Array.IndexOf(shots, id) + 1) + new[] { "_EmptyHouse_Photo", "_StudyCorner_Photo", "_HandsPacking_Photo" }[Array.IndexOf(shots, id)]));
                    };
                    // The wrapper must still reject a gated shot before tasks/consent are complete.
                    openCamera(shots[2]); Click(overlay.gameObject, "拍摄");
                    Require(!last().StartsWith("已保存") && !published(), prefix + " early capture blocked"); overlay.Close();
                    prepare();
                    foreach (string shot in shots)
                    {
                        openCamera(shot); Require(overlay.IsOpen, prefix + " viewfinder opens");
                        Click(overlay.gameObject, "拍摄"); Require(last().StartsWith("已保存"), prefix + " saved " + shot + ": " + last());
                        Require(overlay.IsOpen, prefix + " result preview");
                        bool photo = false;
                        foreach (var image in overlay.GetComponentsInChildren<Image>()) if (image.name == "DetailImage" && image.sprite != null) photo = true;
                        Require(photo, prefix + " saved shot has a photo"); overlay.Close();
                    }
                    var editButton = level == 2 ? (GameObject)Get(controller, "editButton") : (GameObject)Get(stage, "editButton");
                    Require(editButton.activeSelf, prefix + " editor unlocks"); editButton.GetComponent<Button>().onClick.Invoke();
                    Require(editor.activeSelf, prefix + " editor opens");
                    if (level == 6)
                    {
                        Click(editor, "发布"); Require(!published(), "L06 rejects compilation ending");
                    }
                    bool context = level == 6 || branch == 1;
                    var choice = (Image)Get(level == 2 ? (object)controller : stage, context ? "contextChoice" : "sceneryChoice");
                    choice.GetComponent<Button>().onClick.Invoke();
                    Click(editor, "发布"); Require(published(), prefix + " publishes");
                    var social = (GameObject)Get(level == 2 ? (object)controller : stage, "socialPanel");
                    Require(social.activeSelf && !editor.activeSelf, prefix + " feedback replaces editor");
                    if (stage != null) { stage.TakeClick(out _, out _); Require(!stage.Objective.transform.parent.gameObject.activeSelf, prefix + " no objective over feedback"); }
                    Require(errors.Count == 0, string.Join("\n", errors));
                    results.Add("PASS: " + prefix + " " + (context ? "context" : "scenery") + " tasks -> consent -> camera -> three photos -> editor -> publish -> feedback");
                }
                finally { SceneManager.SetActiveScene(original); SceneManager.UnloadSceneAsync(scene); }
            }
            File.WriteAllLines(".local/level-flow-checks.txt", results);
            Debug.Log(string.Join("\n", results));
        }
        catch (Exception error) { results.Add("FAIL: " + error); File.WriteAllLines(".local/level-flow-checks.txt", results); throw; }
        finally { Application.logMessageReceived -= captureError; SceneManager.SetActiveScene(original); }
    }
}
