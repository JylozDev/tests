namespace Game.Battle.PlotLoot.Dialog.Tabs;

public class PlotLootDialogTabsUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updater; //Field offset: 0x20
	private IDataModel _inventoryDataModel; //Field offset: 0x28
	private PlotLootDialogModel _dialogModel; //Field offset: 0x30
	private long _dataTickIndex; //Field offset: 0x38

	public PlotLootDialogTabsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PlotLootDialogTabsUpdater Init(PlotLoot currentInventoryModel, IDataModel inventoryDataModel, PlotLootDialogModel dialogModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, InventoryScreenContent inventoryScreenContent, InputActions inputActions, PlotLootDialogView view, Camera uiCamera, List<IUpdater> mainInputUpdaters, BusySlotsModel busySlotsModel, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	private void UpdateCargosCount() { }

	private void UpdateItemsCounts() { }

}

