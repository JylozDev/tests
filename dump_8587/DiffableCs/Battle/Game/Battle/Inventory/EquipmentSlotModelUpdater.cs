namespace Game.Battle.Inventory;

public class EquipmentSlotModelUpdater : UpdaterPoolItem, IUpdater
{
	private IEquipSlotModel _slotModel; //Field offset: 0x20
	private InventoryModels _inventoryModels; //Field offset: 0x28
	private IItemMoveContext _itemMoveContext; //Field offset: 0x30
	private InventoryItemView _view; //Field offset: 0x38
	private bool _isEmpty; //Field offset: 0x40

	public EquipmentSlotModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public EquipmentSlotModelUpdater Init(IEquipSlotModel slotModel, InventoryModels inventoryModels, InventoryItemView view, IItemMoveContext itemMoveContext) { }

	protected virtual void OnUpdate() { }

}

