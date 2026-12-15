namespace Game.Battle.Inventory;

public class DragShadowModelUpdater : UpdaterPoolItem, IUpdater
{
	private List<IInventoryItemMoveContext> _itemMoveContexts; //Field offset: 0x20
	private IInventoryModel _inventoryModel; //Field offset: 0x28
	private InventoryShadowAreaModel _shadowAreaModel; //Field offset: 0x30
	private InventoryDragAndDropModel _model; //Field offset: 0x38
	private float _cellSize; //Field offset: 0x40
	private RectTransform _areaTransform; //Field offset: 0x48
	private UseItemsRule _useItemsRule; //Field offset: 0x50
	private Camera _uiCamera; //Field offset: 0x58
	private int _lastX; //Field offset: 0x60
	private int _lastY; //Field offset: 0x64

	public DragShadowModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public DragShadowModelUpdater Init(List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InventoryShadowAreaModel shadowAreaModel, InventoryDragAndDropModel model, float cellSize, RectTransform areaTransform, UseItemsRule useItemsRule, Camera uiCamera) { }

	private bool IsSlotsOccupiedByItemWithCoordinates(int x, int y, out IItemMoveContext toContext) { }

	protected virtual void OnUpdate() { }

	private void UpdateDragShadow() { }

}

