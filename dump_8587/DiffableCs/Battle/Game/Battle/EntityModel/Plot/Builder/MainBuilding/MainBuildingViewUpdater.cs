namespace Game.Battle.EntityModel.Plot.Builder.MainBuilding;

public class MainBuildingViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public MainBuildingViewUpdater <>4__this; //Field offset: 0x10
		public Int32[] particleEffectsIds; //Field offset: 0x18
		public LocationMainBuildingDescription locationMainBuildingDescription; //Field offset: 0x20
		public IMainBuildingModel mainBuildingModel; //Field offset: 0x28

		public <>c__DisplayClass21_0() { }

		internal void <TryCreate>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_1
	{
		public IPlotCarModel carModel; //Field offset: 0x10
		public <>c__DisplayClass21_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass21_1() { }

		internal LocalizedString <TryCreate>b__1() { }

	}

	private readonly PlotEntityModel _plotEntityModel; //Field offset: 0x10
	private readonly PlotModel _plotModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly BattleModel _battleModel; //Field offset: 0x28
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x30
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x38
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x40
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x48
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x50
	private readonly InputActions _inputActions; //Field offset: 0x58
	private readonly Dictionary<Int32, IClientUpdater> _plotColliderUpdaters; //Field offset: 0x60
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x68
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x70
	private readonly UnityCastTargetSubsystemChecker _checker; //Field offset: 0x78
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x80
	private readonly UpdaterPool _updaterPool; //Field offset: 0x88
	private MainBuildingDescription _description; //Field offset: 0x90
	private IUpdater _updater; //Field offset: 0x98
	private IRegisterDisposable _registerDisposable; //Field offset: 0xA0

	public MainBuildingViewUpdater(PlotEntityModel plotEntityModel, GlobalModel globalModel, BattleModel battleModel, CrouchStandUpModel crouchStandUpModel, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRoomConnection battleRoomConnection, InputActions inputActions, Dictionary<Int32, IClientUpdater> plotColliderUpdaters, PhysicsSceneModel physicsSceneModel, UnityCastTargetSubsystemChecker checker, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable plotRegisterDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__19_0() { }

	private void Dispose() { }

	private bool TryCreate() { }

	public override void Update() { }

}

