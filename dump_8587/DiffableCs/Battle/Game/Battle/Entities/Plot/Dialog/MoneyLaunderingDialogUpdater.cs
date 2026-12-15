namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private PlayerEntityModel _player; //Field offset: 0x28
	private PlotEntityModel _plotEntityModel; //Field offset: 0x30
	private IDisposableContent<MoneyLaunderingDialogView> _content; //Field offset: 0x38

	public MoneyLaunderingDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyLaunderingDialogUpdater Init(MoneyWorkbench currentInventoryModel, List<IUpdater> mainInputUpdaters, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, Transform canvasParent, BattleModel battleModel, GlobalModel globalModel, IRoomConnection battleRoomConnection, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

