namespace Game.Battle.EntityModel.Roulette.RouletteBarter;

public class RouletteBarterUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public RouletteBarterUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public RouletteBarterUpdater Init(TabData<RouletteTab> currentTab, GlobalModel globalModel, PlayerClientModel playerClientModel, IInventoryModel playerInventory, RouletteBarterModel barterModel, PooledLoadedComponentContent<RouletteRecipeView> recipeTemplate, RouletteInventoryDialogView dialogView, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

