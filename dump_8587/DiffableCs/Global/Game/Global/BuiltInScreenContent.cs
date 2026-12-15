namespace Game.Global;

public class BuiltInScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private GameObject _serverShutdownNotification; //Field offset: 0x18
	[SerializeField]
	private GameObject _authorizationDialog; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private GameObject <WwiseInitialize>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private Bank _builtInBank; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private ResolutionViewDescription <ResolutionViewDescription>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private GameLoadingStepsViewDescription <GameLoadingStepsViewDescription>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LoadingScreenBackgroundsViewDescription <LoadingScreenBackgroundsViewDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private BuiltInLocalization <Localization>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private SoundLocalizationViewDescription <SoundLocalizationViewDescription>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private ServerShutdownNotificationsViewDescription <ServerShutdownNotificationsViewDescription>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private LoadingScreenTipDescriptions <LoadingScreenTipDescriptions>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private ColorThemeViewDescription <ColorThemeViewDescription>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private SpriteAtlasContent <InBuildSpriteAtlas>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private BanReasonViewDescriptions <BanReasonViewDescriptions>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private RegionClusterViewDescriptions <RegionClusterViewDescriptions>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private SettingsPreset <StandaloneSettingsCollection>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private SettingsPreset <MobileSettingsCollection>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private AdvancedGameSettings <StandaloneAdvancedGameSettings>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private AdvancedGameSettings <MobileAdvancedGameSettings>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private HardwareRequirementsDescription <HardwareRequirements>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private CachedBuiltInContent<ServerShutdownNotificationView> <ServerShutdownNotificationView>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private SoundBankContent <BuiltInSoundBank>k__BackingField; //Field offset: 0xC0

	public private BanReasonViewDescriptions BanReasonViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private SoundBankContent BuiltInSoundBank
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ColorThemeViewDescription ColorThemeViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameLoadingStepsViewDescription GameLoadingStepsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private HardwareRequirementsDescription HardwareRequirements
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SpriteAtlasContent InBuildSpriteAtlas
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadingScreenBackgroundsViewDescription LoadingScreenBackgroundsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadingScreenTipDescriptions LoadingScreenTipDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BuiltInLocalization Localization
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AdvancedGameSettings MobileAdvancedGameSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SettingsPreset MobileSettingsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RegionClusterViewDescriptions RegionClusterViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ResolutionViewDescription ResolutionViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ServerShutdownNotificationsViewDescription ServerShutdownNotificationsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CachedBuiltInContent<ServerShutdownNotificationView> ServerShutdownNotificationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SoundLocalizationViewDescription SoundLocalizationViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AdvancedGameSettings StandaloneAdvancedGameSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SettingsPreset StandaloneSettingsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public GameObject WwiseInitialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public BuiltInScreenContent() { }

	[CompilerGenerated]
	public BanReasonViewDescriptions get_BanReasonViewDescriptions() { }

	[CompilerGenerated]
	public SoundBankContent get_BuiltInSoundBank() { }

	[CompilerGenerated]
	public ColorThemeViewDescription get_ColorThemeViewDescription() { }

	[CompilerGenerated]
	public GameLoadingStepsViewDescription get_GameLoadingStepsViewDescription() { }

	[CompilerGenerated]
	public HardwareRequirementsDescription get_HardwareRequirements() { }

	[CompilerGenerated]
	public SpriteAtlasContent get_InBuildSpriteAtlas() { }

	[CompilerGenerated]
	public LoadingScreenBackgroundsViewDescription get_LoadingScreenBackgroundsViewDescription() { }

	[CompilerGenerated]
	public LoadingScreenTipDescriptions get_LoadingScreenTipDescriptions() { }

	[CompilerGenerated]
	public BuiltInLocalization get_Localization() { }

	[CompilerGenerated]
	public AdvancedGameSettings get_MobileAdvancedGameSettings() { }

	[CompilerGenerated]
	public SettingsPreset get_MobileSettingsCollection() { }

	[CompilerGenerated]
	public RegionClusterViewDescriptions get_RegionClusterViewDescriptions() { }

	[CompilerGenerated]
	public ResolutionViewDescription get_ResolutionViewDescription() { }

	[CompilerGenerated]
	public ServerShutdownNotificationsViewDescription get_ServerShutdownNotificationsViewDescription() { }

	[CompilerGenerated]
	public CachedBuiltInContent<ServerShutdownNotificationView> get_ServerShutdownNotificationView() { }

	[CompilerGenerated]
	public SoundLocalizationViewDescription get_SoundLocalizationViewDescription() { }

	[CompilerGenerated]
	public AdvancedGameSettings get_StandaloneAdvancedGameSettings() { }

	[CompilerGenerated]
	public SettingsPreset get_StandaloneSettingsCollection() { }

	[CompilerGenerated]
	public GameObject get_WwiseInitialize() { }

	public AdvancedGameSettings GetAdvancedGameSettings(DeviceId deviceId) { }

	public SettingsPreset GetSettingsPreset(DeviceId deviceId) { }

	[CompilerGenerated]
	private void set_BanReasonViewDescriptions(BanReasonViewDescriptions value) { }

	[CompilerGenerated]
	private void set_BuiltInSoundBank(SoundBankContent value) { }

	[CompilerGenerated]
	private void set_ColorThemeViewDescription(ColorThemeViewDescription value) { }

	[CompilerGenerated]
	private void set_GameLoadingStepsViewDescription(GameLoadingStepsViewDescription value) { }

	[CompilerGenerated]
	private void set_HardwareRequirements(HardwareRequirementsDescription value) { }

	[CompilerGenerated]
	private void set_InBuildSpriteAtlas(SpriteAtlasContent value) { }

	[CompilerGenerated]
	private void set_LoadingScreenBackgroundsViewDescription(LoadingScreenBackgroundsViewDescription value) { }

	[CompilerGenerated]
	private void set_LoadingScreenTipDescriptions(LoadingScreenTipDescriptions value) { }

	[CompilerGenerated]
	private void set_Localization(BuiltInLocalization value) { }

	[CompilerGenerated]
	private void set_MobileAdvancedGameSettings(AdvancedGameSettings value) { }

	[CompilerGenerated]
	private void set_MobileSettingsCollection(SettingsPreset value) { }

	[CompilerGenerated]
	private void set_RegionClusterViewDescriptions(RegionClusterViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ResolutionViewDescription(ResolutionViewDescription value) { }

	[CompilerGenerated]
	private void set_ServerShutdownNotificationsViewDescription(ServerShutdownNotificationsViewDescription value) { }

	[CompilerGenerated]
	private void set_ServerShutdownNotificationView(CachedBuiltInContent<ServerShutdownNotificationView> value) { }

	[CompilerGenerated]
	private void set_SoundLocalizationViewDescription(SoundLocalizationViewDescription value) { }

	[CompilerGenerated]
	private void set_StandaloneAdvancedGameSettings(AdvancedGameSettings value) { }

	[CompilerGenerated]
	private void set_StandaloneSettingsCollection(SettingsPreset value) { }

	[CompilerGenerated]
	public void set_WwiseInitialize(GameObject value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

