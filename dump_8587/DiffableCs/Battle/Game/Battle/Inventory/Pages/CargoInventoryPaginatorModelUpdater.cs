namespace Game.Battle.Inventory.Pages;

public class CargoInventoryPaginatorModelUpdater : UpdaterPoolItem, IUpdater
{
	private IDataModel _inventoryDataModel; //Field offset: 0x20
	private CargoInventoryPaginatorModel _model; //Field offset: 0x28
	private long _tickIndex; //Field offset: 0x30

	public CargoInventoryPaginatorModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoInventoryPaginatorModelUpdater Init(IDataModel inventoryDataModel, CargoInventoryPaginatorModel model) { }

	protected virtual void OnUpdate() { }

	private void Recalculate() { }

}

