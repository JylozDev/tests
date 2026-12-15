namespace Game.Common;

public class GlobalScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	public KeyboardMouseGlobalScreenContent KeyboardMouse; //Field offset: 0x18
	public TouchGlobalScreenContent Touch; //Field offset: 0x20
	[SerializeField]
	private AssetReference _skinCenterScene; //Field offset: 0x28
	[SerializeField]
	private AssetReference _reputationScene; //Field offset: 0x30
	[SerializeField]
	private AssetReferenceT<UniversalRenderPipelineAsset> _standaloneUrpSettings; //Field offset: 0x38
	[SerializeField]
	private AssetReferenceT<UniversalRenderPipelineAsset> _mobileUrpSettings; //Field offset: 0x40
	[SerializeField]
	private AssetReference _settingsDialogView; //Field offset: 0x48
	[SerializeField]
	private AssetReference _soundEmitterView; //Field offset: 0x50
	[SerializeField]
	private AssetReference _clanCellEmblemView; //Field offset: 0x58
	[SerializeField]
	private Bank _global; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private RTPC <MasterSound>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private RTPC <GameMusicRtpc>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private RTPC <RadioRtpc>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private RTPC <VoicesRtpc>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private RTPC <EffectsRtpc>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private RTPC <BattleVoiceChatVolume>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private GlobalLocalizationKeys <LocalizationKeys>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private PrisonViewDescription <PrisonViewDescription>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private TattooUnlockInfoViewDescriptions <TattooUnlockInfoViewDescriptions>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private TattooViewDescriptions <TattooDescriptions>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private GlobalNotificationDescription <GlobalNotificationDescription>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private GlobalUISoundsViewDescription <SoundsDescription>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private UISoundEnumViewDescriptions <UISoundEnumViewDescriptions>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemViewDescriptions <InventoryItemViewDescriptions>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemTypeViewDescriptions <InventoryItemTypeViewDescriptions>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private SectorsViewDescription <SectorsViewDescription>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private LocationNameViewDescriptions <LocationNameViewDescriptions>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private ClanEnterTypeViewDescriptions <ClanEnterTypeViewDescriptions>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private ClanEmblemViewDescriptions <ClanEmblemViewDescriptions>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private ClanLanguageViewDescriptions <ClanLanguageViewDescriptions>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private ClanRankViewDescriptions <ClanRankViewDescriptions>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private ClanLogTypeViewDescriptions <ClanLogTypeViewDescriptions>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private MailViewDescriptions <MailViewDescriptions>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private BattlePassViewDescriptions <BattlePassViewDescriptions>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private BattlePassRandomItemViewDescriptions <BattlePassRandomItemViewDescriptions>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private ClanConquestObjectTypeViewDescriptions <ClanConquestObjectTypeViewDescriptions>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[SerializeField]
	private ClanBattleCompetitorsTeamsSizeViewDescriptions <ClanBattleCompetitorsTeamsSizeViewDescriptions>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[SerializeField]
	private TierViewDescriptions <TierViewDescriptions>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	[SerializeField]
	private CarSkinViewDescriptions <CarSkinViewDescriptions>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	[SerializeField]
	private HelicopterSkinViewDescriptions <HelicopterSkinViewDescriptions>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[SerializeField]
	private CharacterTabViewDescriptions <CharacterTabViewDescriptions>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[SerializeField]
	private CharacterColorTabViewDescriptions <CharacterColorTabViewDescriptions>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[SerializeField]
	private CustomizerViewDescription <CustomizerViewDescription>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[SerializeField]
	private CodexViewDescriptions <CodexViewDescriptions>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	[SerializeField]
	private CodexBuffsViewDescriptions <CodexBuffsViewDescriptions>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	[SerializeField]
	private EmotionViewDescriptions <EmotionViewDescriptions>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[SerializeField]
	private EmotionSlotViewDescriptions <EmotionSlotViewDescriptions>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	[SerializeField]
	private WeaponBaseViewDescriptions <WeaponBaseViewDescriptions>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	[SerializeField]
	private WeaponSkinViewDescriptions <WeaponSkinViewDescriptions>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterCellSizesViewDescription <KeyboardSkinCenterCellSizesViewDescription>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterCellSizesViewDescription <TouchSkinCenterCellSizesViewDescription>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	[SerializeField]
	private CryptoCoinsPackViewDescriptions <CryptoCoinsPackViewDescriptions>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	[SerializeField]
	private SpaceStatesViewDescription <SpaceStatesViewDescription>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	[SerializeField]
	private ClanLogsViewDescription <KeyboardMouseClanLogsViewDescription>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	[SerializeField]
	private ClanLogsViewDescription <TouchClanLogsViewDescription>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	[SerializeField]
	private ConfiscationDescription <ConfiscationDescription>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	[SerializeField]
	private ChatViewDescription <ChatViewDescription>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	[SerializeField]
	private SwitchRealmViewDescription <SwitchRealmViewDescription>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	[SerializeField]
	private RealmTypeViewDescriptions <RealmTypeViewDescriptions>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	[SerializeField]
	private PingViewDescriptions <PingViewDescriptions>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	[SerializeField]
	private TutorialStepViewDescriptions <TutorialViewDescriptions>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	[SerializeField]
	private UserColorViewDescriptions <UserColorViewDescriptions>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	[SerializeField]
	private SpriteAtlasContent <FullSpriteAtlasGroup>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	[SerializeField]
	private SpriteAtlasContent <FullSpriteAtlas4kGroup>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	[SerializeField]
	private SpriteAtlasContent <EmotionsSpriteAtlasGroup>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	[SerializeField]
	private BuffViewDescriptions <BuffViewDescriptions>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	[SerializeField]
	private VoiceChatViewDescription <VoiceChatViewDescription>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	[SerializeField]
	private ReportReasonViewDescriptions <ReportReasonViewDescriptions>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	[SerializeField]
	private InputValidatorAssets <InputValidators>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	[SerializeField]
	private NumberSuffixViewDescriptions <NumberSuffixViewDescriptions>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterShopPacksViewDescriptions <SkinCenterShopPacksViewDescriptions>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterCryptoCoinsViewDescriptions <SkinCenterCryptoCoinsViewDescriptions>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	[SerializeField]
	private AchievementViewDescriptions <AchievementViewDescriptions>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	[SerializeField]
	private ShaderWarmupViewDescriptions <ShaderWarmupViewDescriptions>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	[SerializeField]
	private FeatureTogglesScriptableObject <FeatureTogglesScriptableObject>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	[SerializeField]
	private CommunityReferenceDescription <CommunityReferenceDescription>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private SceneContent<SkinCenterSceneView> <SkinCenterScene>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private SceneContent<ReputationSceneView> <ReputationScene>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private INotInstantiateContent<UniversalRenderPipelineAsset> <StandaloneUrpSettings>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	private INotInstantiateContent<UniversalRenderPipelineAsset> <MobileUrpSettings>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private LoadedComponentContent<TouchSettingsDialogView> <TouchSettingsDialogView>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private PooledLoadedComponentContent<SoundEmitterView> <SoundEmitterView>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private PooledLoadedComponentContent<ClanCellEmblemView> <ClanCellEmblemView>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private SoundBankContent <Global>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private SoundEmitter <SoundEmitter>k__BackingField; //Field offset: 0x2B8

	public private AchievementViewDescriptions AchievementViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BattlePassRandomItemViewDescriptions BattlePassRandomItemViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BattlePassViewDescriptions BattlePassViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC BattleVoiceChatVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BuffViewDescriptions BuffViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CarSkinViewDescriptions CarSkinViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CharacterColorTabViewDescriptions CharacterColorTabViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CharacterTabViewDescriptions CharacterTabViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ChatViewDescription ChatViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanBattleCompetitorsTeamsSizeViewDescriptions ClanBattleCompetitorsTeamsSizeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ClanCellEmblemView> ClanCellEmblemView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanConquestObjectTypeViewDescriptions ClanConquestObjectTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanEmblemViewDescriptions ClanEmblemViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanEnterTypeViewDescriptions ClanEnterTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanLanguageViewDescriptions ClanLanguageViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanLogTypeViewDescriptions ClanLogTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanRankViewDescriptions ClanRankViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CodexBuffsViewDescriptions CodexBuffsViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CodexViewDescriptions CodexViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CommunityReferenceDescription CommunityReferenceDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ConfiscationDescription ConfiscationDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CryptoCoinsPackViewDescriptions CryptoCoinsPackViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CustomizerViewDescription CustomizerViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC EffectsRtpc
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EmotionSlotViewDescriptions EmotionSlotViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SpriteAtlasContent EmotionsSpriteAtlasGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EmotionViewDescriptions EmotionViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private FeatureTogglesScriptableObject FeatureTogglesScriptableObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SpriteAtlasContent FullSpriteAtlas4kGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SpriteAtlasContent FullSpriteAtlasGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC GameMusicRtpc
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SoundBankContent Global
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GlobalNotificationDescription GlobalNotificationDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private HelicopterSkinViewDescriptions HelicopterSkinViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private InputValidatorAssets InputValidators
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private InventoryItemTypeViewDescriptions InventoryItemTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private InventoryItemViewDescriptions InventoryItemViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanLogsViewDescription KeyboardMouseClanLogsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterCellSizesViewDescription KeyboardSkinCenterCellSizesViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GlobalLocalizationKeys LocalizationKeys
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocationNameViewDescriptions LocationNameViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private MailViewDescriptions MailViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC MasterSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private INotInstantiateContent<UniversalRenderPipelineAsset> MobileUrpSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private NumberSuffixViewDescriptions NumberSuffixViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PingViewDescriptions PingViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PrisonViewDescription PrisonViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC RadioRtpc
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RealmTypeViewDescriptions RealmTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ReportReasonViewDescriptions ReportReasonViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SceneContent<ReputationSceneView> ReputationScene
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SectorsViewDescription SectorsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ShaderWarmupViewDescriptions ShaderWarmupViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterCryptoCoinsViewDescriptions SkinCenterCryptoCoinsViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SceneContent<SkinCenterSceneView> SkinCenterScene
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterShopPacksViewDescriptions SkinCenterShopPacksViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SoundEmitter SoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SoundEmitterView> SoundEmitterView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GlobalUISoundsViewDescription SoundsDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SpaceStatesViewDescription SpaceStatesViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private INotInstantiateContent<UniversalRenderPipelineAsset> StandaloneUrpSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SwitchRealmViewDescription SwitchRealmViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TattooViewDescriptions TattooDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TattooUnlockInfoViewDescriptions TattooUnlockInfoViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TierViewDescriptions TierViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanLogsViewDescription TouchClanLogsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LoadedComponentContent<TouchSettingsDialogView> TouchSettingsDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterCellSizesViewDescription TouchSkinCenterCellSizesViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TutorialStepViewDescriptions TutorialViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private UISoundEnumViewDescriptions UISoundEnumViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private UserColorViewDescriptions UserColorViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private VoiceChatViewDescription VoiceChatViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC VoicesRtpc
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private WeaponBaseViewDescriptions WeaponBaseViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private WeaponSkinViewDescriptions WeaponSkinViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public GlobalScreenContent() { }

	[CompilerGenerated]
	public AchievementViewDescriptions get_AchievementViewDescriptions() { }

	[CompilerGenerated]
	public BattlePassRandomItemViewDescriptions get_BattlePassRandomItemViewDescriptions() { }

	[CompilerGenerated]
	public BattlePassViewDescriptions get_BattlePassViewDescriptions() { }

	[CompilerGenerated]
	public RTPC get_BattleVoiceChatVolume() { }

	[CompilerGenerated]
	public BuffViewDescriptions get_BuffViewDescriptions() { }

	[CompilerGenerated]
	public CarSkinViewDescriptions get_CarSkinViewDescriptions() { }

	[CompilerGenerated]
	public CharacterColorTabViewDescriptions get_CharacterColorTabViewDescriptions() { }

	[CompilerGenerated]
	public CharacterTabViewDescriptions get_CharacterTabViewDescriptions() { }

	[CompilerGenerated]
	public ChatViewDescription get_ChatViewDescription() { }

	[CompilerGenerated]
	public ClanBattleCompetitorsTeamsSizeViewDescriptions get_ClanBattleCompetitorsTeamsSizeViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ClanCellEmblemView> get_ClanCellEmblemView() { }

	[CompilerGenerated]
	public ClanConquestObjectTypeViewDescriptions get_ClanConquestObjectTypeViewDescriptions() { }

	[CompilerGenerated]
	public ClanEmblemViewDescriptions get_ClanEmblemViewDescriptions() { }

	[CompilerGenerated]
	public ClanEnterTypeViewDescriptions get_ClanEnterTypeViewDescriptions() { }

	[CompilerGenerated]
	public ClanLanguageViewDescriptions get_ClanLanguageViewDescriptions() { }

	[CompilerGenerated]
	public ClanLogTypeViewDescriptions get_ClanLogTypeViewDescriptions() { }

	[CompilerGenerated]
	public ClanRankViewDescriptions get_ClanRankViewDescriptions() { }

	[CompilerGenerated]
	public CodexBuffsViewDescriptions get_CodexBuffsViewDescriptions() { }

	[CompilerGenerated]
	public CodexViewDescriptions get_CodexViewDescriptions() { }

	[CompilerGenerated]
	public CommunityReferenceDescription get_CommunityReferenceDescription() { }

	[CompilerGenerated]
	public ConfiscationDescription get_ConfiscationDescription() { }

	[CompilerGenerated]
	public CryptoCoinsPackViewDescriptions get_CryptoCoinsPackViewDescriptions() { }

	[CompilerGenerated]
	public CustomizerViewDescription get_CustomizerViewDescription() { }

	[CompilerGenerated]
	public RTPC get_EffectsRtpc() { }

	[CompilerGenerated]
	public EmotionSlotViewDescriptions get_EmotionSlotViewDescriptions() { }

	[CompilerGenerated]
	public SpriteAtlasContent get_EmotionsSpriteAtlasGroup() { }

	[CompilerGenerated]
	public EmotionViewDescriptions get_EmotionViewDescriptions() { }

	[CompilerGenerated]
	public FeatureTogglesScriptableObject get_FeatureTogglesScriptableObject() { }

	[CompilerGenerated]
	public SpriteAtlasContent get_FullSpriteAtlas4kGroup() { }

	[CompilerGenerated]
	public SpriteAtlasContent get_FullSpriteAtlasGroup() { }

	[CompilerGenerated]
	public RTPC get_GameMusicRtpc() { }

	[CompilerGenerated]
	public SoundBankContent get_Global() { }

	[CompilerGenerated]
	public GlobalNotificationDescription get_GlobalNotificationDescription() { }

	[CompilerGenerated]
	public HelicopterSkinViewDescriptions get_HelicopterSkinViewDescriptions() { }

	[CompilerGenerated]
	public InputValidatorAssets get_InputValidators() { }

	[CompilerGenerated]
	public InventoryItemTypeViewDescriptions get_InventoryItemTypeViewDescriptions() { }

	[CompilerGenerated]
	public InventoryItemViewDescriptions get_InventoryItemViewDescriptions() { }

	[CompilerGenerated]
	public ClanLogsViewDescription get_KeyboardMouseClanLogsViewDescription() { }

	[CompilerGenerated]
	public SkinCenterCellSizesViewDescription get_KeyboardSkinCenterCellSizesViewDescription() { }

	[CompilerGenerated]
	public GlobalLocalizationKeys get_LocalizationKeys() { }

	[CompilerGenerated]
	public LocationNameViewDescriptions get_LocationNameViewDescriptions() { }

	[CompilerGenerated]
	public MailViewDescriptions get_MailViewDescriptions() { }

	[CompilerGenerated]
	public RTPC get_MasterSound() { }

	[CompilerGenerated]
	public INotInstantiateContent<UniversalRenderPipelineAsset> get_MobileUrpSettings() { }

	[CompilerGenerated]
	public NumberSuffixViewDescriptions get_NumberSuffixViewDescriptions() { }

	[CompilerGenerated]
	public PingViewDescriptions get_PingViewDescriptions() { }

	[CompilerGenerated]
	public PrisonViewDescription get_PrisonViewDescription() { }

	[CompilerGenerated]
	public RTPC get_RadioRtpc() { }

	[CompilerGenerated]
	public RealmTypeViewDescriptions get_RealmTypeViewDescriptions() { }

	[CompilerGenerated]
	public ReportReasonViewDescriptions get_ReportReasonViewDescriptions() { }

	[CompilerGenerated]
	public SceneContent<ReputationSceneView> get_ReputationScene() { }

	[CompilerGenerated]
	public SectorsViewDescription get_SectorsViewDescription() { }

	[CompilerGenerated]
	public ShaderWarmupViewDescriptions get_ShaderWarmupViewDescriptions() { }

	[CompilerGenerated]
	public SkinCenterCryptoCoinsViewDescriptions get_SkinCenterCryptoCoinsViewDescriptions() { }

	[CompilerGenerated]
	public SceneContent<SkinCenterSceneView> get_SkinCenterScene() { }

	[CompilerGenerated]
	public SkinCenterShopPacksViewDescriptions get_SkinCenterShopPacksViewDescriptions() { }

	[CompilerGenerated]
	public SoundEmitter get_SoundEmitter() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SoundEmitterView> get_SoundEmitterView() { }

	[CompilerGenerated]
	public GlobalUISoundsViewDescription get_SoundsDescription() { }

	[CompilerGenerated]
	public SpaceStatesViewDescription get_SpaceStatesViewDescription() { }

	[CompilerGenerated]
	public INotInstantiateContent<UniversalRenderPipelineAsset> get_StandaloneUrpSettings() { }

	[CompilerGenerated]
	public SwitchRealmViewDescription get_SwitchRealmViewDescription() { }

	[CompilerGenerated]
	public TattooViewDescriptions get_TattooDescriptions() { }

	[CompilerGenerated]
	public TattooUnlockInfoViewDescriptions get_TattooUnlockInfoViewDescriptions() { }

	[CompilerGenerated]
	public TierViewDescriptions get_TierViewDescriptions() { }

	[CompilerGenerated]
	public ClanLogsViewDescription get_TouchClanLogsViewDescription() { }

	[CompilerGenerated]
	public LoadedComponentContent<TouchSettingsDialogView> get_TouchSettingsDialogView() { }

	[CompilerGenerated]
	public SkinCenterCellSizesViewDescription get_TouchSkinCenterCellSizesViewDescription() { }

	[CompilerGenerated]
	public TutorialStepViewDescriptions get_TutorialViewDescriptions() { }

	[CompilerGenerated]
	public UISoundEnumViewDescriptions get_UISoundEnumViewDescriptions() { }

	[CompilerGenerated]
	public UserColorViewDescriptions get_UserColorViewDescriptions() { }

	[CompilerGenerated]
	public VoiceChatViewDescription get_VoiceChatViewDescription() { }

	[CompilerGenerated]
	public RTPC get_VoicesRtpc() { }

	[CompilerGenerated]
	public WeaponBaseViewDescriptions get_WeaponBaseViewDescriptions() { }

	[CompilerGenerated]
	public WeaponSkinViewDescriptions get_WeaponSkinViewDescriptions() { }

	[CompilerGenerated]
	private void set_AchievementViewDescriptions(AchievementViewDescriptions value) { }

	[CompilerGenerated]
	private void set_BattlePassRandomItemViewDescriptions(BattlePassRandomItemViewDescriptions value) { }

	[CompilerGenerated]
	private void set_BattlePassViewDescriptions(BattlePassViewDescriptions value) { }

	[CompilerGenerated]
	private void set_BattleVoiceChatVolume(RTPC value) { }

	[CompilerGenerated]
	private void set_BuffViewDescriptions(BuffViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CarSkinViewDescriptions(CarSkinViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CharacterColorTabViewDescriptions(CharacterColorTabViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CharacterTabViewDescriptions(CharacterTabViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ChatViewDescription(ChatViewDescription value) { }

	[CompilerGenerated]
	private void set_ClanBattleCompetitorsTeamsSizeViewDescriptions(ClanBattleCompetitorsTeamsSizeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ClanCellEmblemView(PooledLoadedComponentContent<ClanCellEmblemView> value) { }

	[CompilerGenerated]
	private void set_ClanConquestObjectTypeViewDescriptions(ClanConquestObjectTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ClanEmblemViewDescriptions(ClanEmblemViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ClanEnterTypeViewDescriptions(ClanEnterTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ClanLanguageViewDescriptions(ClanLanguageViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ClanLogTypeViewDescriptions(ClanLogTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ClanRankViewDescriptions(ClanRankViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CodexBuffsViewDescriptions(CodexBuffsViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CodexViewDescriptions(CodexViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CommunityReferenceDescription(CommunityReferenceDescription value) { }

	[CompilerGenerated]
	private void set_ConfiscationDescription(ConfiscationDescription value) { }

	[CompilerGenerated]
	private void set_CryptoCoinsPackViewDescriptions(CryptoCoinsPackViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CustomizerViewDescription(CustomizerViewDescription value) { }

	[CompilerGenerated]
	private void set_EffectsRtpc(RTPC value) { }

	[CompilerGenerated]
	private void set_EmotionSlotViewDescriptions(EmotionSlotViewDescriptions value) { }

	[CompilerGenerated]
	private void set_EmotionsSpriteAtlasGroup(SpriteAtlasContent value) { }

	[CompilerGenerated]
	private void set_EmotionViewDescriptions(EmotionViewDescriptions value) { }

	[CompilerGenerated]
	private void set_FeatureTogglesScriptableObject(FeatureTogglesScriptableObject value) { }

	[CompilerGenerated]
	private void set_FullSpriteAtlas4kGroup(SpriteAtlasContent value) { }

	[CompilerGenerated]
	private void set_FullSpriteAtlasGroup(SpriteAtlasContent value) { }

	[CompilerGenerated]
	private void set_GameMusicRtpc(RTPC value) { }

	[CompilerGenerated]
	private void set_Global(SoundBankContent value) { }

	[CompilerGenerated]
	private void set_GlobalNotificationDescription(GlobalNotificationDescription value) { }

	[CompilerGenerated]
	private void set_HelicopterSkinViewDescriptions(HelicopterSkinViewDescriptions value) { }

	[CompilerGenerated]
	private void set_InputValidators(InputValidatorAssets value) { }

	[CompilerGenerated]
	private void set_InventoryItemTypeViewDescriptions(InventoryItemTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_InventoryItemViewDescriptions(InventoryItemViewDescriptions value) { }

	[CompilerGenerated]
	private void set_KeyboardMouseClanLogsViewDescription(ClanLogsViewDescription value) { }

	[CompilerGenerated]
	private void set_KeyboardSkinCenterCellSizesViewDescription(SkinCenterCellSizesViewDescription value) { }

	[CompilerGenerated]
	private void set_LocalizationKeys(GlobalLocalizationKeys value) { }

	[CompilerGenerated]
	private void set_LocationNameViewDescriptions(LocationNameViewDescriptions value) { }

	[CompilerGenerated]
	private void set_MailViewDescriptions(MailViewDescriptions value) { }

	[CompilerGenerated]
	private void set_MasterSound(RTPC value) { }

	[CompilerGenerated]
	private void set_MobileUrpSettings(INotInstantiateContent<UniversalRenderPipelineAsset> value) { }

	[CompilerGenerated]
	private void set_NumberSuffixViewDescriptions(NumberSuffixViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PingViewDescriptions(PingViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PrisonViewDescription(PrisonViewDescription value) { }

	[CompilerGenerated]
	private void set_RadioRtpc(RTPC value) { }

	[CompilerGenerated]
	private void set_RealmTypeViewDescriptions(RealmTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ReportReasonViewDescriptions(ReportReasonViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ReputationScene(SceneContent<ReputationSceneView> value) { }

	[CompilerGenerated]
	private void set_SectorsViewDescription(SectorsViewDescription value) { }

	[CompilerGenerated]
	private void set_ShaderWarmupViewDescriptions(ShaderWarmupViewDescriptions value) { }

	[CompilerGenerated]
	private void set_SkinCenterCryptoCoinsViewDescriptions(SkinCenterCryptoCoinsViewDescriptions value) { }

	[CompilerGenerated]
	private void set_SkinCenterScene(SceneContent<SkinCenterSceneView> value) { }

	[CompilerGenerated]
	private void set_SkinCenterShopPacksViewDescriptions(SkinCenterShopPacksViewDescriptions value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(SoundEmitter value) { }

	[CompilerGenerated]
	private void set_SoundEmitterView(PooledLoadedComponentContent<SoundEmitterView> value) { }

	[CompilerGenerated]
	private void set_SoundsDescription(GlobalUISoundsViewDescription value) { }

	[CompilerGenerated]
	private void set_SpaceStatesViewDescription(SpaceStatesViewDescription value) { }

	[CompilerGenerated]
	private void set_StandaloneUrpSettings(INotInstantiateContent<UniversalRenderPipelineAsset> value) { }

	[CompilerGenerated]
	private void set_SwitchRealmViewDescription(SwitchRealmViewDescription value) { }

	[CompilerGenerated]
	private void set_TattooDescriptions(TattooViewDescriptions value) { }

	[CompilerGenerated]
	private void set_TattooUnlockInfoViewDescriptions(TattooUnlockInfoViewDescriptions value) { }

	[CompilerGenerated]
	private void set_TierViewDescriptions(TierViewDescriptions value) { }

	[CompilerGenerated]
	private void set_TouchClanLogsViewDescription(ClanLogsViewDescription value) { }

	[CompilerGenerated]
	private void set_TouchSettingsDialogView(LoadedComponentContent<TouchSettingsDialogView> value) { }

	[CompilerGenerated]
	private void set_TouchSkinCenterCellSizesViewDescription(SkinCenterCellSizesViewDescription value) { }

	[CompilerGenerated]
	private void set_TutorialViewDescriptions(TutorialStepViewDescriptions value) { }

	[CompilerGenerated]
	private void set_UISoundEnumViewDescriptions(UISoundEnumViewDescriptions value) { }

	[CompilerGenerated]
	private void set_UserColorViewDescriptions(UserColorViewDescriptions value) { }

	[CompilerGenerated]
	private void set_VoiceChatViewDescription(VoiceChatViewDescription value) { }

	[CompilerGenerated]
	private void set_VoicesRtpc(RTPC value) { }

	[CompilerGenerated]
	private void set_WeaponBaseViewDescriptions(WeaponBaseViewDescriptions value) { }

	[CompilerGenerated]
	private void set_WeaponSkinViewDescriptions(WeaponSkinViewDescriptions value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

