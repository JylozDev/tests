namespace Game.Battle.Storage;

public class InventoryDragAndDropModelUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDragAndDropModel _model; //Field offset: 0x20
	private ScrolledCellsUiView _inventoryCellsUiView; //Field offset: 0x28
	private List<IInventoryItemMoveContext> _itemMoveContexts; //Field offset: 0x30
	private IInventoryModel _inventoryModel; //Field offset: 0x38
	private ClickableItemsModel _clickableItemsModel; //Field offset: 0x40
	private Camera _uiCamera; //Field offset: 0x48
	private float _cellSize; //Field offset: 0x50
	private int _lastX; //Field offset: 0x54
	private int _lastY; //Field offset: 0x58
	private IInventoryItemMoveContext _hover; //Field offset: 0x60

	public InventoryDragAndDropModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryDragAndDropModelUpdater Init(InventoryDragAndDropModel model, ScrolledCellsUiView inventoryCellsUiView, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, ClickableItemsModel clickableItemsModel, Camera uiCamera) { }

	protected virtual void OnUpdate() { }

}

