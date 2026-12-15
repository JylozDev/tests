namespace Game.Battle.Entities.FurnitureLoot;

public class FurnitureLootMarkersUpdater : IUpdater
{
	private readonly FurnitureLootView _view; //Field offset: 0x10
	private readonly MarkerViewDescriptions _markerDescriptions; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly MarkersModel _markersHud; //Field offset: 0x28
	private readonly FirstLookMarkerModel _markerHudModel; //Field offset: 0x30
	private readonly Markers3DModel _markers3DModel; //Field offset: 0x38
	private readonly Marker3DTimerModel _marker3DModel; //Field offset: 0x40
	private readonly bool _isOwner; //Field offset: 0x48
	private Vector3 _viewPosition; //Field offset: 0x4C
	private bool _canSeeMarker3D; //Field offset: 0x58

	public FurnitureLootMarkersUpdater(PublicIdModel globalModelPublicIdModel, BattleModel battleModel, FurnitureLootEntityModel model, FurnitureLootView view, FurnitureLootViewDescription viewDescription, MarkerViewDescriptions markerDescriptions, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private long GetMinimalShowEndTs(Marker marker) { }

	private void RemoveMarkers() { }

	private void TryAddMarker(Marker3DModel marker3DModel) { }

	private void TryRemoveMarker(Marker3DModel marker3DModel) { }

	public override void Update() { }

}

