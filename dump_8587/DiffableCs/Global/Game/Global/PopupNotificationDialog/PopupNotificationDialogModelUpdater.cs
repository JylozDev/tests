namespace Game.Global.PopupNotificationDialog;

public class PopupNotificationDialogModelUpdater : IUpdater
{
	private readonly PopupNotificationDialogModel _popupNotificationDialogModel; //Field offset: 0x10
	private readonly PopupNotificationsModel _popupNotificationsModel; //Field offset: 0x18
	private readonly ClanInvitePopupModel _clanInvitePopupModel; //Field offset: 0x20
	private readonly PoliceReinforcementInvitePopupModel _policeReinforcementInvitePopupModel; //Field offset: 0x28
	private PopupNotification _lastNotification; //Field offset: 0x30

	public PopupNotificationDialogModelUpdater(GlobalModel globalModel) { }

	public override void Update() { }

}

