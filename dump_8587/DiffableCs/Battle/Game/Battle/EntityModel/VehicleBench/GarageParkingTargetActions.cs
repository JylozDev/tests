namespace Game.Battle.EntityModel.VehicleBench;

public class GarageParkingTargetActions
{
	[CompilerGenerated]
	private struct <SendMessage>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GarageParkingTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x10
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x18
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x20
	private readonly IInteractEntityModel _interactEntityModel; //Field offset: 0x28
	private readonly VehicleTypeDescription _vehicleTypeDescription; //Field offset: 0x30
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x38
	private readonly GlobalModel _globalModel; //Field offset: 0x40
	private readonly int _entityId; //Field offset: 0x48
	private readonly BattleModel _battleModel; //Field offset: 0x50
	private readonly PlotModel _plotModel; //Field offset: 0x58
	private readonly InputActions _inputActions; //Field offset: 0x60
	[CompilerGenerated]
	private readonly TargetAction <Spawn>k__BackingField; //Field offset: 0x68

	public TargetAction Spawn
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GarageParkingTargetActions(GlobalModel globalModel, TargetPriorityViewDescription targetPriorityViewDescription, IRoomConnection roomConnectionsBattle, InputActions inputActions, LocalizedString actionKey, int entityId, BattleModel battleModel, PlotModel plotModel, PersonalNotificationModel personalNotificationModel, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys localizationKeys, VehicleTypeDescription vehicleTypeDescription) { }

	[CompilerGenerated]
	public TargetAction get_Spawn() { }

	[AsyncStateMachine(typeof(<SendMessage>d__17))]
	private void SendMessage() { }

	private void SpawnVehicle() { }

	private void UnavailableSpawnVehicle(LocalizedString obj, PersonalNotificationActionIds id) { }

}

