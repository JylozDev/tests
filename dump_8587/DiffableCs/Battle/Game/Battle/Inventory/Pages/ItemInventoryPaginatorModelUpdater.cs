namespace Game.Battle.Inventory.Pages;

public class ItemInventoryPaginatorModelUpdater : UpdaterPoolItem, IUpdater
{
	private IDataModel _inventoryDataModel; //Field offset: 0x20
	private ItemInventoryPaginatorModel _model; //Field offset: 0x28
	private long _tickIndex; //Field offset: 0x30

	public ItemInventoryPaginatorModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ItemInventoryPaginatorModelUpdater Init(IDataModel inventoryDataModel, ItemInventoryPaginatorModel model) { }

	protected virtual void OnUpdate() { }

	private void Recalculate() { }

}

