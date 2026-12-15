namespace Game.Battle.Inventory.Slot;

public class InventoryItemCountUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryItemCountView _view; //Field offset: 0x20
	private IInventoryItemModel _itemModel; //Field offset: 0x28
	private IInventoryStackModel _stackModel; //Field offset: 0x30
	private Nullable<Int32> _count; //Field offset: 0x38
	private Nullable<Boolean> _isActive; //Field offset: 0x40

	public InventoryItemCountUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private string GetTextValue(InventoryItemDescription itemDescription, IInventoryStackModel stackModel) { }

	public InventoryItemCountUpdater Init(IInventoryItemModel itemModel, IInventoryStackModel stackModel, InventoryItemCountView view) { }

	protected virtual void OnUpdate() { }

}

