namespace Game.Global.Settings;

public class GameSetting
{
	[CompilerGenerated]
	private struct <TrySave>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GameSetting <>4__this; //Field offset: 0x28
		public IValue settingsSerialized; //Field offset: 0x30
		private TaskAwaiter<Maybe`1<Exception>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly String[] <LocaleIdentifiers>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private float <DirtyChangeTs>k__BackingField; //Field offset: 0x18
	private readonly GameSettingsModel _gameSettingsModel; //Field offset: 0x20
	private readonly ISerializedModel _settings; //Field offset: 0x28
	private readonly ValueFileStorage _settingsDataStorage; //Field offset: 0x30
	private readonly PreferredSettingsApplier _preferredSettingsApplier; //Field offset: 0x38
	private readonly ResolutionViewDescription _resolutionViewDescription; //Field offset: 0x40
	private readonly InputActionAsset _actionAsset; //Field offset: 0x48
	private readonly IRoomConnections _roomConnections; //Field offset: 0x50
	private readonly AdvancedGameSettings _advancedGameSettings; //Field offset: 0x58
	private readonly ISerializedModel _defaultSettings; //Field offset: 0x60

	public float DirtyChangeTs
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public GameSettingsModel GameSettingsModel
	{
		 get { } //Length: 5
	}

	public bool IsDirty
	{
		 get { } //Length: 29
	}

	public String[] LocaleIdentifiers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GameSetting(AdvancedGameSettings advancedGameSettings, SettingsPreset settingsPreset, SettingsModel settings, String[] localeIdentifiers, ValueFileStorage settingsDataStorage, PreferredSettingsApplier preferredSettingsApplier, ResolutionViewDescription resolutionViewDescription, SettingsQualityDescription defaultPlatformQuality, string defaultLocale, SoundLocalizationDescription defaultSoundLocalization, InputActionAsset actionAsset, IRoomConnections roomConnections, DeviceId deviceModelCurrentDeviceId) { }

	public void Apply() { }

	public void ApplyPreferredSettings() { }

	public void DiscardFieldsBuffers() { }

	[CompilerGenerated]
	public float get_DirtyChangeTs() { }

	public GameSettingsModel get_GameSettingsModel() { }

	public bool get_IsDirty() { }

	[CompilerGenerated]
	public String[] get_LocaleIdentifiers() { }

	public Vector2Int GetResolutionById(string resolutionId) { }

	private bool HasBindingOverrides() { }

	public void ResetAudioDevice(IChangeBufferValue<String> deviceSetting) { }

	public void ResetToDefaultSettings() { }

	private void SendSocialSettings() { }

	[CompilerGenerated]
	public void set_DirtyChangeTs(float value) { }

	public void SetControlSettings() { }

	private void TrySave() { }

	[AsyncStateMachine(typeof(<TrySave>d__31))]
	private void TrySave(IValue settingsSerialized) { }

}

