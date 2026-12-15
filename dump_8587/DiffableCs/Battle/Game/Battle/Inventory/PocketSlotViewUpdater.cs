namespace Game.Battle.Inventory;

public class PocketSlotViewUpdater : UpdaterPoolItem, IUpdater
{
	private IPocketSlotModel _slotModel; //Field offset: 0x20
	private IPocketsModel _pocketsModel; //Field offset: 0x28
	private InventoryItemView _view; //Field offset: 0x30
	private InventoryDragAndDropModel _inventoryDragAndDropModel; //Field offset: 0x38
	private bool _isInteractable; //Field offset: 0x40
	private bool _showBlocked; //Field offset: 0x41
	private IItemMoveContext _draggedItem; //Field offset: 0x48

	public PocketSlotViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PocketSlotViewUpdater Init(IPocketSlotModel slotModel, IPocketsModel pocketsModel, InventoryItemView view, InventoryDragAndDropModel inventoryDragAndDropModel) { }

	protected virtual void OnUpdate() { }

}

