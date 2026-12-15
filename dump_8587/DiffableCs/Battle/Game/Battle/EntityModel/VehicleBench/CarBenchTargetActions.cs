namespace Game.Battle.EntityModel.VehicleBench;

public class CarBenchTargetActions : IPlotInteractiveActions
{
	[CompilerGenerated]
	private struct <SendRentMessage>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarBenchTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSpawnMessage>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarBenchTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly int _entityId; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly PlotModel _plotModel; //Field offset: 0x28
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x40
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x48
	private readonly InventoryDialogModel _dialogModel; //Field offset: 0x50
	private readonly IInteractEntityModel _interactEntityModel; //Field offset: 0x58
	private readonly InputActions _inputActions; //Field offset: 0x60
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x68
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x70
	private bool _isSendingMessage; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TargetAction <UseAction>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly TargetAction <RentAction>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly TargetAction <CallAction>k__BackingField; //Field offset: 0x90

	public TargetAction CallAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction RentAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override TargetAction UseAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarBenchTargetActions(int entityId, GlobalModel globalModel, BattleModel battleModel, PlotModel plotModel, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription, InventoryDialogModel dialogModel, IInteractEntityModel interactEntityModel, InputActions inputActions, IRoomConnection battleRoomConnection) { }

	[CompilerGenerated]
	private void <OpenBench>g__OpenDialog|30_0() { }

	[CompilerGenerated]
	public TargetAction get_CallAction() { }

	[CompilerGenerated]
	public TargetAction get_RentAction() { }

	[CompilerGenerated]
	public override TargetAction get_UseAction() { }

	private void OnCall() { }

	private void OnRent() { }

	private void OpenBench() { }

	[AsyncStateMachine(typeof(<SendRentMessage>d__26))]
	private void SendRentMessage() { }

	[AsyncStateMachine(typeof(<SendSpawnMessage>d__28))]
	private void SendSpawnMessage() { }

	private void TryShowRentCodex() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

