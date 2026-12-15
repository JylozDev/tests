namespace Game.Battle.PlotContainer;

public class PlotContainerDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private IDisposable _disposableContent; //Field offset: 0x28

	public PlotContainerDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PlotContainerDialogUpdater Init(PlotContainer currentInventoryModel, GlobalModel globalModel, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, BattleModel battleModel, BattleActions actions, InteractRaycastModel interactRaycastModel, PersonalNotificationModel notificationModel, Camera uiCamera, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

