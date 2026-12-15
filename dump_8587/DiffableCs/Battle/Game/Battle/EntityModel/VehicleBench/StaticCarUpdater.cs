namespace Game.Battle.EntityModel.VehicleBench;

public class StaticCarUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__22_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <InitializeStaticCarUpdater>b__22_1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public List<IUpdater> updaters; //Field offset: 0x10
		public ConstraintIslandModel suspensionConstraintsIslandModel; //Field offset: 0x18
		public StaticCarUpdater <>4__this; //Field offset: 0x20
		public ITargetObject targetObject; //Field offset: 0x28
		public GarageVehicleTargetProvider targetProvider; //Field offset: 0x30
		public CarEntityView view; //Field offset: 0x38
		public GarageVehicleSlotTargetView slotTargetView; //Field offset: 0x40
		public IDisposableContent<CarEntityView> viewContent; //Field offset: 0x48
		public IDisposableContent<GarageVehicleSlotTargetView> slotTargetViewContent; //Field offset: 0x50

		public <>c__DisplayClass22_0() { }

		internal void <InitializeStaticCarUpdater>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public Event spawnEvent; //Field offset: 0x10
		public GameObject vehicleSoundEmitter; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal void <PlaySound>b__0() { }

	}

	private readonly IPlotCarModel _plotCarModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x30
	private readonly InputActions _inputActions; //Field offset: 0x38
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x40
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x48
	private readonly PlotModel _plotModel; //Field offset: 0x50
	private readonly ICollectionTableDescriptionModel _collectionTableDescriptionModel; //Field offset: 0x58
	private readonly ScopesLoadingModel _vehiclesLoadingModel; //Field offset: 0x60
	private CollectionTableDescription _collectionTableDescription; //Field offset: 0x68
	private IRegisterDisposable _registerDisposable; //Field offset: 0x70
	private bool _isActive; //Field offset: 0x78
	private CarDescription _vehicleDescription; //Field offset: 0x80
	private IUpdater _updater; //Field offset: 0x88
	private bool _isPlaySound; //Field offset: 0x90
	private bool _needPlaySound; //Field offset: 0x91
	private bool _needCreateMarker; //Field offset: 0x92
	private IDisposable _switchCarLayer; //Field offset: 0x98

	public StaticCarUpdater(IPlotCarModel plotCarModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, ITargetSubsystem targetSubsystem, IRoomConnection roomConnectionsBattle, PlotModel plotModel, IRegisterDisposable plotEntityRegisterDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__20_0() { }

	private void InitializeStaticCarUpdater() { }

	private bool IsActive() { }

	private static void PlaySound(GameObject vehicleSoundEmitter, Event spawnEvent, IRegisterDisposable registerDisposable) { }

	private void RegisterVehicleColliders(VehicleEntityView editorVehicleEntity) { }

	private void SetWheelsPositions(IPlotCarModel plotCarModel, CarEntityView view, CarViewDescription viewDescription) { }

	private void UnregisterVehicleColliders(HashSet<Collider> viewVehicleColliders) { }

	public override void Update() { }

}

