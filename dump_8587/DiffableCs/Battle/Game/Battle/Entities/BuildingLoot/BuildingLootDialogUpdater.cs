namespace Game.Battle.Entities.BuildingLoot;

public class BuildingLootDialogUpdater : UpdaterPoolItem, IUpdater
{
	private IUpdater _updater; //Field offset: 0x20

	public BuildingLootDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private static long GetLootContainerRemoveTs(WorldEntitiesModel worldEntitiesModel, int lootEntityId) { }

	public BuildingLootDialogUpdater Init(PlotLoot currentInventoryModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, List<IUpdater> mainInputUpdaters, Transform dialogContainer, InputActions inputActions, Camera uiCamera, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	private static ValueTuple<String, String> ResolveOwner(WorldEntitiesModel worldEntitiesModel, int inventoryEntityId) { }

}

