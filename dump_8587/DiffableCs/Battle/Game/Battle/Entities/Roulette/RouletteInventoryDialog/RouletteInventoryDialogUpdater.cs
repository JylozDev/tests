namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog;

public class RouletteInventoryDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private IDisposable _disposableContent; //Field offset: 0x28

	public RouletteInventoryDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public RouletteInventoryDialogUpdater Init(RouletteInventory currentInventoryModel, InputActions inputActions, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, BattleModel battleModel, BattleActions actions, PlayerEntityModel player, Camera uiCamera, List<IUpdater> mainInputUpdaters, IRoomConnection roomConnection, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

