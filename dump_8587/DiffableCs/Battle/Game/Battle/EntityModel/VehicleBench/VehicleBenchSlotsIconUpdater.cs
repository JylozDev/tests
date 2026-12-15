namespace Game.Battle.EntityModel.VehicleBench;

public class VehicleBenchSlotsIconUpdater : UpdaterPoolItem, IUpdater
{
	private IVehicleBenchSlotModel[] _slots; //Field offset: 0x20
	private VehicleBenchDialogView _uiView; //Field offset: 0x28
	private InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x30

	public VehicleBenchSlotsIconUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public VehicleBenchSlotsIconUpdater Init(VehicleBenchDialogView uiView, IVehicleBenchSlotModel[] slots, InventoryItemViewDescriptions inventoryItemViewDescriptions) { }

	protected virtual void OnUpdate() { }

}

