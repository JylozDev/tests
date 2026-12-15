namespace Game.Global.PoliceReinforcementInvitePopup;

public class PoliceReinforcementInvitePopupViewUpdater : IUpdater
{
	private readonly PoliceReinforcementInvitePopupView _popupView; //Field offset: 0x10
	private readonly PoliceReinforcementInvitePopupModel _popupModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly long _startTs; //Field offset: 0x28

	public PoliceReinforcementInvitePopupViewUpdater(PoliceReinforcementInvitePopupView popupView, PoliceReinforcementInvitePopupModel popupModel, INow now) { }

	public override void Update() { }

}

