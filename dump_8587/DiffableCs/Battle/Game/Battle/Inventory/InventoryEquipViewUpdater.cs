namespace Game.Battle.Inventory;

public class InventoryEquipViewUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public InventoryEquipViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryEquipViewUpdater Init(InventoryModels inventoryModels, BattleModel battleModel, IInventoryModel inventoryModel, CurrentInventoryModel currentInventoryModel, InventoryUiView inventoryUiView, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, InventoryScreenContent inventoryScreenContent, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

