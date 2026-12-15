namespace Game.Global.ServerShutdownNotifications;

public class ServerShutdownNotificationDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public CachedBuiltInContent<ServerShutdownNotificationView> serverShutdownNotificationView; //Field offset: 0x10
		public IDisposableContent<ServerShutdownNotificationView> content; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly ISetNow _now; //Field offset: 0x10
	private readonly ServerShutdownScreenModel _serverShutdownScreenModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x20
	private readonly ServerShutdownNotificationView _view; //Field offset: 0x28
	private ServerShutdownTime _currentTime; //Field offset: 0x30
	private long _notificationDuration; //Field offset: 0x38
	private long _wasServerTs; //Field offset: 0x40

	public ServerShutdownNotificationDialogUpdater(ISetNow now, ServerShutdownScreenModel serverShutdownScreenModel, CachedBuiltInContent<ServerShutdownNotificationView> serverShutdownNotificationView, Transform canvasParent, DeviceId deviceId, GlobalUISoundModel soundModel, IRegisterDisposable disposable) { }

	private TimeSpan GetActualTimeSpan() { }

	private long GetNextNotificationDuration() { }

	public override void Update() { }

}

