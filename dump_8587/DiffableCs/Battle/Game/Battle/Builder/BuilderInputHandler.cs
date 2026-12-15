namespace Game.Battle.Builder;

public class BuilderInputHandler : UpdaterPoolItem, IUpdater
{
	private IUpdater _updater; //Field offset: 0x20

	public BuilderInputHandler() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuilderInputHandler Init(BattleModel battleModel, PersonalNotificationModel personalNotificationModel, BuilderDialogView uiView, BuilderSlotsModel builderSlotsModel, NotificationError notificationError, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

