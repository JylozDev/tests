namespace Game.Global.SettingsDialog.CompositeUpdaters;

public class TouchSettingsTabsUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private readonly List<IDisposable> _tabsContents; //Field offset: 0x28
	private readonly List<ILoadedContent> _loadedTabs; //Field offset: 0x30
	private readonly Action _openBlackList; //Field offset: 0x38
	private readonly Action _changeRegion; //Field offset: 0x40
	private GlobalModel _globalModel; //Field offset: 0x48
	private NetworkStatusModel _networkStatusModel; //Field offset: 0x50
	private TouchSettingsDialogView _view; //Field offset: 0x58
	private InputActions _inputActions; //Field offset: 0x60
	private GlobalLocalizationKeys _localizationKeys; //Field offset: 0x68
	private SettingsTabsModel _tabsModel; //Field offset: 0x70
	private TouchSettingsElementsTooltipUpdater _tooltipUpdater; //Field offset: 0x78
	private GameConfig _gameConfig; //Field offset: 0x80
	private UpdaterPool _updaterPool; //Field offset: 0x88
	private IRegisterDisposable _disposable; //Field offset: 0x90
	private GlobalScreenContent _globalScreenContent; //Field offset: 0x98
	private SettingsPreset _settingsPreset; //Field offset: 0xA0
	private GameSetting _gameSetting; //Field offset: 0xA8
	private TouchSettingsSoundTabView _soundTab; //Field offset: 0xB0
	private TouchSettingsSocialTabView _socialTab; //Field offset: 0xB8
	private TouchSettingsOtherTabView _otherTab; //Field offset: 0xC0
	private SettingsTabView _shownTab; //Field offset: 0xC8
	private Tab _shownTabId; //Field offset: 0xD0

	public TouchSettingsTabsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private TouchSettingsOtherTabView CreateOtherTab() { }

	private TouchSettingsSocialTabView CreateSocialTab() { }

	private void CreateSoundStepperUpdaters(StepperView[] stepperViewList) { }

	private TouchSettingsSoundTabView CreateSoundTab() { }

	protected virtual void Dispose() { }

	private SettingsTabView GetTab(Tab tab) { }

	public TouchSettingsTabsUpdater Init(GlobalModel globalModel, NetworkStatusModel networkStatusModel, TouchSettingsDialogView view, InputActions inputActions, GlobalLocalizationKeys localizationKeys, SettingsTabsModel tabsModel, TouchSettingsElementsTooltipUpdater tooltipUpdater, GameConfig gameConfig, UpdaterPool updaterPool, IRegisterDisposable disposable, GlobalScreenContent globalScreenContent, SettingsPreset settingsPreset) { }

	private void InitGraphicsTab(TouchSettingsGraphicsTabView view) { }

	private TTabView LoadTab(LoadedComponentContent<TTabView> content) { }

	private void OnChangeRegionClicked() { }

	protected virtual void OnUpdate() { }

	private void OpenBlackList() { }

	private void ShowTab(Tab tab) { }

	private void SkipTutorial() { }

}

