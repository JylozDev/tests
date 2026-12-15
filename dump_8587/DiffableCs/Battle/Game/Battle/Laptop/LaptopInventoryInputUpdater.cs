namespace Game.Battle.Laptop;

public class LaptopInventoryInputUpdater : IUpdater
{
	private readonly IUpdater _clickableItemsUpdater; //Field offset: 0x10
	private readonly IUpdater _hoverableItemsUpdater; //Field offset: 0x18
	private readonly InventoryUIInputHandler _inventoryUIInputHandler; //Field offset: 0x20

	public LaptopInventoryInputUpdater(GlobalModel globalModel, BattleModel battleModel, Trader currentInventoryModel, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InputActions inputActions, LaptopDialogView view, ItemTooltipView tooltipView, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, Camera uiCamera, IRoomConnection roomConnection, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

