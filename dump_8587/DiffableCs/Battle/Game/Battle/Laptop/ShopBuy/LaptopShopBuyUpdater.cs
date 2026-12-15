namespace Game.Battle.Laptop.ShopBuy;

public class LaptopShopBuyUpdater : IUpdater
{
	private readonly IUpdater _traderUpdater; //Field offset: 0x10

	public LaptopShopBuyUpdater(GlobalModel globalModel, BattleModel battleModel, Trader currentInventoryModel, LaptopDialogView view, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, InventoryScreenContent inventoryScreenContent, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InventoryUiView inventoryUIView, Transform dialogContainer, LaptopViewDescriptions laptopViewDescriptions, ItemTooltipView tooltipView, InputActions inputActions, Camera uiCamera, PlayerEntityModel playerEntityModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

