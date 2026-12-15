namespace Game.Battle.Markers;

public class VehicleMarkerUpdater : IUpdater
{
	private const long _markerSpawnDelay = 200; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly MarkersModel _markersModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly VehicleOwnersModel _vehicleOwnersModel; //Field offset: 0x28
	private readonly VehicleClientModel _vehicleClientModel; //Field offset: 0x30
	private readonly VehicleOwnerModel _ownerModel; //Field offset: 0x38
	private readonly PartyModel _partyModel; //Field offset: 0x40
	private readonly TutorialModel _tutorialModel; //Field offset: 0x48
	private readonly MarkerViewDescriptions _markerViewDescriptions; //Field offset: 0x50
	private readonly HashSet<Collider> _targetColliders; //Field offset: 0x58
	private readonly Marker _markerType; //Field offset: 0x60
	private PartyFirstLookMarkerModel _markerModel; //Field offset: 0x68
	private bool _isActive; //Field offset: 0x70
	private int _partyIndex; //Field offset: 0x74
	private long _lastSpawnTs; //Field offset: 0x78
	private long _spawnStartTs; //Field offset: 0x80
	private int _spawnedEntityId; //Field offset: 0x88

	public VehicleMarkerUpdater(BattleModel battleModel, VehicleClientModel vehicleClientModel, VehicleOwnerModel ownerModel, PartyModel partyModel, TutorialModel tutorialModel, MarkerViewDescriptions markerViewDescriptions, HashSet<Collider> targetColliders, Marker markerType, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__18_0() { }

	private void CreateMarker(Vector3 position, int partyIndex, long startTs) { }

	private void RemoveMarker(bool forceRemove) { }

	public override void Update() { }

}

