namespace Game.Battle.Inventory;

public class InventoryPocketSlotIconUpdater : UpdaterPoolItem, IUpdater
{
	private IPocketSlotModel _slotModel; //Field offset: 0x20
	private IPocketsModel _pocketsModel; //Field offset: 0x28
	private InventoryIconView _view; //Field offset: 0x30
	private ISlotIconView _slotIconView; //Field offset: 0x38
	private InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x40

	public InventoryPocketSlotIconUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryPocketSlotIconUpdater Init(IPocketSlotModel slotModel, IPocketsModel pocketsModel, InventoryIconView view, ISlotIconView slotIconView, InventoryItemViewDescriptions inventoryItemViewDescriptions) { }

	protected virtual void OnUpdate() { }

}

