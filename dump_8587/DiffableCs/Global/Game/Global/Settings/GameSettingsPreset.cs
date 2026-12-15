namespace Game.Global.Settings;

[CreateAssetMenu(fileName = "GameSettingsPreset", menuName = "ScriptableObjects/Settings/GamePreset")]
public class GameSettingsPreset : ScriptableObject
{
	[CompilerGenerated]
	[Range(0.1, 1)]
	[SerializeField]
	private float <Sensitivity>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Range(0.1, 1)]
	[SerializeField]
	private float <SensitivityAim>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private LocaleIdentifier <Locale>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<SoundLocalizationDescription> <SoundLocale>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private bool <KeyMarker3DInHudSettings>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private bool <HoldSprint>k__BackingField; //Field offset: 0x39
	[CompilerGenerated]
	[SerializeField]
	private bool <HoldCrouch>k__BackingField; //Field offset: 0x3A
	[CompilerGenerated]
	[SerializeField]
	private bool <InvertMouseY>k__BackingField; //Field offset: 0x3B
	[CompilerGenerated]
	[SerializeField]
	private bool <HoldAim>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private bool <UseAutoRepeat>k__BackingField; //Field offset: 0x3D
	[CompilerGenerated]
	[SerializeField]
	private bool <CloseInfoDialogOnCameraMove>k__BackingField; //Field offset: 0x3E
	[CompilerGenerated]
	[SerializeField]
	private bool <VehicleAimPointEnabled>k__BackingField; //Field offset: 0x3F
	[CompilerGenerated]
	[SerializeField]
	private bool <AimPointKickEnabled>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private HelicopterInputSetting <HelicopterInputSetting>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[SerializeField]
	private bool <SoundIndications>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Header("Audio")]
	[SerializeField]
	private string <SoundOutputDevice>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <MasterVolume>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <GameMusicVolume>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <RadioVolume>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <VoicesVolume>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <EffectsVolume>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private bool <KeepAudioPlayingOnFocusLoss>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	[Header("Streaming Mode")]
	[SerializeField]
	private bool <StreamerMode>k__BackingField; //Field offset: 0x6D
	[CompilerGenerated]
	[SerializeField]
	private StreamerSoftware <StreamerSoftware>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private string <StreamerSoftwareIp>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private string <StreamerSoftwarePort>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private string <StreamerSoftwareSourceName>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private bool <StreamerBlockRealmMap>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private bool <StreamerBlockBattleMap>k__BackingField; //Field offset: 0x91
	[CompilerGenerated]
	[SerializeField]
	private bool <StreamerBlockClan>k__BackingField; //Field offset: 0x92
	[CompilerGenerated]
	[SerializeField]
	private bool <StreamerBlockSwitchRealm>k__BackingField; //Field offset: 0x93
	[CompilerGenerated]
	[SerializeField]
	private bool <StreamerBlockLandOwnership>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	[Header("Debug")]
	[SerializeField]
	private bool <Cinematic>k__BackingField; //Field offset: 0x95

	public private bool AimPointKickEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool Cinematic
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool CloseInfoDialogOnCameraMove
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float EffectsVolume
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float GameMusicVolume
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private HelicopterInputSetting HelicopterInputSetting
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool HoldAim
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool HoldCrouch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool HoldSprint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool InvertMouseY
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool KeepAudioPlayingOnFocusLoss
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool KeyMarker3DInHudSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LocaleIdentifier Locale
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 18
	}

	public private float MasterVolume
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float RadioVolume
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float Sensitivity
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SensitivityAim
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool SoundIndications
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private IdentifiedProperty<SoundLocalizationDescription> SoundLocale
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string SoundOutputDevice
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool StreamerBlockBattleMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool StreamerBlockClan
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool StreamerBlockLandOwnership
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool StreamerBlockRealmMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool StreamerBlockSwitchRealm
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool StreamerMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private StreamerSoftware StreamerSoftware
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string StreamerSoftwareIp
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string StreamerSoftwarePort
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private string StreamerSoftwareSourceName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private bool UseAutoRepeat
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool VehicleAimPointEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float VoicesVolume
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public GameSettingsPreset() { }

	[CompilerGenerated]
	public bool get_AimPointKickEnabled() { }

	[CompilerGenerated]
	public bool get_Cinematic() { }

	[CompilerGenerated]
	public bool get_CloseInfoDialogOnCameraMove() { }

	[CompilerGenerated]
	public float get_EffectsVolume() { }

	[CompilerGenerated]
	public float get_GameMusicVolume() { }

	[CompilerGenerated]
	public HelicopterInputSetting get_HelicopterInputSetting() { }

	[CompilerGenerated]
	public bool get_HoldAim() { }

	[CompilerGenerated]
	public bool get_HoldCrouch() { }

	[CompilerGenerated]
	public bool get_HoldSprint() { }

	[CompilerGenerated]
	public bool get_InvertMouseY() { }

	[CompilerGenerated]
	public bool get_KeepAudioPlayingOnFocusLoss() { }

	[CompilerGenerated]
	public bool get_KeyMarker3DInHudSettings() { }

	[CompilerGenerated]
	public LocaleIdentifier get_Locale() { }

	[CompilerGenerated]
	public float get_MasterVolume() { }

	[CompilerGenerated]
	public float get_RadioVolume() { }

	[CompilerGenerated]
	public float get_Sensitivity() { }

	[CompilerGenerated]
	public float get_SensitivityAim() { }

	[CompilerGenerated]
	public bool get_SoundIndications() { }

	[CompilerGenerated]
	public IdentifiedProperty<SoundLocalizationDescription> get_SoundLocale() { }

	[CompilerGenerated]
	public string get_SoundOutputDevice() { }

	[CompilerGenerated]
	public bool get_StreamerBlockBattleMap() { }

	[CompilerGenerated]
	public bool get_StreamerBlockClan() { }

	[CompilerGenerated]
	public bool get_StreamerBlockLandOwnership() { }

	[CompilerGenerated]
	public bool get_StreamerBlockRealmMap() { }

	[CompilerGenerated]
	public bool get_StreamerBlockSwitchRealm() { }

	[CompilerGenerated]
	public bool get_StreamerMode() { }

	[CompilerGenerated]
	public StreamerSoftware get_StreamerSoftware() { }

	[CompilerGenerated]
	public string get_StreamerSoftwareIp() { }

	[CompilerGenerated]
	public string get_StreamerSoftwarePort() { }

	[CompilerGenerated]
	public string get_StreamerSoftwareSourceName() { }

	[CompilerGenerated]
	public bool get_UseAutoRepeat() { }

	[CompilerGenerated]
	public bool get_VehicleAimPointEnabled() { }

	[CompilerGenerated]
	public float get_VoicesVolume() { }

	[CompilerGenerated]
	private void set_AimPointKickEnabled(bool value) { }

	[CompilerGenerated]
	private void set_Cinematic(bool value) { }

	[CompilerGenerated]
	private void set_CloseInfoDialogOnCameraMove(bool value) { }

	[CompilerGenerated]
	private void set_EffectsVolume(float value) { }

	[CompilerGenerated]
	private void set_GameMusicVolume(float value) { }

	[CompilerGenerated]
	private void set_HelicopterInputSetting(HelicopterInputSetting value) { }

	[CompilerGenerated]
	private void set_HoldAim(bool value) { }

	[CompilerGenerated]
	private void set_HoldCrouch(bool value) { }

	[CompilerGenerated]
	private void set_HoldSprint(bool value) { }

	[CompilerGenerated]
	private void set_InvertMouseY(bool value) { }

	[CompilerGenerated]
	private void set_KeepAudioPlayingOnFocusLoss(bool value) { }

	[CompilerGenerated]
	private void set_KeyMarker3DInHudSettings(bool value) { }

	[CompilerGenerated]
	private void set_Locale(LocaleIdentifier value) { }

	[CompilerGenerated]
	private void set_MasterVolume(float value) { }

	[CompilerGenerated]
	private void set_RadioVolume(float value) { }

	[CompilerGenerated]
	private void set_Sensitivity(float value) { }

	[CompilerGenerated]
	private void set_SensitivityAim(float value) { }

	[CompilerGenerated]
	private void set_SoundIndications(bool value) { }

	[CompilerGenerated]
	private void set_SoundLocale(IdentifiedProperty<SoundLocalizationDescription> value) { }

	[CompilerGenerated]
	private void set_SoundOutputDevice(string value) { }

	[CompilerGenerated]
	private void set_StreamerBlockBattleMap(bool value) { }

	[CompilerGenerated]
	private void set_StreamerBlockClan(bool value) { }

	[CompilerGenerated]
	private void set_StreamerBlockLandOwnership(bool value) { }

	[CompilerGenerated]
	private void set_StreamerBlockRealmMap(bool value) { }

	[CompilerGenerated]
	private void set_StreamerBlockSwitchRealm(bool value) { }

	[CompilerGenerated]
	private void set_StreamerMode(bool value) { }

	[CompilerGenerated]
	private void set_StreamerSoftware(StreamerSoftware value) { }

	[CompilerGenerated]
	private void set_StreamerSoftwareIp(string value) { }

	[CompilerGenerated]
	private void set_StreamerSoftwarePort(string value) { }

	[CompilerGenerated]
	private void set_StreamerSoftwareSourceName(string value) { }

	[CompilerGenerated]
	private void set_UseAutoRepeat(bool value) { }

	[CompilerGenerated]
	private void set_VehicleAimPointEnabled(bool value) { }

	[CompilerGenerated]
	private void set_VoicesVolume(float value) { }

}

