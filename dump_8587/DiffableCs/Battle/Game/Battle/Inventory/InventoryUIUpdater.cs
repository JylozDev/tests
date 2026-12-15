namespace Game.Battle.Inventory;

public class InventoryUIUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public InventoryUIUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryUIUpdater Init(GlobalModel globalModel, BattleModel battleModel, int inventoryEntityId, CurrentInventoryModel currentInventoryModel, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, InventoryUiView inventoryUiView, ItemTooltipView tooltipView, Transform canvasParent, InputActions inputActions, Camera uiCamera, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

