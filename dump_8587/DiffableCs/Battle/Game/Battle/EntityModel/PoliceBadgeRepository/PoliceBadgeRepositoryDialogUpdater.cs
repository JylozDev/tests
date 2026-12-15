namespace Game.Battle.EntityModel.PoliceBadgeRepository;

public class PoliceBadgeRepositoryDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private IDisposable _disposableContent; //Field offset: 0x28
	private IDisposable _messageDisposableContent; //Field offset: 0x30

	public PoliceBadgeRepositoryDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PoliceBadgeRepositoryDialogUpdater Init(PoliceBadgeRepository currentInventoryModel, GlobalModel globalModel, InteractRaycastModel interactRaycastModel, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, BattleModel battleModel, BattleActions actions, PersonalNotificationModel notificationModel, Camera uiCamera, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

