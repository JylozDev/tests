namespace Game.Battle.Inventory;

public class DragItemInputUpdater : IUpdater
{
	private readonly DraggableItemsModel _draggableItemsModel; //Field offset: 0x10
	private readonly InventoryDragAndDropModel _inventoryDragModel; //Field offset: 0x18
	private readonly ScrollableItemsModel _scrollableItemsModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28

	public DragItemInputUpdater(BattleModel battleModel) { }

	private bool CheckIsBlocked(IItemMoveContext draggableModel) { }

	private bool IsVerticalMove(PointerEventData eventData, float scrollSectorSize) { }

	private void OnBeginDrag(IItemMoveContext draggableModel, DraggableItemView view) { }

	private void OnDrag(DraggableItemView view, IItemMoveContext draggableModel) { }

	private void OnEndDrag(DraggableItemView view, IItemMoveContext draggableModel) { }

	public override void Update() { }

}

