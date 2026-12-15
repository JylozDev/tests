namespace Game.Battle.Inventory.Cost;

public class PagedInventoryCostViewUpdater : UpdaterPoolItem, IUpdater
{
	private ItemInventoryPaginatorModel _inventoryPagesModel; //Field offset: 0x20
	private TextLabel<Money> _totalCostView; //Field offset: 0x28
	private PlotLootDialogModel _dialogModel; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38

	public PagedInventoryCostViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private int CountCost() { }

	protected virtual void Dispose() { }

	public PagedInventoryCostViewUpdater Init(PlotLootDialogModel dialogModel, ItemInventoryPaginatorModel inventoryPagesModel, TextLabel<Money> totalCostView) { }

	protected virtual void OnUpdate() { }

}

