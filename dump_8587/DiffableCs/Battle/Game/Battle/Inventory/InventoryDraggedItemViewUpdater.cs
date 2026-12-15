namespace Game.Battle.Inventory;

public class InventoryDraggedItemViewUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDragAndDropModel _model; //Field offset: 0x20
	private InventoryItemViewDescriptions _viewDescriptions; //Field offset: 0x28
	private InventoryItemTypeViewDescriptions _itemTypeViewDescriptions; //Field offset: 0x30
	private float _cellSize; //Field offset: 0x38
	private Vector2 _cellPadding; //Field offset: 0x3C
	private TooltipModel _tooltipModel; //Field offset: 0x48
	private TooltipMiniModel _tooltipMiniModel; //Field offset: 0x50
	private IComponentInstantiateContent<DragItemView> _itemContent; //Field offset: 0x58
	private Transform _canvasParent; //Field offset: 0x60
	private InventorySelectedModel _inventorySelectedModel; //Field offset: 0x68
	private Camera _uiCamera; //Field offset: 0x70
	private GameObject _uiEmitter; //Field offset: 0x78
	private IDisposableContent<DragItemView> _disposableContent; //Field offset: 0x80

	public InventoryDraggedItemViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private void DisposeContent() { }

	public InventoryDraggedItemViewUpdater Init(InventoryModels inventoryModels, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<DragItemView> itemContent, Transform canvasParent, InventoryUiView inventoryUiView, BattleModel battleModel, TooltipMiniModel tooltipMiniModel, Camera uiCamera, GameObject uiEmitter) { }

	protected virtual void OnUpdate() { }

	private void SetItemPosition(DragItemView item, Vector3 movePosition) { }

}

