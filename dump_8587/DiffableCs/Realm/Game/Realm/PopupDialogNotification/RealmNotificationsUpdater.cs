namespace Game.Realm.PopupDialogNotification;

public class RealmNotificationsUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public RealmNotificationsUpdater(GlobalModel globalModel, INow now, IRoomConnections roomConnections, IRegisterDisposable registerDisposable, TopRealmUiView topUiView, GlobalScreenContent globalScreenContent, PersonalNotificationView personalNotificationView, PersonalNotificationView personalCodexNotificationView, PersonalNotificationView personalShopPackNotificationView, UiContainersView uiContainersView, PercentBuffNotificationView percentBuffNotificationView) { }

	public override void Update() { }

}

