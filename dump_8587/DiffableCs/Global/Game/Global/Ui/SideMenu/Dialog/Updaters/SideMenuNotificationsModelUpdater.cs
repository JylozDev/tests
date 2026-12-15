namespace Game.Global.UI.SideMenu.Dialog.Updaters;

public class SideMenuNotificationsModelUpdater : IUpdater
{
	private readonly SideMenuDialogScreenModel _dialogModel; //Field offset: 0x10
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x18
	private readonly ReputationNewAwardModel _reputationNewAwardModel; //Field offset: 0x20
	private readonly MailIndicationModel _mailIndicationModel; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"unlocked", "viewed"})]
	private ValueTuple<Int32, Int32> _hintsCount; //Field offset: 0x30

	public SideMenuNotificationsModelUpdater(SideMenuDialogScreenModel dialogModel, ClientCodexModel clientCodexModel, ReputationNewAwardModel reputationNewAwardModel, MailIndicationModel mailIndicationModel) { }

	public override void Update() { }

}

