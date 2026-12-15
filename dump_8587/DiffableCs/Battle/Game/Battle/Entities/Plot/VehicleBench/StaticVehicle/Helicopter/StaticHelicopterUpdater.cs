namespace Game.Battle.Entities.Plot.VehicleBench.StaticVehicle.Helicopter;

public class StaticHelicopterUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public StaticHelicopterUpdater <>4__this; //Field offset: 0x10
		public ITargetObject targetObject; //Field offset: 0x18
		public GarageVehicleTargetProvider targetProvider; //Field offset: 0x20
		public HelicopterEntityView view; //Field offset: 0x28
		public GarageVehicleSlotTargetView slotTargetView; //Field offset: 0x30
		public IDisposableContent<HelicopterEntityView> viewContent; //Field offset: 0x38
		public IDisposableContent<GarageVehicleSlotTargetView> slotTargetViewContent; //Field offset: 0x40

		public <>c__DisplayClass23_0() { }

		internal void <InitializeStaticHelicopterUpdater>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public Event spawnEvent; //Field offset: 0x10
		public GameObject vehicleSoundEmitter; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		internal void <PlaySound>b__0() { }

	}

	private readonly PlotHelicopterModel _plotHelicopterModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x30
	private readonly InputActions _inputActions; //Field offset: 0x38
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x40
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x48
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x50
	private readonly PlotModel _plotModel; //Field offset: 0x58
	private readonly ICollectionTableDescriptionModel _collectionTableDescriptionModel; //Field offset: 0x60
	private readonly ScopesLoadingModel _vehiclesLoadingModel; //Field offset: 0x68
	private IUpdater _updater; //Field offset: 0x70
	private CollectionTableDescription _collectionTableDescription; //Field offset: 0x78
	private IRegisterDisposable _registerDisposable; //Field offset: 0x80
	private bool _isActive; //Field offset: 0x88
	private HelicopterDescription _vehicleDescription; //Field offset: 0x90
	private bool _isPlaySound; //Field offset: 0x98
	private bool _needPlaySound; //Field offset: 0x99
	private bool _needCreateMarker; //Field offset: 0x9A
	private IDisposable _switchHelicopterLayer; //Field offset: 0xA0

	public StaticHelicopterUpdater(PlotHelicopterModel plotHelicopterModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IRoomConnection roomConnectionsBattle, PlotModel plotModel, IRegisterDisposable plotEntityRegisterDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__21_0() { }

	private void InitializeStaticHelicopterUpdater() { }

	private static void PlaySound(GameObject vehicleSoundEmitter, Event spawnEvent, IRegisterDisposable registerDisposable) { }

	private void RegisterVehicleColliders(VehicleEntityView editorVehicleEntity) { }

	private void UnregisterVehicleColliders(HashSet<Collider> viewVehicleColliders) { }

	public override void Update() { }

}

