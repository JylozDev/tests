namespace Game.Battle.Storage;

public class UseItemDragAndDropModelUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDragAndDropModel _inventoryDragAndDropModel; //Field offset: 0x20
	private UseItemDragAndDropModel _useItemDragAndDropViewModel; //Field offset: 0x28
	private UseItemsRule _useItemsRule; //Field offset: 0x30
	private BlockedSlotsModel _blockedSlotsModel; //Field offset: 0x38

	public UseItemDragAndDropModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public UseItemDragAndDropModelUpdater Init(InventoryDragAndDropModel inventoryDragAndDropModel, UseItemDragAndDropModel useItemDragAndDropViewModel, UseItemsRule useItemsRule, BlockedSlotsModel blockedSlotsModel) { }

	private bool IsPassedAllRequirements(IItemMoveContext fromContext, IItemMoveContext toContext) { }

	protected virtual void OnUpdate() { }

}

