namespace Game.Battle.EntityModel.VehicleBench;

public class GarageVehicleTargetActions
{
	[CompilerGenerated]
	private struct <SendMessage>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GarageVehicleTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float SoundCooldown = 0,5; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly int _entityId; //Field offset: 0x18
	private readonly IInteractEntityModel _interactEntityModel; //Field offset: 0x20
	private readonly GameObject _carSoundEmitter; //Field offset: 0x28
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x30
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x38
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x40
	private readonly BattleModel _battleModel; //Field offset: 0x48
	private readonly PlotModel _plotModel; //Field offset: 0x50
	private readonly InputActions _inputActions; //Field offset: 0x58
	private readonly Event _attemptToOpenClosedDoor; //Field offset: 0x60
	private readonly VehicleTypeDescription _vehicleTypeDescription; //Field offset: 0x68
	private float _cooldownTs; //Field offset: 0x70
	[CompilerGenerated]
	private readonly TargetAction <Enter>k__BackingField; //Field offset: 0x78

	public TargetAction Enter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GarageVehicleTargetActions(GlobalModel globalModel, int entityId, TargetPriorityViewDescription targetPriorityViewDescription, GameObject carSoundEmitter, LocalizationKeys localizationKeys, GlobalLocalizationKeys globalLocalizationKeys, IRoomConnection roomConnectionsBattle, BattleModel battleModel, PlotModel plotModel, InputActions inputActions, Event attemptToOpenClosedCarDoor, VehicleTypeDescription vehicleTypeDescription) { }

	[CompilerGenerated]
	public TargetAction get_Enter() { }

	[AsyncStateMachine(typeof(<SendMessage>d__16))]
	private void SendMessage() { }

	private void SpawnVehicle() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

