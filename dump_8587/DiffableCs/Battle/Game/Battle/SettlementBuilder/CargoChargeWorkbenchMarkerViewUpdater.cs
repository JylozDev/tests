namespace Game.Battle.SettlementBuilder;

public class CargoChargeWorkbenchMarkerViewUpdater : UpdaterPoolItem, IUpdater
{
	private CargoChargeWorkbenchModel _model; //Field offset: 0x20
	private Markers3DModel _markers3DModel; //Field offset: 0x28
	private CargoChargeWorkbenchViewDescription _viewDescription; //Field offset: 0x30
	private MapMarkerType _markerType; //Field offset: 0x38
	private Marker3DIconModel _marker3DModel; //Field offset: 0x40
	private Vector3 _position; //Field offset: 0x48

	public CargoChargeWorkbenchMarkerViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateMarker(MapMarkerType markerType) { }

	protected virtual void Dispose() { }

	private void DisposeMarker() { }

	private MapMarkerType GetMapMarkerType() { }

	public CargoChargeWorkbenchMarkerViewUpdater Init(CargoChargeWorkbenchModel model, Markers3DModel markers3DModel, Transform parent, CargoChargeWorkbenchViewDescription viewDescription) { }

	protected virtual void OnUpdate() { }

}

