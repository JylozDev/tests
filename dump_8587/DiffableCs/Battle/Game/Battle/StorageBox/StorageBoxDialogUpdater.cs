namespace Game.Battle.StorageBox;

public class StorageBoxDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updater; //Field offset: 0x20
	private IDisposable _disposableContent; //Field offset: 0x28

	public StorageBoxDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public StorageBoxDialogUpdater Init(StorageBox currentInventoryModel, GlobalModel globalModel, BattleModel battleModel, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, BattleActions actions, InteractRaycastModel interactRaycastModel, PersonalNotificationModel notificationModel, Camera uiCamera, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

