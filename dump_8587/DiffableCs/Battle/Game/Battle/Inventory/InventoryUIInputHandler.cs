namespace Game.Battle.Inventory;

public class InventoryUIInputHandler : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public InventoryUIInputHandler(InventoryUiView inventoryUiView, InputActions inputActions, GlobalModel globalModel, BattleModel battleModel, InventoryModels inventoryModels, CurrentInventoryModel currentInventoryModel, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, ItemTooltipView tooltipView, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, IScreenModel inventoryScreenModel, Camera uiCamera, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

