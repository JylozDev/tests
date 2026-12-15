namespace Game.Battle.Inventory;

public class InventoryCellsSlotsUpdater : UpdaterPoolItem, IUpdater
{
	private List<IUpdater> _updaters; //Field offset: 0x20

	public InventoryCellsSlotsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryCellsSlotsUpdater Init(BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, UpdaterPool updaterPool, List<IInventoryItemMoveContext> itemMoveContexts, ScrolledCellsUiView view, CurrentInventoryModel currentInventoryModel, int inventoryEntityId, IScreenModel screenModel, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

