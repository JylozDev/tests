namespace Game.Battle.Inventory;

public class InventoryDragShadowValidModelUpdater : UpdaterPoolItem, IUpdater
{
	private List<IInventoryItemMoveContext> _itemMoveContexts; //Field offset: 0x20
	private IInventoryModel _inventoryModel; //Field offset: 0x28
	private InventoryIntention _inventoryIntention; //Field offset: 0x30
	private InventoryShadowAreaModel _shadowAreaModel; //Field offset: 0x38
	private InventoryDragAndDropModel _model; //Field offset: 0x40
	private Vector2Int _slotPosition; //Field offset: 0x48

	public InventoryDragShadowValidModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryDragShadowValidModelUpdater Init(List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InventoryIntention inventoryIntention, InventoryShadowAreaModel shadowAreaModel, InventoryDragAndDropModel model) { }

	protected virtual void OnUpdate() { }

	private bool UpdateState(Vector2Int slotPosition) { }

}

