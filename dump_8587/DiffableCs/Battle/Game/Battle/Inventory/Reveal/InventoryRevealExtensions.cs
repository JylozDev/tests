namespace Game.Battle.Inventory.Reveal;

[Extension]
public static class InventoryRevealExtensions
{

	[Extension]
	public static IRevealContainerModel GetRevealModel(InventoryRevealModel model, IInventoryModel inventoryModel, InventoryRevealIdModel revealIdModel) { }

	public static bool HasRevealedSlots(BusySlotsModel busySlotsModel, IRevealContainerModel revealContainerModel) { }

	public static bool IsRevealed(IInventorySlotModel slot, IRevealContainerModel revealContainerModel) { }

	public static bool IsRevealed(InventorySlotDescription slot, IRevealContainerModel revealContainerModel) { }

	public static void TryAddInventoryRevealUpdaters(List<IUpdater> updaters, IRevealContainerModel revealContainerModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, List<IInventoryItemMoveContext> itemMoveContexts, ExternalInventoryDialogView uiView, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

}

