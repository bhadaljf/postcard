using UnityEngine;

// 挂到空物体上，给界面按钮调用。这个脚本不创建界面。
public class L06LevelCore : MonoBehaviour
{
    private readonly L06Rules rules = new L06Rules();

    public L06Rules Rules => rules;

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
    public string BrandFeedback => rules.GetBrandFeedback();

    public void InspectPostcard()
    {
        rules.InspectPostcard();
    }

    public void ReadPhone()
    {
        rules.ReadPhone();
    }

    public void PlaceCard(string cardId, int slot)
    {
        rules.PlaceCard(cardId, slot);
    }

    public void MatchNote(string noteId, string objectId)
    {
        rules.MatchNote(noteId, objectId);
    }

    public void Stamp()
    {
        rules.Stamp();
    }

    public void RenameToCoSigned()
    {
        rules.RenameSeries(L06Rules.SeriesTitle);
    }

    public void RenameToCompilation()
    {
        rules.RenameSeries("六关爆款合集");
    }

    public void FillPostalForm()
    {
        rules.FillPostalForm();
    }

    public void PackMail()
    {
        rules.PackMail();
    }

    public void CaptureSixCards()
    {
        rules.TryCapture(L06Rules.ShotCards);
    }

    public void CaptureNotes()
    {
        rules.TryCapture(L06Rules.ShotNotes);
    }

    public void CaptureStampHand()
    {
        rules.TryCapture(L06Rules.ShotStamp);
    }

    public void CaptureFace()
    {
        rules.TryCapture("face");
    }

    public void PublishCoSigned()
    {
        rules.Publish(true);
    }

    public void PublishCompilation()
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
