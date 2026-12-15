namespace Game.Battle.EntityModel.PersonalRepository;

public class PersonalRepositoryDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private IDisposable _messageDisposableContent; //Field offset: 0x28
	private IDisposable _disposableContent; //Field offset: 0x30

	public PersonalRepositoryDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PersonalRepositoryDialogUpdater Init(PersonalRepository currentInventoryModel, GlobalModel globalModel, InteractRaycastModel interactRaycastModel, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, BattleModel battleModel, BattleActions actions, PersonalNotificationModel notificationModel, Camera uiCamera, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

