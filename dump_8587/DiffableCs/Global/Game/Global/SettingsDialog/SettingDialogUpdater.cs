namespace Game.Global.SettingsDialog;

public class SettingDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private readonly SceneReloadRequiredModel _sceneReloadRequiredModel; //Field offset: 0x28
	private readonly SettingsTabsModel _tabsModel; //Field offset: 0x30
	private GlobalModel _globalModel; //Field offset: 0x38
	private GlobalLocalizationKeys _localizationKeys; //Field offset: 0x40
	private InputActions _inputActions; //Field offset: 0x48
	private InputHandlersManager _inputHandlersManager; //Field offset: 0x50
	private IInputHandler _inputActionUpdater; //Field offset: 0x58
	private IDisposable _viewDisposable; //Field offset: 0x60

	public SettingDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SettingDialogUpdater Init(GlobalModel globalModel, NetworkStatusModel networkStatusModel, InputHandlersManager inputHandlersManager, InputActions inputActions, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, Transform parent, GameConfig gameConfig, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

	private void SetServerSettings(GameSetting gameSetting, SocialModel globalModelSocialModel) { }

	private void TryOpenSceneReloadRequiredDialog() { }

}

