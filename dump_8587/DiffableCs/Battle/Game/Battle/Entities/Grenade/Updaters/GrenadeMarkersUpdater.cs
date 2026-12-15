namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeMarkersUpdater : UpdaterPoolItem, IUpdater
{
	private const long _impactCheckFrequencyTs = 500; //Field offset: 0x0
	private GrenadeClientModel _grenadeClientModel; //Field offset: 0x20
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private INow _now; //Field offset: 0x30
	private HitBoxesModel _hitBoxesModel; //Field offset: 0x38
	private RaycastModel _raycastModel; //Field offset: 0x40
	private GrenadeDescription _grenadeDescription; //Field offset: 0x48
	private GrenadeViewDescriptions _viewDescriptions; //Field offset: 0x50
	private GrenadeViewDescription _viewDescription; //Field offset: 0x58
	private MarkersModel _markersHud; //Field offset: 0x60
	private GrenadeMarkerModel _grenadeMarkerHud; //Field offset: 0x68
	private long _tsToShow; //Field offset: 0x70
	private float _visibleSqrDistance; //Field offset: 0x78
	private float _farSqrDistance; //Field offset: 0x7C
	private bool _isVisible; //Field offset: 0x80
	private bool _cachedCanImpact; //Field offset: 0x81
	private long _nextImpactTs; //Field offset: 0x88

	public GrenadeMarkersUpdater() { }

	private bool CanImpactPlayer() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateMarker() { }

	protected virtual void Dispose() { }

	private bool GetIsVisible() { }

	public GrenadeMarkersUpdater Init(GrenadeClientModel grenadeClientModel, GrenadeModel grenadeModel, BattleModel battleModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, GrenadeViewDescriptions grenadeViewDescriptions) { }

	protected virtual void OnUpdate() { }

	private void RemoveMarker() { }

}

