namespace Game.Battle.EntityModel.VehicleSpawner;

public class VehicleSpawnerTargetActions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public VehicleSpawnerTargetActions <>4__this; //Field offset: 0x10
		public Func<Boolean> tryShowAttentionRemoveHelicopter; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		internal bool <OnRent>b__0() { }

		internal bool <OnRent>b__1() { }

		internal void <OnRent>g__TryShowAttentionRemoveHelicopter|2() { }

	}

	[CompilerGenerated]
	private struct <SendRentMessage>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public VehicleSpawnerTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSpawnCarMessage>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public VehicleSpawnerTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSpawnHelicopterMessage>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public VehicleSpawnerTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly int _entityId; //Field offset: 0x18
	private readonly TargetActionsLocalization _targetActionsKeys; //Field offset: 0x20
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x28
	private readonly InputActions _inputActions; //Field offset: 0x30
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x38
	private readonly BattleModel _battleModel; //Field offset: 0x40
	private readonly GlobalModel _globalModel; //Field offset: 0x48
	private readonly IRoomConnection _battleConnection; //Field offset: 0x50
	private readonly LocationVehicleSpawnPointDescription _locationVehicle; //Field offset: 0x58
	private readonly PersonalNotificationModel _personalNotification; //Field offset: 0x60
	private readonly IInteractEntityModel _interactEntityModel; //Field offset: 0x68
	private bool _isInProcess; //Field offset: 0x70
	[CompilerGenerated]
	private readonly bool <IsCarSpawner>k__BackingField; //Field offset: 0x71
	[CompilerGenerated]
	private readonly TargetAction <RentAction>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TargetAction <SpawnAction>k__BackingField; //Field offset: 0x80

	public bool IsCarSpawner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction RentAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction SpawnAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleSpawnerTargetActions(int entityId, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent screenContent, InputActions inputActions, IRoomConnection battleConnection, LocationVehicleSpawnPointDescription locationVehicle, VehicleTypeDescription vehicleTypeDescription) { }

	public bool CanSpawn() { }

	private bool CanSpawnCar() { }

	private bool CanSpawnHelicopter() { }

	private bool CheckCharacterIsCapable(BattleCharacterModel player) { }

	private bool CheckCooldown(BattleCharacterModel battleCharacter) { }

	[CompilerGenerated]
	public bool get_IsCarSpawner() { }

	[CompilerGenerated]
	public TargetAction get_RentAction() { }

	[CompilerGenerated]
	public TargetAction get_SpawnAction() { }

	private bool GetHasVehicleToSpawn(BattleCharacterModel battleCharacterModel, VehicleTypeDescription vehicleTypeDescription) { }

	private static bool HasSummonVehicle(BattleCharacterModel player, VehicleTypeDescription vehicleTypeDescription) { }

	private void OnRent() { }

	[AsyncStateMachine(typeof(<SendRentMessage>d__25))]
	private void SendRentMessage() { }

	[AsyncStateMachine(typeof(<SendSpawnCarMessage>d__38))]
	private void SendSpawnCarMessage() { }

	[AsyncStateMachine(typeof(<SendSpawnHelicopterMessage>d__39))]
	private void SendSpawnHelicopterMessage() { }

	private void SpawnCar() { }

	private void SpawnHelicopter() { }

	private void TryShowRentCodex() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableCar(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableHelicopter(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableSpawnCar(PersonalNotificationActionIds id) { }

	private void UnavailableSpawnHelicopter(PersonalNotificationActionIds id) { }

}

