namespace Game.Battle.EntityModel.StorageBox.Updaters;

public class StorageBoxUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public IDisposableContent<StorageBoxView> viewContent; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		internal void <Create>b__0() { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly IPrimitiveModel<StorageDescription> _storageSlotModel; //Field offset: 0x28
	private readonly StorageBoxModel _storageBoxModel; //Field offset: 0x30
	private readonly OrientedPoint _storagePoint; //Field offset: 0x38
	private readonly StorageEntityIds _storageEntityIds; //Field offset: 0x40
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x48
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x50
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x58
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x60
	private readonly PlotModel _plotModel; //Field offset: 0x68
	private readonly DescriptionModel<LocationStorageDescription> _descriptionModel; //Field offset: 0x70
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x78
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x80
	private readonly Dictionary<Int32, RenderersCullingRoomModel> _buildingRooms; //Field offset: 0x88
	private readonly int _roomId; //Field offset: 0x90
	private readonly UpdaterPool _updaterPool; //Field offset: 0x98
	private IUpdater _updater; //Field offset: 0xA0
	private IStoppedUpdater _roomUpdater; //Field offset: 0xA8
	private IUpdater _markerUpdater; //Field offset: 0xB0
	private RegisterDisposable _registerDisposable; //Field offset: 0xB8
	private StorageDescription _description; //Field offset: 0xC0
	private StorageBoxView _view; //Field offset: 0xC8
	private bool _isContentLoading; //Field offset: 0xD0
	private bool _needDispose; //Field offset: 0xD1
	private bool _needFirstLookMarker; //Field offset: 0xD2

	public StorageBoxUpdater(GlobalModel globalModel, BattleModel battleModel, IPrimitiveModel<StorageDescription> storageSlotModel, StorageBoxModel storageBoxModel, OrientedPoint storagePoint, StorageEntityIds storageEntityIds, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable parentRegisterDisposable, LocationScreenViewModel locationScreenViewModel, PlotModel plotModel, Dictionary<Int32, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool) { }

	[CompilerGenerated]
	private void <.ctor>b__27_0() { }

	private void AddMarker() { }

	private void Create(StorageDescription description) { }

	private void Dispose() { }

	private bool IsContentLoaded(StorageDescription description) { }

	private void TryAddToStorageBoxLoad(StorageDescription description) { }

	public override void Update() { }

}

