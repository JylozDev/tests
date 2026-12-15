namespace Game.Battle.Laptop.ShopBuy;

public class TraderCardsSlotsUpdater : IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public TraderCardsSlotsUpdater(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, UpdaterPool updaterPool, List<TraderItemMoveContext> traderItemMoveContexts, TraderShowcaseView view, int inventoryEntityId, IRegisterDisposable disposable) { }

	public override void Update() { }

}

