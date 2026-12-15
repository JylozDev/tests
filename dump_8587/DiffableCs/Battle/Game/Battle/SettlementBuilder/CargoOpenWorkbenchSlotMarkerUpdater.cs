namespace Game.Battle.SettlementBuilder;

public class CargoOpenWorkbenchSlotMarkerUpdater : UpdaterPoolItem, IUpdater
{
	private ICargoWorkbenchSlotModel _slotModel; //Field offset: 0x20
	private Marker3DCargoWorkbenchModel _workbenchMarkerModel; //Field offset: 0x28
	private Markers3DModel _markers3DModel; //Field offset: 0x30

	public CargoOpenWorkbenchSlotMarkerUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoOpenWorkbenchSlotMarkerUpdater Init(ICargoWorkbenchSlotModel slotModel, Markers3DModel markers3DModel, Transform parent, MapMarkerType type) { }

	protected virtual void OnUpdate() { }

}

