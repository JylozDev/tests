namespace Game.Battle.Inventory;

public class InventorySlotRareUpdater : UpdaterPoolItem, IUpdater
{
	private IInventoryItemModel _itemModel; //Field offset: 0x20
	private IItemRareView _view; //Field offset: 0x28

	public InventorySlotRareUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventorySlotRareUpdater Init(IInventoryItemModel itemModel, IItemRareView view) { }

	protected virtual void OnUpdate() { }

}

