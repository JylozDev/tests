namespace Game.Global.ServerShutdownNotifications;

public class ServerShutdownNotificationsUpdater : IUpdater
{
	private readonly MaintenanceScreenModel _maintenanceScreenModel; //Field offset: 0x10
	private readonly ServerShutdownScreenModel _screenModel; //Field offset: 0x18
	private readonly ServerShutdownNotificationsViewDescription _notificationsViewDescription; //Field offset: 0x20
	private readonly SystemChatMessageSource _systemChatMessageSource; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly IPrimitiveData<Int64> _userDataServerRestartTs; //Field offset: 0x38
	private long _serverRestartTs; //Field offset: 0x40
	private long _previousNotificationTimeLeft; //Field offset: 0x48

	public ServerShutdownNotificationsUpdater(MaintenanceScreenModel maintenanceScreenModel, ServerShutdownScreenModel screenModel, ServerShutdownNotificationsViewDescription notificationsViewDescription, SystemChatMessageSource systemChatMessageSource, INow now, IPrimitiveData<Int64> userDataServerRestartTs) { }

	private void SetNotification(TimeSpan timeSpan, bool isStatic, long now) { }

	public override void Update() { }

}

