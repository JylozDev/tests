namespace Game.Battle.SettlementBuilder;

public class CargoExchangeWorkbenchUpdater : IUpdater
{
	private readonly PlotModel _plotModel; //Field offset: 0x10
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly InputActions _inputActions; //Field offset: 0x28
	private readonly CargoWorkbenchesModel<CargoExchangeWorkbenchModel> _cargoExchangeWorkbenchesModel; //Field offset: 0x30
	private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> _workbenchesData; //Field offset: 0x38
	private readonly PlotBuildingCargoWorkbenchSlotDescription _plotBuildingCargoWorkbenchSlotDescription; //Field offset: 0x40
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x48
	private readonly GlobalModel _globalModel; //Field offset: 0x50
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x58
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x60
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x68
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x70
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x78
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x80
	private readonly UpdaterPool _updaterPool; //Field offset: 0x88
	private readonly Dictionary<Int32, RenderersCullingRoomModel> _buildingRooms; //Field offset: 0x90
	private readonly int _roomId; //Field offset: 0x98
	private IUpdater _updater; //Field offset: 0xA0
	private IStoppedUpdater _roomUpdater; //Field offset: 0xA8
	private IUpdater _markerUpdater; //Field offset: 0xB0
	private IRegisterDisposable _registerDisposable; //Field offset: 0xB8
	private CargoExchangeWorkbenchDescription _description; //Field offset: 0xC0
	private CargoExchangeWorkbenchData _workbenchData; //Field offset: 0xC8
	private CargoExchangeWorkbenchView _view; //Field offset: 0xD0
	private bool _isContentLoading; //Field offset: 0xD8
	private CargoExchangeWorkbenchDescription _loadingContent; //Field offset: 0xE0
	private bool _isMarkerInitialized; //Field offset: 0xE8
	private bool _skipFirstLookMarker; //Field offset: 0xE9

	public CargoExchangeWorkbenchUpdater(PlotModel plotModel, GlobalModel globalModel, BattleModel battleModel, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> cargoExchangeWorkbenchesModel, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> workbenchesData, PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, InputActions inputActions, InteractRaycastModel interactRaycastModel, Dictionary<Int32, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__29_0() { }

	private void Create(CargoExchangeWorkbenchDescription description, CargoExchangeWorkbenchData workbenchData) { }

	private void Dispose() { }

	private CargoExchangeWorkbenchDescription GetCargoExchangeWorkbenchDescription() { }

	private bool IsContentLoaded(CargoExchangeWorkbenchDescription description) { }

	private bool IsPlotOwner() { }

	private void LoadContent(CargoExchangeWorkbenchDescription description) { }

	public override void Update() { }

}

