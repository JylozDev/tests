namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog;

public class RouletteInventoryDialogInputUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <OnTakeAllClick>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public RouletteInventoryDialogInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly RouletteInventory _currentInventoryModel; //Field offset: 0x10
	private readonly ChipsInventoryModel _inventoryModel; //Field offset: 0x18
	private readonly IInventoryModel _playerInventory; //Field offset: 0x20
	private readonly IRoomConnection _roomConnection; //Field offset: 0x28
	private readonly List<IUpdater> _updaters; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x40
	private readonly NotificationError _notificationError; //Field offset: 0x48
	private bool _isRequested; //Field offset: 0x50

	public RouletteInventoryDialogInputUpdater(RouletteInventory currentInventoryModel, ChipsInventoryModel inventoryModel, IInventoryModel playerInventory, GlobalModel globalModel, IRoomConnection roomConnection, InputActions inputActions, RouletteInventoryDialogView view, NotificationError notificationError) { }

	[AsyncStateMachine(typeof(<OnTakeAllClick>d__10))]
	private void OnTakeAllClick() { }

	public override void Update() { }

}

