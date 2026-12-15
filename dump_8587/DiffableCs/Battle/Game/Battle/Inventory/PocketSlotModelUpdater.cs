namespace Game.Battle.Inventory;

public class PocketSlotModelUpdater : UpdaterPoolItem, IUpdater
{
	private IPocketSlotModel _slotModel; //Field offset: 0x20
	private InventoryModels _inventoryModels; //Field offset: 0x28
	private IItemMoveContext _itemMoveContext; //Field offset: 0x30
	private InventoryItemView _view; //Field offset: 0x38
	private bool _isEmpty; //Field offset: 0x40

	public PocketSlotModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PocketSlotModelUpdater Init(IPocketSlotModel slotModel, InventoryModels inventoryModels, InventoryItemView view, IItemMoveContext itemMoveContext) { }

	protected virtual void OnUpdate() { }

}

