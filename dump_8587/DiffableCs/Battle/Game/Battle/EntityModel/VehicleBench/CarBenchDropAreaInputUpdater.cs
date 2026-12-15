namespace Game.Battle.EntityModel.VehicleBench;

public class CarBenchDropAreaInputUpdater : UpdaterPoolItem, IUpdater
{
	private List<ValueTuple`2<VehicleBenchItemView, IItemMoveContext>> _items; //Field offset: 0x20
	private InventoryDragAndDropModel _dragAndDropModel; //Field offset: 0x28
	private ItemMoveModel _itemMoveModel; //Field offset: 0x30
	private BlockedSlotsModel _blockedSlotsModel; //Field offset: 0x38

	public CarBenchDropAreaInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CarBenchDropAreaInputUpdater Init(InventoryModels inventoryModels, List<ValueTuple`2<VehicleBenchItemView, IItemMoveContext>> items, BlockedSlotsModel blockedSlotsModel) { }

	protected virtual void OnUpdate() { }

	private void UpdateSlot(VehicleBenchItemView view, IItemMoveContext to) { }

}

