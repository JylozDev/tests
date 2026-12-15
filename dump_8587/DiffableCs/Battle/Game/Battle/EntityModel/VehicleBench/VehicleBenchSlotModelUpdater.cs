namespace Game.Battle.EntityModel.VehicleBench;

public class VehicleBenchSlotModelUpdater : UpdaterPoolItem, IUpdater
{
	private IVehicleBenchSlotModel _slotModel; //Field offset: 0x20
	private InventoryModels _inventoryModels; //Field offset: 0x28
	private IItemMoveContext _itemMoveContext; //Field offset: 0x30
	private VehicleBenchItemView _view; //Field offset: 0x38
	private bool _isEmpty; //Field offset: 0x40

	public VehicleBenchSlotModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public VehicleBenchSlotModelUpdater Init(IVehicleBenchSlotModel slotModel, InventoryModels inventoryModels, IItemMoveContext itemMoveContext, VehicleBenchItemView view) { }

	protected virtual void OnUpdate() { }

}

