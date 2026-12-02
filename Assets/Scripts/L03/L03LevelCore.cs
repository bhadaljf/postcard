using UnityEngine;

// 挂到空物体上，给界面按钮调用。这个脚本不创建界面。
public class L03LevelCore : MonoBehaviour
{
    private readonly L03Rules rules = new L03Rules();

    public L03Rules Rules => rules;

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

    public void InspectPostcard()
    {
        rules.InspectPostcard();
    }

    public void OpenFolder()
    {
        rules.OpenFolder();
    }

    public void ReadCatalog()
    {
        rules.ReadCatalog();
    }

    public void SubmitPortfolioCode(string code)
    {
        rules.SubmitPortfolioCode(code);
    }

    public void ReadBills()
    {
        rules.ReadBills();
    }

    public void PressCabinetColor(string color)
    {
        rules.PressCabinetColor(color);
    }

    public void PressBlue()
    {
        rules.PressCabinetColor("Blue");
    }

    public void PressGray()
    {
        rules.PressCabinetColor("Gray");
    }

    public void PressYellow()
    {
        rules.PressCabinetColor("Yellow");
    }

    public void PressCream()
    {
        rules.PressCabinetColor("Cream");
    }

    public void ReturnDraft()
    {
        rules.ReturnDraft();
    }

    public void KeepPolishing()
    {
        rules.KeepPolishing();
    }

    public void TalkToNadia()
    {
        rules.TalkToNadia();
    }

    public void ConfirmPublicScope()
    {
        rules.ConfirmPublicScope();
    }

    public void PlacePortfolio()
    {
        rules.PlacePortfolio();
    }

    public void PlaceTranscript()
    {
        rules.PlaceTranscript();
    }

    public void SealEnvelope()
    {
        rules.SealEnvelope();
    }

    public void CapturePortfolio()
    {
        rules.TryCapture(L03Rules.ShotPortfolio);
    }

    public void CapturePack()
    {
        rules.TryCapture(L03Rules.ShotPack);
    }

    public void CaptureHands()
    {
        rules.TryCapture(L03Rules.ShotHands);
    }

    public void CaptureFace()
    {
        rules.TryCapture("face");
    }

    public void CaptureTears()
    {
        rules.TryCapture("tears");
    }

    public void CaptureConflict()
    {
        rules.TryCapture("conflict");
    }

    public void CaptureBills()
    {
        rules.TryCapture("bills");
    }

    public void PublishOwnWriting()
    {
        rules.Publish(true);
    }

    public void PublishConflictStory()
    {
        rules.Publish(false);
    }

    public string PublishFeedback => rules.GetPublishFeedback();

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
