namespace Game.Battle.EntityModel.FirstAidCabinet;

public class FirstAidCabinetViewInitializeUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x20
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private readonly FirstAidCabinetSlotDescription _slotDescription; //Field offset: 0x30
	private readonly FirstAidCabinetModel _firstAidCabinetModel; //Field offset: 0x38
	private readonly int _entityId; //Field offset: 0x40
	private readonly IPrimitiveModel<FirstAidCabinetDescription> _descriptionModel; //Field offset: 0x48
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Point", "IsBuiltIn"})]
	private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>> _firstAidCabinetPoints; //Field offset: 0x50
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x58
	private readonly PlotModel _plotModel; //Field offset: 0x60
	private readonly Transform _parent; //Field offset: 0x68
	private readonly Dictionary<Int32, RenderersCullingRoomModel> _buildingRooms; //Field offset: 0x70
	private readonly int _roomId; //Field offset: 0x78
	private readonly UpdaterPool _updaterPool; //Field offset: 0x80
	private IDisposableContent<FirstAidCabinetView> _content; //Field offset: 0x88
	private IRegisterDisposable _disposable; //Field offset: 0x90
	private FirstAidCabinetViewUpdater _updater; //Field offset: 0x98
	private IStoppedUpdater _roomUpdater; //Field offset: 0xA0
	private IUpdater _markerUpdater; //Field offset: 0xA8
	private bool _needFirstLookMarker; //Field offset: 0xB0
	private FirstAidCabinetDescription _description; //Field offset: 0xB8

	public FirstAidCabinetViewInitializeUpdater(GlobalModel globalModel, BattleModel battleModel, PlotModel plotModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, FirstAidCabinetSlotDescription slotDescription, FirstAidCabinetModel firstAidCabinetModel, int entityId, IPrimitiveModel<FirstAidCabinetDescription> descriptionModel, IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>> firstAidCabinetPoints, Dictionary<Int32, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool, Transform parent, IRegisterDisposable disposable) { }

	private void Dispose() { }

	public override void Update() { }

}

