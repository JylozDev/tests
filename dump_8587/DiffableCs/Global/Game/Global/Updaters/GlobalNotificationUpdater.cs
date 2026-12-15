namespace Game.Global.Updaters;

public class GlobalNotificationUpdater : IUpdater
{
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x10
	private readonly LoadingModel _loadingModel; //Field offset: 0x18
	private readonly GameObject _notificationsContainer; //Field offset: 0x20
	private readonly INotificationView[] _notificationViews; //Field offset: 0x28
	private bool _isActiveCnt; //Field offset: 0x30
	private bool _finalCountdownHandled; //Field offset: 0x31

	public GlobalNotificationUpdater(GlobalNotificationModel globalNotificationModel, LoadingModel loadingModel, GameObject notificationsContainer, INotificationView[] notificationViews) { }

	public override void Update() { }

}

