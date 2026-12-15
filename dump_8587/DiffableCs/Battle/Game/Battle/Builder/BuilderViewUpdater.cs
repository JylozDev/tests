namespace Game.Battle.Builder;

public class BuilderViewUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public BuilderViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuilderViewUpdater Init(BuilderDialogView inventoryUiView, BattleModel battleModel, InventoryModels inventoryModels, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, int inventoryEntityId, BuilderSlotsModel builderSlotsModel, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

