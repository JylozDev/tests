namespace Game.Battle.PlotLoot.Dialog;

public class PlotLootDialogViewUpdater : UpdaterPoolItem, IUpdater
{
	private PlotLootDialogModel _model; //Field offset: 0x20
	private PlotLootDialogView _view; //Field offset: 0x28
	private int _itemsCount; //Field offset: 0x30
	private int _cargosCount; //Field offset: 0x34
	private int _currentTab; //Field offset: 0x38
	private int _currentPageIndex; //Field offset: 0x3C

	public PlotLootDialogViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PlotLootDialogViewUpdater Init(PlotLootDialogModel model, PlotLootDialogView view, InventoryDialogFooterView footer, string ownerClan, string ownerName) { }

	protected virtual void OnUpdate() { }

	private void UpdateCargosCount() { }

	private void UpdateItemsCount() { }

	private void UpdateTab() { }

}

