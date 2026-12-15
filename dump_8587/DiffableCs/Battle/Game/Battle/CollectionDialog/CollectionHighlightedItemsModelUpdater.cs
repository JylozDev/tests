namespace Game.Battle.CollectionDialog;

public class CollectionHighlightedItemsModelUpdater : UpdaterPoolItem, IUpdater
{
	private HighlightedItemsModel _highlightedItemsModel; //Field offset: 0x20
	private InventoryDragAndDropModel _inventoryDragAndDropModel; //Field offset: 0x28
	private List<IInventoryItemMoveContext> _itemMoveContexts; //Field offset: 0x30
	private InventoryIntention _inventoryIntention; //Field offset: 0x38
	private bool _isDragStarted; //Field offset: 0x40

	public CollectionHighlightedItemsModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CollectionHighlightedItemsModelUpdater Init(HighlightedItemsModel highlightedItemsModel, InventoryDragAndDropModel inventoryDragAndDropModel, List<IInventoryItemMoveContext> itemMoveContexts, InventoryIntention inventoryIntention) { }

	protected virtual void OnUpdate() { }

}

