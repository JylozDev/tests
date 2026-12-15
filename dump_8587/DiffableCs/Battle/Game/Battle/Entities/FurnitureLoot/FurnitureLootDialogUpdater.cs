namespace Game.Battle.Entities.FurnitureLoot;

public class FurnitureLootDialogUpdater : UpdaterPoolItem, IUpdater
{
	private IUpdater _updater; //Field offset: 0x20

	public FurnitureLootDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public FurnitureLootDialogUpdater Init(PlotLoot currentInventoryModel, FurnitureLootEntityInventoryModel inventoryModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, List<IUpdater> mainInputUpdaters, Transform dialogContainer, InputActions inputActions, Camera uiCamera, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

