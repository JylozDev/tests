namespace Game.Battle.Entities.CollectionTable;

public class CollectionTableViewUpdater : IUpdater
{
	private readonly IMainBuildingModel _mainBuildingModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x28
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x30
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x38
	private readonly bool _firstLookPresentation; //Field offset: 0x40
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x48
	private readonly PlotModel _plotModel; //Field offset: 0x50
	private readonly UpdaterPool _updaterPool; //Field offset: 0x58
	private readonly Dictionary<Int32, RenderersCullingRoomModel> _buildingRooms; //Field offset: 0x60
	private readonly int _roomId; //Field offset: 0x68
	private IUpdater _updater; //Field offset: 0x70
	private IStoppedUpdater _roomUpdater; //Field offset: 0x78
	private IUpdater _firstLookUpdater; //Field offset: 0x80
	private IRegisterDisposable _registerDisposable; //Field offset: 0x88
	private CollectionTableDescription _description; //Field offset: 0x90
	private CollectionTableView _view; //Field offset: 0x98
	private bool _isContentLoading; //Field offset: 0xA0
	private bool _isContentCreated; //Field offset: 0xA1

	public CollectionTableViewUpdater(PlotModel plotModel, IRegisterDisposable mainBuildingRegisterDisposable, GlobalModel globalModel, BattleModel battleModel, CrouchStandUpModel crouchStandUpModel, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, Dictionary<Int32, RenderersCullingRoomModel> buildingRooms, int roomId, bool firstLookPresentation, UpdaterPool updaterPool) { }

	private void Create(CollectionTableDescription description) { }

	private void Dispose() { }

	private bool IsContentLoaded(CollectionTableDescription description) { }

	private void TryAddToCollectionTableLoad(CollectionTableDescription description) { }

	public override void Update() { }

}

