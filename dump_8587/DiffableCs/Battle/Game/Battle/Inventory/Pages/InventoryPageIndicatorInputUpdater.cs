namespace Game.Battle.Inventory.Pages;

public class InventoryPageIndicatorInputUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryPaginatorModel _model; //Field offset: 0x20
	private PaginatorView _view; //Field offset: 0x28

	public InventoryPageIndicatorInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryPageIndicatorInputUpdater Init(InventoryPaginatorModel model, PaginatorView view) { }

	protected virtual void OnUpdate() { }

}

