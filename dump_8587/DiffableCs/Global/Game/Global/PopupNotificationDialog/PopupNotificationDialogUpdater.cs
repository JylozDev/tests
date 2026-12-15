namespace Game.Global.PopupNotificationDialog;

public class PopupNotificationDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public InputHandlersManager inputHandlersManager; //Field offset: 0x10
		public IInputHandler inputHandler; //Field offset: 0x18
		public IDisposableContent<PopupNotificationDialogView> viewContent; //Field offset: 0x20

		public <>c__DisplayClass6_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly PopupNotificationDialogModel _dialogModel; //Field offset: 0x10
	private readonly PopupNotificationDialogView _view; //Field offset: 0x18
	private readonly ISetNow _now; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private Default _lastNotification; //Field offset: 0x30
	private readonly PopupNotificationsModel _notificationsModel; //Field offset: 0x38

	public PopupNotificationDialogUpdater(GlobalModel globalModel, IRegisterDisposable disposable, InputActions inputActions, InputHandlersManager inputHandlersManager, Transform canvasParent, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

