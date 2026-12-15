namespace Game.Battle.EntityModel.VehicleBench;

public class HelicopterBenchTargetActions : IPlotInteractiveActions
{
	[CompilerGenerated]
	private struct <SendSpawnMessage>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public HelicopterBenchTargetActions <>4__this; //Field offset: 0x28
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
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x38
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x40
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x48
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x50
	private readonly InventoryDialogModel _dialogModel; //Field offset: 0x58
	private readonly IInteractEntityModel _interactEntityModel; //Field offset: 0x60
	private readonly InputActions _inputActions; //Field offset: 0x68
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x70
	[CompilerGenerated]
	private readonly TargetAction <UseAction>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TargetAction <CallAction>k__BackingField; //Field offset: 0x80

	public TargetAction CallAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override TargetAction UseAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterBenchTargetActions(int entityId, GlobalModel globalModel, BattleModel battleModel, PlotModel plotModel, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription, InventoryDialogModel dialogModel, IInteractEntityModel interactEntityModel, InputActions inputActions, IRoomConnection battleRoomConnection) { }

	[CompilerGenerated]
	private void <OpenBench>g__OpenDialog|23_0() { }

	[CompilerGenerated]
	public TargetAction get_CallAction() { }

	[CompilerGenerated]
	public override TargetAction get_UseAction() { }

	private void OnCall() { }

	private void OpenBench() { }

	[AsyncStateMachine(typeof(<SendSpawnMessage>d__21))]
	private void SendSpawnMessage() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

