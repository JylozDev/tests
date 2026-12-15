namespace Game.Battle.Settings;

public class BattleSettingsDialogUpdater : UpdaterPoolItem, IUpdater
{
	private IUpdater _updater; //Field offset: 0x20
	private IUpdater _buttonsInteractableModelUpdater; //Field offset: 0x28

	public BattleSettingsDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BattleSettingsDialogUpdater Init(BattleModel battleModel, GlobalModel globalModel, IRegisterDisposable disposable, InputHandlersManager inputHandlersManager, InputActions inputActions, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, Transform parent, GameConfig gameConfig, UpdaterPool updaterPool, NetworkStatusModel networkStatusModel) { }

	protected virtual void OnUpdate() { }

}

