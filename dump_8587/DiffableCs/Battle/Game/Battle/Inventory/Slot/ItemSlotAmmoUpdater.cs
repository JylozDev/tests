namespace Game.Battle.Inventory.Slot;

public class ItemSlotAmmoUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryItemTypeViewDescriptions _inventoryItemTypeViewDescriptions; //Field offset: 0x20
	private IInventoryItemModel _model; //Field offset: 0x28
	private IAmmoModel _ammoModel; //Field offset: 0x30
	private InventoryItemAmmoView _view; //Field offset: 0x38
	private ItemAmmoType _itemAmmoType; //Field offset: 0x40
	private Nullable<Boolean> _isActive; //Field offset: 0x44
	private Nullable<Int32> _ammoCount; //Field offset: 0x48

	public ItemSlotAmmoUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private string GetAmmoSymbol() { }

	public ItemSlotAmmoUpdater Init(GlobalScreenContent globalScreenContent, IInventoryItemModel model, IAmmoModel ammoModel, InventoryItemAmmoView view, ItemAmmoType itemAmmoType) { }

	protected virtual void OnUpdate() { }

}

