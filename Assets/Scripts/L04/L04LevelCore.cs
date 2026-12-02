using UnityEngine;

// 挂到空物体上，给界面按钮调用。这个脚本不创建界面。
public class L04LevelCore : MonoBehaviour
{
    private readonly L04Rules rules = new L04Rules();

    public L04Rules Rules => rules;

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

    public void ReadNeeds()
    {
        rules.ReadNeeds();
    }

    public void ReadWashCard()
    {
        rules.ReadWashCard();
    }

    public void PickUpKettle()
    {
        rules.PickUpKettle();
    }

    public void Rinse()
    {
        rules.Rinse();
    }

    public void ApplySoap()
    {
        rules.ApplySoap();
    }

    public void RinseAgain()
    {
        rules.RinseAgain();
    }

    public void Dry()
    {
        rules.Dry();
    }

    public void DrawWater()
    {
        rules.DrawWater();
    }

    public void PlaceOnCupRack()
    {
        rules.PlaceOnCupRack();
    }

    public void PickUpColdCloth()
    {
        rules.PickUpColdCloth();
    }

    public void PickUpIcePack()
    {
        rules.PickUpIcePack();
    }

    public void CombineColdPack()
    {
        rules.CombineColdPack();
    }

    public void GiveColdPackToAmina()
    {
        rules.GiveColdPackToAmina();
    }

    public void ReadSupplyTags()
    {
        rules.ReadSupplyTags();
    }

    public void SubmitSupplyDate(string date)
    {
        rules.SubmitSupplyDate(date);
    }

    public void TalkToLaila()
    {
        rules.TalkToLaila();
    }

    public void TalkToAmina()
    {
        rules.TalkToAmina();
    }

    public void ConfirmCareScope()
    {
        rules.ConfirmCareScope();
    }

    public void CaptureCleaning()
    {
        rules.TryCapture(L04Rules.ShotCleaning);
    }

    public void CaptureColdPack()
    {
        rules.TryCapture(L04Rules.ShotColdPack);
    }

    public void CaptureSupplyLog()
    {
        rules.TryCapture(L04Rules.ShotSupplyLog);
    }

    public void CapturePatient()
    {
        rules.TryCapture("patient");
    }

    public void CaptureFace()
    {
        rules.TryCapture("face");
    }

    public void PublishMutualAid()
    {
        rules.Publish(true);
    }

    public void PublishPersonalAid()
    {
        rules.Publish(false);
    }

    public void RefuseTreatment()
    {
        rules.RefuseTreatment();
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
