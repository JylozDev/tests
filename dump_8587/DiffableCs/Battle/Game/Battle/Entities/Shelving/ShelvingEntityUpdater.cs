namespace Game.Battle.Entities.Shelving;

public class ShelvingEntityUpdater : IUpdater
{
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x10
	private readonly IPrimitiveModel<ShelvingDescription> _shelvingSlotModel; //Field offset: 0x18
	private readonly ShelvingModel _shelvingModel; //Field offset: 0x20
	private readonly OrientedPoint _shelvingPoint; //Field offset: 0x28
	private readonly ShelvingEntityIds _shelvingEntityIds; //Field offset: 0x30
	private readonly BattleModel _battleModel; //Field offset: 0x38
	private readonly GlobalModel _globalModel; //Field offset: 0x40
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x48
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x50
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x58
	private readonly PlotModel _plotModel; //Field offset: 0x60
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x68
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x70
	private readonly Dictionary<Int32, RenderersCullingRoomModel> _buildingRooms; //Field offset: 0x78
	private readonly int _roomId; //Field offset: 0x80
	private readonly UpdaterPool _updaterPool; //Field offset: 0x88
	private IUpdater _updater; //Field offset: 0x90
	private IStoppedUpdater _roomUpdater; //Field offset: 0x98
	private IUpdater _markerUpdater; //Field offset: 0xA0
	private IRegisterDisposable _registerDisposable; //Field offset: 0xA8
	private ShelvingDescription _description; //Field offset: 0xB0
	private ShelvingEntityView _view; //Field offset: 0xB8
	private bool _isContentLoading; //Field offset: 0xC0
	private bool _needDispose; //Field offset: 0xC1
	private bool _needFirstLookMarker; //Field offset: 0xC2

	public ShelvingEntityUpdater(LocationScreenViewModel locationScreenViewModel, IPrimitiveModel<ShelvingDescription> shelvingSlotModel, ShelvingModel shelvingModel, OrientedPoint shelvingPoint, ShelvingEntityIds shelvingEntityIds, BattleModel battleModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRegisterDisposable plotEntityRegisterDisposable, ITargetSubsystem targetSubsystem, PlotModel plotModel, Dictionary<Int32, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool) { }

	[CompilerGenerated]
	private void <.ctor>b__25_0() { }

	private void AddMarker() { }

	private void Create(ShelvingDescription description) { }

	private void Dispose() { }

	private bool IsContentLoaded(ShelvingDescription description) { }

	private void TryAddToShelvingLoad(ShelvingDescription description) { }

	public override void Update() { }

}

