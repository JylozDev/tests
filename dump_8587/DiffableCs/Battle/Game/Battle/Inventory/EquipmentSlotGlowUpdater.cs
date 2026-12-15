namespace Game.Battle.Inventory;

public class EquipmentSlotGlowUpdater : UpdaterPoolItem, IUpdater
{
	private IEquipSlotModel _slotModel; //Field offset: 0x20
	private InventoryItemView _view; //Field offset: 0x28
	private InventoryDragAndDropModel _inventoryDragAndDropModel; //Field offset: 0x30
	private IItemMoveContext _equipItemMoveContext; //Field offset: 0x38
	private UseItemsRule _useItemsRule; //Field offset: 0x40
	private BlockedSlotsModel _blockedSlotsModel; //Field offset: 0x48

	public EquipmentSlotGlowUpdater() { }

	private bool CanSetEquip(IItemMoveContext fromContext) { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public EquipmentSlotGlowUpdater Init(IEquipSlotModel slotModel, InventoryItemView view, InventoryDragAndDropModel inventoryDragAndDropModel, IItemMoveContext equipItemMoveContext, UseItemsRule useItemsRule, BlockedSlotsModel blockedSlotsModel) { }

	private bool IsPassedAllRequirements(IItemMoveContext fromContext) { }

	protected virtual void OnUpdate() { }

}

