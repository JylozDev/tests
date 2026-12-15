namespace Game.Battle.Inventory.HighlightedItems;

public class HighlightedItemsUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDragAndDropModel _inventoryDragAndDropModel; //Field offset: 0x20
	private UseItemsRule _useItemsRule; //Field offset: 0x28
	private List<IInventoryItemMoveContext> _itemMoveContexts; //Field offset: 0x30
	private HighlightedItemsModel _highlightedItemsModel; //Field offset: 0x38
	private bool _isDragStarted; //Field offset: 0x40

	public HighlightedItemsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public HighlightedItemsUpdater Init(InventoryDragAndDropModel inventoryDragAndDropModel, UseItemsRule useItemsRule, List<IInventoryItemMoveContext> itemMoveContexts, HighlightedItemsModel highlightedItemsModel) { }

	protected virtual void OnUpdate() { }

}

