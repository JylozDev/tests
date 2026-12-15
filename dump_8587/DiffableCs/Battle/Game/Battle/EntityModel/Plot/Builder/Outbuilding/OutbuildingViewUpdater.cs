namespace Game.Battle.EntityModel.Plot.Builder.Outbuilding;

public class OutbuildingViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public OutbuildingViewUpdater <>4__this; //Field offset: 0x10
		public LocationOutbuildingDescription locationOutbuildingDescription; //Field offset: 0x18

		public <>c__DisplayClass28_0() { }

		internal void <CreateOutbuilding>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_1
	{
		public IPlotCarModel carModel; //Field offset: 0x10
		public <>c__DisplayClass28_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass28_1() { }

		internal LocalizedString <CreateOutbuilding>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_2
	{
		public PlotHelicopterModel helicopterModel; //Field offset: 0x10
		public <>c__DisplayClass28_0 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass28_2() { }

		internal LocalizedString <CreateOutbuilding>b__2() { }

	}

	private readonly IPrimitiveModel<OutbuildingDescription> _outbuildingSlotModel; //Field offset: 0x10
	private readonly OutbuildingModel _outbuildingModel; //Field offset: 0x18
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x20
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x28
	private readonly PlotModel _plotModel; //Field offset: 0x30
	private readonly OutbuildingSlotDescription _outbuildingSlotDescription; //Field offset: 0x38
	private readonly BattleModel _battleModel; //Field offset: 0x40
	private readonly Dictionary<Int32, IClientUpdater> _plotColliderUpdaters; //Field offset: 0x48
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x50
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x58
	private readonly GlobalModel _globalModel; //Field offset: 0x60
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x68
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x70
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x78
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x80
	private readonly InputActions _inputActions; //Field offset: 0x88
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x90
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x98
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0xA0
	private readonly UpdaterPool _updaterPool; //Field offset: 0xA8
	private OutbuildingDescription _description; //Field offset: 0xB0
	private LocationPlotOutbuildingViewModel _viewModel; //Field offset: 0xB8
	private IRegisterDisposable _viewModelRegisterDisposable; //Field offset: 0xC0
	private IRegisterDisposable _registerDisposable; //Field offset: 0xC8
	private CompositeUpdater _updater; //Field offset: 0xD0

	public OutbuildingViewUpdater(PlotModel plotModel, OutbuildingSlotDescription outbuildingSlotDescription, BattleModel battleModel, IRegisterDisposable registerDisposable, Dictionary<Int32, IClientUpdater> plotColliderUpdaters, PhysicsSceneModel physicsSceneModel, ITargetSubsystem targetSubsystem, GlobalModel globalModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IRoomConnection battleRoomConnection, GlobalScreenContent globalScreenContent, InputActions inputActions, CrouchStandUpModel crouchStandUpModel, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool) { }

	[CompilerGenerated]
	private void <.ctor>b__25_0() { }

	[CompilerGenerated]
	private void <TryCreate>b__27_0() { }

	private void CreateOutbuilding(PlotOutbuildingView view) { }

	private void Dispose() { }

	private bool TryCreate() { }

	private bool TryShowOutbuildingPresentation(bool isPlayerOwner) { }

	public override void Update() { }

}

