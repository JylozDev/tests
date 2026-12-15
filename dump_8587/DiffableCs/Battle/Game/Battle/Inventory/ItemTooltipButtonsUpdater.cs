namespace Game.Battle.Inventory;

public class ItemTooltipButtonsUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public ItemTooltipButtonsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ItemTooltipButtonsUpdater Init(BattleModeDescription battleModeDescription, CurrentInventoryModel currentInventoryModel, BattleModel battleModel, ItemTooltipView tooltipView, InventoryItemViewDescriptions inventoryItemViewDescriptions, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

