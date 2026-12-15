namespace Game.Global.SettingsDialog.CompositeUpdaters;

public class KeyboardMouseSettingsTabsUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public GameSettingsModel gameSettings; //Field offset: 0x10
		public KeyboardMouseSettingsTabsUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass40_0() { }

		internal bool <CreateSocialTab>b__0() { }

		internal void <CreateSocialTab>b__1() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private readonly List<IUpdater> _controlBindingUpdaters; //Field offset: 0x28
	private readonly List<IDisposable> _tabsContents; //Field offset: 0x30
	private readonly List<ILoadedContent> _loadedTabs; //Field offset: 0x38
	private readonly Action _openBlackList; //Field offset: 0x40
	private readonly Action _changeRegion; //Field offset: 0x48
	private GlobalModel _globalModel; //Field offset: 0x50
	private NetworkStatusModel _networkStatusModel; //Field offset: 0x58
	private KeyboardMouseSettingsView _view; //Field offset: 0x60
	private InputActions _inputActions; //Field offset: 0x68
	private GlobalLocalizationKeys _localizationKeys; //Field offset: 0x70
	private SettingsTabsModel _tabsModel; //Field offset: 0x78
	private KeyboardSettingsElementsTooltipUpdater _tooltipUpdater; //Field offset: 0x80
	private ResolutionViewDescription _resolutionViewDescription; //Field offset: 0x88
	private GameConfig _gameConfig; //Field offset: 0x90
	private UpdaterPool _updaterPool; //Field offset: 0x98
	private IRegisterDisposable _disposable; //Field offset: 0xA0
	private GlobalScreenContent _globalScreenContent; //Field offset: 0xA8
	private SettingsPreset _settingsPreset; //Field offset: 0xB0
	private GameSetting _gameSetting; //Field offset: 0xB8
	private KeyboardMouseSettingsSoundTabView _soundTab; //Field offset: 0xC0
	private KeyboardMouseSettingsControlsTabView _controlsTab; //Field offset: 0xC8
	private KeyboardMouseSettingsSocialTabView _socialTab; //Field offset: 0xD0
	private KeyboardMouseSettingsOtherTabView _otherTab; //Field offset: 0xD8
	private KeyboardControlBindings _controlBindings; //Field offset: 0xE0
	private SettingsTabView _shownTab; //Field offset: 0xE8
	private Tab _shownTabId; //Field offset: 0xF0

	public KeyboardMouseSettingsTabsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private ControlBindingRowsUpdater CreateBindingRowsUpdater(ControlBindingRowsViewModel rowsViewModel, GlobalUISoundModel uiSoundModel) { }

	private KeyboardMouseSettingsControlsTabView CreateControlsTab() { }

	private KeyboardMouseSettingsOtherTabView CreateOtherTab() { }

	private KeyboardMouseSettingsSocialTabView CreateSocialTab() { }

	private void CreateSoundStepperUpdaters(StepperView[] stepperViewList) { }

	private KeyboardMouseSettingsSoundTabView CreateSoundTab() { }

	protected virtual void Dispose() { }

	private void EnsureControlBinderCreated() { }

	private SettingsTabView GetTab(Tab tab) { }

	private bool HasFocusedInputField() { }

	public KeyboardMouseSettingsTabsUpdater Init(GlobalModel globalModel, NetworkStatusModel networkStatusModel, KeyboardMouseSettingsView view, InputActions inputActions, GlobalLocalizationKeys localizationKeys, SettingsTabsModel tabsModel, KeyboardSettingsElementsTooltipUpdater tooltipUpdater, ResolutionViewDescription resolutionViewDescription, GameConfig gameConfig, UpdaterPool updaterPool, IRegisterDisposable disposable, GlobalScreenContent globalScreenContent, SettingsPreset settingsPreset) { }

	private void InitGraphicsTab(KeyboardMouseSettingsGraphicsTabView view) { }

	private TTabView LoadTab(LoadedComponentContent<TTabView> content) { }

	private ClientEventLabel MapTabToTag(Tab tab) { }

	private void OnChangeRegionClicked() { }

	protected virtual void OnUpdate() { }

	private void OpenBlackList() { }

	private void ShowTab(Tab tab) { }

	private void SkipTutorial() { }

}

