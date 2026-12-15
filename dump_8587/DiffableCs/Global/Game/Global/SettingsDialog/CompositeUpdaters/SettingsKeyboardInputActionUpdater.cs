namespace Game.Global.SettingsDialog.CompositeUpdaters;

public class SettingsKeyboardInputActionUpdater : UpdaterPoolItem, IUpdater, IInputHandler
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private readonly List<IUpdater> _hotkeyUpdaters; //Field offset: 0x28
	private readonly Action _playSoundUITab; //Field offset: 0x30
	private readonly Action _onCopyRealmIdClicked; //Field offset: 0x38
	private readonly Action _confirm; //Field offset: 0x40
	private readonly string _battleRoom; //Field offset: 0x48
	private KeyboardMouseSettingsView _view; //Field offset: 0x50
	private IScreenModel _settingsModel; //Field offset: 0x58
	private GameSetting _gameSetting; //Field offset: 0x60
	private GlobalModel _globalModel; //Field offset: 0x68
	private SettingsTabsModel _tabsModel; //Field offset: 0x70
	private GlobalLocalizationKeys _localizationKeys; //Field offset: 0x78
	private Text<LocalizedString, String, Int32> _realmIdFormat; //Field offset: 0x80
	[CompilerGenerated]
	private ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x88

	public private override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public SettingsKeyboardInputActionUpdater() { }

	private void Confirm() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	public SettingsKeyboardInputActionUpdater Init(GlobalModel globalModel, NetworkStatusModel networkStatusModel, KeyboardMouseSettingsView view, InputActions inputActions, GlobalLocalizationKeys localizationKeys, SettingsTabsModel tabsModel, ResolutionViewDescription resolutionViewDescription, GameConfig gameConfig, UpdaterPool updaterPool, IRegisterDisposable disposable, GlobalScreenContent globalScreenContent, SettingsPreset settingsPreset) { }

	private void OnCopyRealmIdClicked() { }

	protected virtual void OnUpdate() { }

	private void PlaySoundUITab() { }

	[CompilerGenerated]
	private void set_Handlers(ValueTuple<InputMask, IUpdater>[] value) { }

}

