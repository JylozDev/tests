namespace Game.Battle.Inventory;

public class InventoryPocketViewUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public InventoryPocketViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryPocketViewUpdater Init(BattleModel battleModel, InventoryModels inventoryModels, IInventoryModel inventoryModel, CurrentInventoryModel currentInventoryModel, InventoryUiView inventoryUiView, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, InventoryScreenContent inventoryScreenContent, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

