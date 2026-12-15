namespace Game.Battle.EntityModel.Door;

public class UnlockRequirementMarkerUpdater : IUpdater
{
	private readonly IChangeBufferValue<Boolean> _keyMarker3DInHudSettings; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x20
	private readonly MarkersModel _markersModel; //Field offset: 0x28
	private readonly InventoryItemDescription _requirementItem; //Field offset: 0x30
	private readonly IMapMarkerModel _mapMarkerModel; //Field offset: 0x38
	private readonly IMarkerModel _markerModel; //Field offset: 0x40
	private bool _isVisible; //Field offset: 0x48
	private bool _needShowMarkers; //Field offset: 0x49

	public UnlockRequirementMarkerUpdater(Vector3 position, InventoryItemDescription requirementItem, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

