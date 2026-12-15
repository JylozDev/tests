namespace Game.Battle.Inventory;

public class InventorySlotIconUpdater : UpdaterPoolItem, IUpdater
{
	private IInventoryItemModel _model; //Field offset: 0x20
	private InventoryIconView _view; //Field offset: 0x28
	private ISlotIconView _iconView; //Field offset: 0x30
	private InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x38
	private IItemMoveContext _itemMoveContext; //Field offset: 0x40

	public InventorySlotIconUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventorySlotIconUpdater Init(IInventoryItemModel model, InventoryIconView view, ISlotIconView iconView, InventoryItemViewDescriptions inventoryItemViewDescriptions, IItemMoveContext itemMoveContext) { }

	protected virtual void OnUpdate() { }

}

