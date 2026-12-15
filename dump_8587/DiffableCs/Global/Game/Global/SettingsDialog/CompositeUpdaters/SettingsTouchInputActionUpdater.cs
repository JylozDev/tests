namespace Game.Global.SettingsDialog.CompositeUpdaters;

public class SettingsTouchInputActionUpdater : UpdaterPoolItem, IInputHandler
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private readonly Action _playSoundUITab; //Field offset: 0x28
	private readonly Action _onCopyRealmIdClicked; //Field offset: 0x30
	private readonly Action _confirm; //Field offset: 0x38
	private GlobalModel _globalModel; //Field offset: 0x40
	private GlobalScreenContent _globalScreenContent; //Field offset: 0x48
	private IScreenModel _settingsModel; //Field offset: 0x50
	private GameSetting _gameSetting; //Field offset: 0x58
	private Text<LocalizedString, String, Int32> _realmIdFormat; //Field offset: 0x60
	[CompilerGenerated]
	private ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x68

	public private override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public SettingsTouchInputActionUpdater() { }

	private void Confirm() { }

	protected virtual void Dispose() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	public SettingsTouchInputActionUpdater Init(GlobalModel globalModel, NetworkStatusModel networkStatusModel, TouchSettingsDialogView view, InputActions inputActions, SettingsKeys settingsKeys, SettingsTabsModel tabsModel, GlobalScreenContent globalScreenContent, SettingsPreset settingsPreset, GameConfig gameConfig, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	private void OnCopyRealmIdClicked() { }

	private void PlaySoundUITab() { }

	[CompilerGenerated]
	private void set_Handlers(ValueTuple<InputMask, IUpdater>[] value) { }

}

