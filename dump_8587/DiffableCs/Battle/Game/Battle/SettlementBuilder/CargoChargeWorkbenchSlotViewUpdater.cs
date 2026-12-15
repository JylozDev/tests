namespace Game.Battle.SettlementBuilder;

public class CargoChargeWorkbenchSlotViewUpdater : UpdaterPoolItem, IUpdater
{
	private PlotModel _plotModel; //Field offset: 0x20
	private PlotBuildingCargoChargeWorkbenchSlotDescription _slot; //Field offset: 0x28
	private CargoChargeWorkbenchesModel _model; //Field offset: 0x30
	private DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> _workbenchesData; //Field offset: 0x38
	private BattleScreenContent _battleScreenContent; //Field offset: 0x40
	private GlobalModel _globalModel; //Field offset: 0x48
	private BattleModel _battleModel; //Field offset: 0x50
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x58
	private ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x60
	private PublicIdModel _publicIdModel; //Field offset: 0x68
	private UpdaterPool _updaterPool; //Field offset: 0x70
	private Dictionary<Int32, RenderersCullingRoomModel> _buildingRooms; //Field offset: 0x78
	private int _roomId; //Field offset: 0x80
	private CargoChargeWorkbenchDescription _description; //Field offset: 0x88
	private CargoChargeWorkbenchData _workbenchData; //Field offset: 0x90
	private IRegisterDisposable _registerDisposable; //Field offset: 0x98
	private CargoChargeWorkbenchView _view; //Field offset: 0xA0
	private IUpdater _updater; //Field offset: 0xA8
	private IStoppedUpdater _roomUpdater; //Field offset: 0xB0
	private IUpdater _markerUpdater; //Field offset: 0xB8
	private bool _isContentLoading; //Field offset: 0xC0
	private CargoChargeWorkbenchDescription _loadingContent; //Field offset: 0xC8
	private bool _isMarkerInitialized; //Field offset: 0xD0
	private bool _skipFirstLookMarker; //Field offset: 0xD1

	public CargoChargeWorkbenchSlotViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void Create(CargoChargeWorkbenchDescription description, CargoChargeWorkbenchData workbenchData) { }

	private void DestroyContent() { }

	protected virtual void Dispose() { }

	private CargoChargeWorkbenchDescription GetDescription() { }

	public CargoChargeWorkbenchSlotViewUpdater Init(PlotModel plotModel, PlotBuildingCargoChargeWorkbenchSlotDescription slot, CargoChargeWorkbenchesModel model, DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> workbenchesData, BattleScreenContent battleScreenContent, GlobalModel globalModel, BattleModel battleModel, ITargetSubsystem targetSubsystem, Dictionary<Int32, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool) { }

	private bool IsContentLoaded(CargoChargeWorkbenchDescription description) { }

	private bool IsPlotOwner() { }

	private void LoadContent(CargoChargeWorkbenchDescription description) { }

	protected virtual void OnUpdate() { }

}

