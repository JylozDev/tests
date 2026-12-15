namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingCloseOnPoopPileUpdater : UpdaterPoolItem, IUpdater
{
	private IMoneyWorkbenchModel _moneyWorkbenchModel; //Field offset: 0x20
	private InventoryDialogModel _inventoryDialogModel; //Field offset: 0x28

	public MoneyLaunderingCloseOnPoopPileUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyLaunderingCloseOnPoopPileUpdater Init(IMoneyWorkbenchModel moneyWorkbenchModel, InventoryDialogModel inventoryDialogModel) { }

	protected virtual void OnUpdate() { }

}

