using UnityEngine;

// 挂到空物体上，给界面按钮调用。这个脚本不创建界面。
public class L05LevelCore : MonoBehaviour
{
    private readonly L05Rules rules = new L05Rules();

    public L05Rules Rules => rules;

    private void OnEnable()
    {
        rules.Changed += HandleChanged;
    }

    private void OnDisable()
    {
        rules.Changed -= HandleChanged;
    }

    private void Start()
    {
        HandleChanged();
    }

    public string RoomId => rules.RoomId;
    public string LastMessage => rules.LastMessage;
    public string Objective => rules.GetObjective();
    public bool CanPublish => rules.CanPublish;
    public string PublishFeedback => rules.GetPublishFeedback();

    public void InspectPostcard()
    {
        rules.InspectPostcard();
    }

    public void ReadPhone()
    {
        rules.ReadPhone();
    }

    public void PickUpRecorder()
    {
        rules.PickUpRecorder();
    }

    public void PickUpTape()
    {
        rules.PickUpTape();
    }

    public void PickUpPencil()
    {
        rules.PickUpPencil();
    }

    public void UseTape()
    {
        rules.UseTape();
    }

    public void UsePencil()
    {
        rules.UsePencil();
    }

    public void ListenQuarrel()
    {
        rules.ListenQuarrel();
    }

    public void ListenCamel()
    {
        rules.ListenCamel();
    }

    public void ListenCalm()
    {
        rules.ListenCalm();
    }

    public void ReadAlbum()
    {
        rules.ReadAlbum();
    }

    public void MatchPhoto(string photoId, string clipId)
    {
        rules.MatchPhoto(photoId, clipId);
    }

    public void ReadShopPhone()
    {
        rules.ReadShopPhone();
    }

    public void PlaceTimeline(int slot, string clipId)
    {
        rules.PlaceTimeline(slot, clipId);
    }

    public void PlayFullVersion()
    {
        rules.PlayFullVersion();
    }

    public void TalkToYusuf()
    {
        rules.TalkToYusuf();
    }

    public void ConfirmConsent()
    {
        rules.ConfirmConsent();
    }

    public void CaptureEmptyFence()
    {
        rules.TryCapture(L05Rules.ShotFence);
    }

    public void CaptureTimeline()
    {
        rules.TryCapture(L05Rules.ShotTimeline);
    }

    public void CapturePlayButton()
    {
        rules.TryCapture(L05Rules.ShotPlay);
    }

    public void CaptureFace()
    {
        rules.TryCapture("face");
    }

    public void CaptureTears()
    {
        rules.TryCapture("tears");
    }

    public void CaptureQuarrel()
    {
        rules.TryCapture("quarrel");
    }

    public void PublishFullContext()
    {
        rules.Publish(true);
    }

    public void PublishConflict()
    {
        rules.Publish(false);
    }

    public void MoveLeft()
    {
        rules.MoveLeft();
    }

    public void MoveRight()
    {
        rules.MoveRight();
    }

    private void HandleChanged()
    {
        Debug.Log(rules.RoomId + " | " + rules.GetObjective() + " | " + rules.LastMessage);
    }
}
