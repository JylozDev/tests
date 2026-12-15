namespace Game.Battle.Inventory.Slot;

public class InventoryItemStackIconUpdater : UpdaterPoolItem, IUpdater
{
	private IItemMoveContext _itemMoveContext; //Field offset: 0x20
	private InventoryIconView _view; //Field offset: 0x28
	private InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x30
	private InventoryItemDescription _item; //Field offset: 0x38
	private Nullable<Int32> _count; //Field offset: 0x40

	public InventoryItemStackIconUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryItemStackIconUpdater Init(IItemMoveContext itemMoveContext, InventoryIconView view, InventoryItemViewDescriptions inventoryItemViewDescriptions) { }

	protected virtual void OnUpdate() { }

}

