namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench;

public class CargoProductionWorkbenchUpdater : IUpdater
{
	private readonly PlotModel _plotModel; //Field offset: 0x10
	private readonly CargoProductionWorkbenchSlotDescription _slot; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly BattleModel _battleModel; //Field offset: 0x28
	private readonly Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> _model; //Field offset: 0x30
	private readonly DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> _workbenchesData; //Field offset: 0x38
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x40
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x48
	private readonly InputActions _inputActions; //Field offset: 0x50
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x58
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x60
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x68
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x70
	private readonly UpdaterPool _updaterPool; //Field offset: 0x78
	private readonly Dictionary<Int32, RenderersCullingRoomModel> _buildingRooms; //Field offset: 0x80
	private readonly int _roomId; //Field offset: 0x88
	private IUpdater _updater; //Field offset: 0x90
	private IStoppedUpdater _roomUpdater; //Field offset: 0x98
	private IUpdater _markerUpdater; //Field offset: 0xA0
	private CargoProductionWorkbenchDescription _description; //Field offset: 0xA8
	private CargoProductionWorkbenchData _workbenchData; //Field offset: 0xB0
	private IRegisterDisposable _registerDisposable; //Field offset: 0xB8
	private CargoProductionWorkbenchView _view; //Field offset: 0xC0
	private bool _isContentLoading; //Field offset: 0xC8
	private CargoProductionWorkbenchDescription _loadingContent; //Field offset: 0xD0
	private bool _skipFirstLookMarker; //Field offset: 0xD8
	private bool _isMarkerInitialized; //Field offset: 0xD9

	public CargoProductionWorkbenchUpdater(PlotModel plotModel, CargoProductionWorkbenchSlotDescription slot, GlobalModel globalModel, BattleModel battleModel, Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> model, DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> workbenchesData, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, ITargetSubsystem targetSubsystem, InteractRaycastModel interactRaycastModel, Dictionary<Int32, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__27_0() { }

	private void Create(CargoProductionWorkbenchDescription description, CargoProductionWorkbenchData workbenchData) { }

	private void Dispose() { }

	private CargoProductionWorkbenchDescription GetDescription() { }

	private bool IsContentLoaded(CargoProductionWorkbenchDescription description) { }

	private bool IsPlotOwner() { }

	private void LoadContent(CargoProductionWorkbenchDescription description) { }

	public override void Update() { }

}

