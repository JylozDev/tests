namespace Game.Global;

public class GlobalModel
{
	[CompilerGenerated]
	private readonly UserTimeModel <UserTimeModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly UserTimeModel <RegionUserTimeModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <UserIsRequesting>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly EndGameModel <EndGameModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly DeviceModel <DeviceModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly CursorLockModel <CursorLockModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly GlobalNotificationModel <GlobalNotificationModel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly PersonalNotificationModel <PersonalNotificationModel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly PlotAlarmNotificationModel <PlotAlarmNotificationModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly SensitivityModel <SensitivityModel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly InBattleSettingsModel <InBattleSettingsModel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly KeyboardMouseControlsSettingsModel <KeyboardMouseControlsSettingsModel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly GlobalUISoundModel <UISoundModel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ModalDialogModel <ModalDialogModel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly PublicIdModel <PublicIdModel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly RenameModel <RenameModel>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <RenameCooldownEndTs>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly FactoriesModel <FactoriesModel>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly ScreensModel <ScreensModel>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly SpaceSoundModel <SpaceSoundModel>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly UserRegionModel <UserRegionModel>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly RegionUserRealmModel <RealmModel>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly RegionUserSettlementModel <SettlementModel>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly PartyModel <PartyModel>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly ClanModel <ClanModel>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly RealmBattleStateModel <RealmBattleStateModel>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly ICoinsReadonlyModel <CoinsModel>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly CoinsAccessModel <CoinsAccessModel>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly ICoinsReadonlyModel <CryptoCoinsModel>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly ICustomizationVersionModel <RegionUserCustomizationVersionModel>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly RegionUserBattleRoomModel <BattleRoomModel>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IImprisonmentYearsReadonlyModel <ImprisonmentYearsModel>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly DebtPaidByClientModel <RegionUserDebtPaidModel>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly AchievementsModel <AchievementsModel>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private GameSetting <GameSetting>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private AdvancedGameSettings <AdvancedGameSettings>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private string <SoundLanguage>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly ServerShutdownScreenModel <ServerShutdownTimeScreenModel>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly ProcessingScreenModel <ProcessingScreenModel>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly IDelayedResponsesModel <RegionUserDelayedResponsesModel>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly SideMenuDialogScreenModel <SideMenuDialogScreenModel>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly PopupNotificationDialogModel <PopupNotificationDialogModel>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly PopupNotificationsModel <PopupNotificationsModel>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly SettingsDialogModel <SettingsDialogModel>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly SkinCenterDialogModel <CharacterCustomizationDialogModel>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly CodexDialogModel <CodexDialogModel>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly MailDialogModel <MailDialogModel>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly PartyManagerDialogModel <PartyManagerDialogModel>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly InviteToPartyIntentionModel <InviteToPartyIntentionModel>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly PopupClanDialogModel <PopupClanDialogModel>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly ClanDialogModel <ClanDialogModel>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly ClanSettingsDialogModel <ClanSettingsDialogModel>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly ClanSearchDialogModel <ClanSearchDialogModel>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly ClanRankDialogModel <ClanRankDialogModel>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly ClanInvitePopupModel <ClanInvitePopupModel>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly PoliceReinforcementInvitePopupModel <PoliceReinforcementInvitePopupModel>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly ClanBattleEnterDialogModel <ClanBattleEnterDialogModel>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly SkinCenterDialogModel <SkinCenterDialogModel>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly SkinCenterModel <RegionUserSkinCenterModel>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly ReputationDialogModel <ReputationDialogModel>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly LandOwnershipDialogModel <LandOwnershipDialogModel>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private readonly TattooUnlockDialogModel <TattooUnlockDialogModel>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private readonly ImprisonmentAwardClaimStateModel <ImprisonmentAwardClaimStateModel>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private readonly GlobalInputHoldModel <InputHoldModel>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private readonly PrimitiveModel<Int64> <UserCreationTs>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private readonly BattlePassPointsModel <BattlePassPoints>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private readonly BattlePassModel <BattlePass>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private readonly BattlePassPremiumDialogModel <BattlePassPremiumDialogModel>k__BackingField; //Field offset: 0x228
	public LoadingModel LoadingModel; //Field offset: 0x230
	[CompilerGenerated]
	private readonly RegionUserNotificationModel <RegionUserNotificationModel>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private readonly RegionUserModel <RegionUserModel>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private readonly ClanBattleAppointmentNotificationsModel <ClanBattleAppointmentNotificationsModel>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private readonly SettlementOwnersModel <SettlementOwnersModel>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private readonly RealmInfoModel <RealmInfoModel>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private readonly IRealmInfoSourceModel <RealmInfoSourceModel>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private readonly ReceivedRequestsModel <ReceivedRequestsModel>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private readonly IntroCinematicModel <IntroCinematicModel>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private readonly DisconnectInfoModel <DisconnectInfoModel>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private readonly SkinsCheatStateModel <SkinsCheatStateModel>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private readonly PlayerPrefsModel <PlayerPrefsModel>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	private readonly GlobalPlayerRoleModel <GlobalPlayerRoleModel>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private readonly ConfiscationModel <ConfiscationModel>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private readonly ChatsModel <ChatsModel>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private readonly ChatRestrictionModel <ChatRestrictionModel>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private readonly ChatDialogModel <ChatDialogModel>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private readonly SocialModel <SocialModel>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	private readonly BlackListModel <BlackListModel>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private readonly BadWordsFilterModel <BadWordsFilterModel>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private readonly ChatSpamRules <ChatSpamRules>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private readonly BlackListDialogModel <BlackListDialog>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	private readonly SystemChatMessageSource <SystemChat>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	private readonly SystemChatMessageSource <SystemRulesChat>k__BackingField; //Field offset: 0x2E8
	[CompilerGenerated]
	private readonly SystemChatMessageSource <ClanBattleChat>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	private readonly DataPrivateChatMessageSource <PrivateReceivedChat>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	private readonly ExpiringResourceModel <UserChatCooldown>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private readonly ExpiringResourceModel <RegionUserChatCooldown>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	private readonly ExpiringResourceModel <RealmChatCooldown>k__BackingField; //Field offset: 0x310
	[CompilerGenerated]
	private readonly RegionUserExpiringResourcesModel <RegionUserExpiringResourcesModel>k__BackingField; //Field offset: 0x318
	[CompilerGenerated]
	private readonly RegionsInfoModel <RegionsInfo>k__BackingField; //Field offset: 0x320
	[CompilerGenerated]
	private readonly RegionClusterViewDescriptions <RegionClusterViewDescriptions>k__BackingField; //Field offset: 0x328
	[CompilerGenerated]
	private readonly RealmsInfoModel <RealmsInfo>k__BackingField; //Field offset: 0x330
	[CompilerGenerated]
	private readonly TutorialModel <TutorialModel>k__BackingField; //Field offset: 0x338
	[CompilerGenerated]
	private readonly TutorialFinishDialogModel <TutorialFinishDialogModel>k__BackingField; //Field offset: 0x340
	[CompilerGenerated]
	private readonly ClientCodexModel <ClientCodexModel>k__BackingField; //Field offset: 0x348
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsClanBattleFound>k__BackingField; //Field offset: 0x350
	[CompilerGenerated]
	private readonly TooltipMiniModel <TooltipMiniModel>k__BackingField; //Field offset: 0x358
	[CompilerGenerated]
	private readonly ScopesLoadingModel <ScopesLoadingModel>k__BackingField; //Field offset: 0x360
	[CompilerGenerated]
	private readonly BattlePassContentLoadingModel <BattlePassContentLoadingModel>k__BackingField; //Field offset: 0x368
	[CompilerGenerated]
	private readonly DeviceScreenModel <DeviceScreenModel>k__BackingField; //Field offset: 0x370
	[CompilerGenerated]
	private readonly RegionUserBuySettlementModel <RegionUserBuySettlementModel>k__BackingField; //Field offset: 0x378
	[CompilerGenerated]
	private readonly InputsEnabledModel <InputsEnabledModel>k__BackingField; //Field offset: 0x380
	[CompilerGenerated]
	private readonly ISteamAdapter <SteamAdapter>k__BackingField; //Field offset: 0x388
	[CompilerGenerated]
	private readonly PaymentsModel <PaymentsModel>k__BackingField; //Field offset: 0x390
	[CompilerGenerated]
	private IPaymentsProcessor <PaymentsProcessor>k__BackingField; //Field offset: 0x398
	[CompilerGenerated]
	private readonly EosGlobalModel <EosGlobalModel>k__BackingField; //Field offset: 0x3A0
	[CompilerGenerated]
	private readonly AnalyticsGlobalModel <AnalyticsGlobalModel>k__BackingField; //Field offset: 0x3A8
	[CompilerGenerated]
	private readonly ClientEventsAnalyticsModel <ClientEventsAnalyticsStatusModel>k__BackingField; //Field offset: 0x3B0
	[CompilerGenerated]
	private readonly VoiceChatGlobalModel <VoiceChatGlobalModel>k__BackingField; //Field offset: 0x3B8
	[CompilerGenerated]
	private readonly ReliableNotificationsModel <ReliableNotificationsModel>k__BackingField; //Field offset: 0x3C0
	[CompilerGenerated]
	private readonly UsedTransactionsModel <UsedTransactionsModel>k__BackingField; //Field offset: 0x3C8
	[CompilerGenerated]
	private readonly InventoryRevealModels <InventoryRevealModels>k__BackingField; //Field offset: 0x3D0
	[CompilerGenerated]
	private readonly PresentationModel <PresentationModel>k__BackingField; //Field offset: 0x3D8
	[CompilerGenerated]
	private readonly StreamerModeModel <StreamerModeModel>k__BackingField; //Field offset: 0x3E0
	[CompilerGenerated]
	private readonly InputModel <SuicideInputModel>k__BackingField; //Field offset: 0x3E8
	[CompilerGenerated]
	private readonly InputModel <InstantSurrenderToFedsInputModel>k__BackingField; //Field offset: 0x3F0
	[CompilerGenerated]
	private readonly InputModel <HoldingSurrenderToFedsInputModel>k__BackingField; //Field offset: 0x3F8
	[CompilerGenerated]
	private readonly InputModel <LeaveGameInputModel>k__BackingField; //Field offset: 0x400
	[CompilerGenerated]
	private readonly InputModel <OpenSettingsInputModel>k__BackingField; //Field offset: 0x408
	[CompilerGenerated]
	private readonly InputModel <OpenPartyInputModel>k__BackingField; //Field offset: 0x410
	[CompilerGenerated]
	private readonly InputModel <OpenClanInputModel>k__BackingField; //Field offset: 0x418
	[CompilerGenerated]
	private readonly InputModel <OpenHintsInputModel>k__BackingField; //Field offset: 0x420
	[CompilerGenerated]
	private readonly InputModel <OpenBuffInputModel>k__BackingField; //Field offset: 0x428
	[CompilerGenerated]
	private readonly InputModel <OpenCodexInputModel>k__BackingField; //Field offset: 0x430
	[CompilerGenerated]
	private readonly InputModel <OpenMailInputModel>k__BackingField; //Field offset: 0x438
	[CompilerGenerated]
	private readonly InputModel <OpenSideMenuInputModel>k__BackingField; //Field offset: 0x440
	[CompilerGenerated]
	private readonly InputModel <OpenSkinCenterInputModel>k__BackingField; //Field offset: 0x448
	[CompilerGenerated]
	private readonly InputModel <OpenReputationInputModel>k__BackingField; //Field offset: 0x450
	[CompilerGenerated]
	private readonly InputModel <OpenVendorDialogInputModel>k__BackingField; //Field offset: 0x458
	[CompilerGenerated]
	private readonly InputModel <OpenLandOwnershipInputModel>k__BackingField; //Field offset: 0x460

	public AchievementsModel AchievementsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AdvancedGameSettings AdvancedGameSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public AnalyticsGlobalModel AnalyticsGlobalModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BadWordsFilterModel BadWordsFilterModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePassModel BattlePass
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePassContentLoadingModel BattlePassContentLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePassPointsModel BattlePassPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePassPremiumDialogModel BattlePassPremiumDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionUserBattleRoomModel BattleRoomModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BlackListDialogModel BlackListDialog
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BlackListModel BlackListModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkinCenterDialogModel CharacterCustomizationDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ChatDialogModel ChatDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ChatRestrictionModel ChatRestrictionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ChatsModel ChatsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ChatSpamRules ChatSpamRules
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanBattleAppointmentNotificationsModel ClanBattleAppointmentNotificationsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SystemChatMessageSource ClanBattleChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanBattleEnterDialogModel ClanBattleEnterDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanDialogModel ClanDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanInvitePopupModel ClanInvitePopupModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanModel ClanModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanRankDialogModel ClanRankDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanSearchDialogModel ClanSearchDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanSettingsDialogModel ClanSettingsDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClientCodexModel ClientCodexModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClientEventsAnalyticsModel ClientEventsAnalyticsStatusModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CodexDialogModel CodexDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CoinsAccessModel CoinsAccessModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ICoinsReadonlyModel CoinsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ConfiscationModel ConfiscationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ICoinsReadonlyModel CryptoCoinsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CursorLockModel CursorLockModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DeviceModel DeviceModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DeviceScreenModel DeviceScreenModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DisconnectInfoModel DisconnectInfoModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EndGameModel EndGameModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EosGlobalModel EosGlobalModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public FactoriesModel FactoriesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GameSetting GameSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public GlobalNotificationModel GlobalNotificationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GlobalPlayerRoleModel GlobalPlayerRoleModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel HoldingSurrenderToFedsInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ImprisonmentAwardClaimStateModel ImprisonmentAwardClaimStateModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IImprisonmentYearsReadonlyModel ImprisonmentYearsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InBattleSettingsModel InBattleSettingsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GlobalInputHoldModel InputHoldModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputsEnabledModel InputsEnabledModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel InstantSurrenderToFedsInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IntroCinematicModel IntroCinematicModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryRevealModels InventoryRevealModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InviteToPartyIntentionModel InviteToPartyIntentionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsClanBattleFound
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsNetworkStatusInProcess
	{
		 get { } //Length: 385
	}

	public bool IsSelfSettlementAndSector
	{
		 get { } //Length: 452
	}

	public KeyboardMouseControlsSettingsModel KeyboardMouseControlsSettingsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LandOwnershipDialogModel LandOwnershipDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel LeaveGameInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MailDialogModel MailDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ModalDialogModel ModalDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InputModel OpenBuffInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenClanInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenCodexInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenHintsInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenLandOwnershipInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenMailInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenPartyInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenReputationInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenSettingsInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenSideMenuInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenSkinCenterInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenVendorDialogInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PartyManagerDialogModel PartyManagerDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PartyModel PartyModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PaymentsModel PaymentsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPaymentsProcessor PaymentsProcessor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public PersonalNotificationModel PersonalNotificationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerPrefsModel PlayerPrefsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlotAlarmNotificationModel PlotAlarmNotificationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PoliceReinforcementInvitePopupModel PoliceReinforcementInvitePopupModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PopupClanDialogModel PopupClanDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PopupNotificationDialogModel PopupNotificationDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PopupNotificationsModel PopupNotificationsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PresentationModel PresentationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataPrivateChatMessageSource PrivateReceivedChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ProcessingScreenModel ProcessingScreenModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PublicIdModel PublicIdModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RealmBattleStateModel RealmBattleStateModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel RealmChatCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RealmInfoModel RealmInfoModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IRealmInfoSourceModel RealmInfoSourceModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionUserRealmModel RealmModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RealmsInfoModel RealmsInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReceivedRequestsModel ReceivedRequestsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionClusterViewDescriptions RegionClusterViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionsInfoModel RegionsInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionUserBuySettlementModel RegionUserBuySettlementModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel RegionUserChatCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ICustomizationVersionModel RegionUserCustomizationVersionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DebtPaidByClientModel RegionUserDebtPaidModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDelayedResponsesModel RegionUserDelayedResponsesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionUserExpiringResourcesModel RegionUserExpiringResourcesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionUserModel RegionUserModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionUserNotificationModel RegionUserNotificationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkinCenterModel RegionUserSkinCenterModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UserTimeModel RegionUserTimeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReliableNotificationsModel ReliableNotificationsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> RenameCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RenameModel RenameModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReputationDialogModel ReputationDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ScopesLoadingModel ScopesLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ScreensModel ScreensModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SensitivityModel SensitivityModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ServerShutdownScreenModel ServerShutdownTimeScreenModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SettingsDialogModel SettingsDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionUserSettlementModel SettlementModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SettlementOwnersModel SettlementOwnersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SideMenuDialogScreenModel SideMenuDialogScreenModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkinCenterDialogModel SkinCenterDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkinsCheatStateModel SkinsCheatStateModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SocialModel SocialModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string SoundLanguage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public SpaceSoundModel SpaceSoundModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ISteamAdapter SteamAdapter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public StreamerModeModel StreamerModeModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel SuicideInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SystemChatMessageSource SystemChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SystemChatMessageSource SystemRulesChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TattooUnlockDialogModel TattooUnlockDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TooltipMiniModel TooltipMiniModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TutorialFinishDialogModel TutorialFinishDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TutorialModel TutorialModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GlobalUISoundModel UISoundModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UsedTransactionsModel UsedTransactionsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel UserChatCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PrimitiveModel<Int64> UserCreationTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> UserIsRequesting
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UserRegionModel UserRegionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UserTimeModel UserTimeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VoiceChatGlobalModel VoiceChatGlobalModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GlobalModel(UserClientData userData, RegionUserClientData regionUserData, RealmInfoModel realmInfoModel, IRealmInfoSourceModel realmInfoSourceModel, RegionUserBattleRoomModel battleRoomModel, UserTimeModel userTimeModel, UserTimeModel regionUserTimeModel, InitedModel regionUserInitedModel, EndGameModel endGameModel, BuiltInScreenContent builtInScreenContent, DeviceModel deviceModel, CursorLockModel cursorLockModel, InputActions inputActions, ISteamAdapter steamAdapter, EosGlobalModel eosGlobalModel, LoadingModel loadingModel, AnalyticsGlobalModel analyticsGlobalModel, IReadOnlyDictionary<String, IReadOnlyList`1<String>> regionUrls) { }

	[CompilerGenerated]
	public AchievementsModel get_AchievementsModel() { }

	[CompilerGenerated]
	public AdvancedGameSettings get_AdvancedGameSettings() { }

	[CompilerGenerated]
	public AnalyticsGlobalModel get_AnalyticsGlobalModel() { }

	[CompilerGenerated]
	public BadWordsFilterModel get_BadWordsFilterModel() { }

	[CompilerGenerated]
	public BattlePassModel get_BattlePass() { }

	[CompilerGenerated]
	public BattlePassContentLoadingModel get_BattlePassContentLoadingModel() { }

	[CompilerGenerated]
	public BattlePassPointsModel get_BattlePassPoints() { }

	[CompilerGenerated]
	public BattlePassPremiumDialogModel get_BattlePassPremiumDialogModel() { }

	[CompilerGenerated]
	public RegionUserBattleRoomModel get_BattleRoomModel() { }

	[CompilerGenerated]
	public BlackListDialogModel get_BlackListDialog() { }

	[CompilerGenerated]
	public BlackListModel get_BlackListModel() { }

	[CompilerGenerated]
	public SkinCenterDialogModel get_CharacterCustomizationDialogModel() { }

	[CompilerGenerated]
	public ChatDialogModel get_ChatDialogModel() { }

	[CompilerGenerated]
	public ChatRestrictionModel get_ChatRestrictionModel() { }

	[CompilerGenerated]
	public ChatsModel get_ChatsModel() { }

	[CompilerGenerated]
	public ChatSpamRules get_ChatSpamRules() { }

	[CompilerGenerated]
	public ClanBattleAppointmentNotificationsModel get_ClanBattleAppointmentNotificationsModel() { }

	[CompilerGenerated]
	public SystemChatMessageSource get_ClanBattleChat() { }

	[CompilerGenerated]
	public ClanBattleEnterDialogModel get_ClanBattleEnterDialogModel() { }

	[CompilerGenerated]
	public ClanDialogModel get_ClanDialogModel() { }

	[CompilerGenerated]
	public ClanInvitePopupModel get_ClanInvitePopupModel() { }

	[CompilerGenerated]
	public ClanModel get_ClanModel() { }

	[CompilerGenerated]
	public ClanRankDialogModel get_ClanRankDialogModel() { }

	[CompilerGenerated]
	public ClanSearchDialogModel get_ClanSearchDialogModel() { }

	[CompilerGenerated]
	public ClanSettingsDialogModel get_ClanSettingsDialogModel() { }

	[CompilerGenerated]
	public ClientCodexModel get_ClientCodexModel() { }

	[CompilerGenerated]
	public ClientEventsAnalyticsModel get_ClientEventsAnalyticsStatusModel() { }

	[CompilerGenerated]
	public CodexDialogModel get_CodexDialogModel() { }

	[CompilerGenerated]
	public CoinsAccessModel get_CoinsAccessModel() { }

	[CompilerGenerated]
	public ICoinsReadonlyModel get_CoinsModel() { }

	[CompilerGenerated]
	public ConfiscationModel get_ConfiscationModel() { }

	[CompilerGenerated]
	public ICoinsReadonlyModel get_CryptoCoinsModel() { }

	[CompilerGenerated]
	public CursorLockModel get_CursorLockModel() { }

	[CompilerGenerated]
	public DeviceModel get_DeviceModel() { }

	[CompilerGenerated]
	public DeviceScreenModel get_DeviceScreenModel() { }

	[CompilerGenerated]
	public DisconnectInfoModel get_DisconnectInfoModel() { }

	[CompilerGenerated]
	public EndGameModel get_EndGameModel() { }

	[CompilerGenerated]
	public EosGlobalModel get_EosGlobalModel() { }

	[CompilerGenerated]
	public FactoriesModel get_FactoriesModel() { }

	[CompilerGenerated]
	public GameSetting get_GameSetting() { }

	[CompilerGenerated]
	public GlobalNotificationModel get_GlobalNotificationModel() { }

	[CompilerGenerated]
	public GlobalPlayerRoleModel get_GlobalPlayerRoleModel() { }

	[CompilerGenerated]
	public InputModel get_HoldingSurrenderToFedsInputModel() { }

	[CompilerGenerated]
	public ImprisonmentAwardClaimStateModel get_ImprisonmentAwardClaimStateModel() { }

	[CompilerGenerated]
	public IImprisonmentYearsReadonlyModel get_ImprisonmentYearsModel() { }

	[CompilerGenerated]
	public InBattleSettingsModel get_InBattleSettingsModel() { }

	[CompilerGenerated]
	public GlobalInputHoldModel get_InputHoldModel() { }

	[CompilerGenerated]
	public InputsEnabledModel get_InputsEnabledModel() { }

	[CompilerGenerated]
	public InputModel get_InstantSurrenderToFedsInputModel() { }

	[CompilerGenerated]
	public IntroCinematicModel get_IntroCinematicModel() { }

	[CompilerGenerated]
	public InventoryRevealModels get_InventoryRevealModels() { }

	[CompilerGenerated]
	public InviteToPartyIntentionModel get_InviteToPartyIntentionModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsClanBattleFound() { }

	public bool get_IsNetworkStatusInProcess() { }

	public bool get_IsSelfSettlementAndSector() { }

	[CompilerGenerated]
	public KeyboardMouseControlsSettingsModel get_KeyboardMouseControlsSettingsModel() { }

	[CompilerGenerated]
	public LandOwnershipDialogModel get_LandOwnershipDialogModel() { }

	[CompilerGenerated]
	public InputModel get_LeaveGameInputModel() { }

	[CompilerGenerated]
	public MailDialogModel get_MailDialogModel() { }

	[CompilerGenerated]
	public ModalDialogModel get_ModalDialogModel() { }

	[CompilerGenerated]
	public InputModel get_OpenBuffInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenClanInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenCodexInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenHintsInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenLandOwnershipInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenMailInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenPartyInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenReputationInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenSettingsInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenSideMenuInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenSkinCenterInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenVendorDialogInputModel() { }

	[CompilerGenerated]
	public PartyManagerDialogModel get_PartyManagerDialogModel() { }

	[CompilerGenerated]
	public PartyModel get_PartyModel() { }

	[CompilerGenerated]
	public PaymentsModel get_PaymentsModel() { }

	[CompilerGenerated]
	public IPaymentsProcessor get_PaymentsProcessor() { }

	[CompilerGenerated]
	public PersonalNotificationModel get_PersonalNotificationModel() { }

	[CompilerGenerated]
	public PlayerPrefsModel get_PlayerPrefsModel() { }

	[CompilerGenerated]
	public PlotAlarmNotificationModel get_PlotAlarmNotificationModel() { }

	[CompilerGenerated]
	public PoliceReinforcementInvitePopupModel get_PoliceReinforcementInvitePopupModel() { }

	[CompilerGenerated]
	public PopupClanDialogModel get_PopupClanDialogModel() { }

	[CompilerGenerated]
	public PopupNotificationDialogModel get_PopupNotificationDialogModel() { }

	[CompilerGenerated]
	public PopupNotificationsModel get_PopupNotificationsModel() { }

	[CompilerGenerated]
	public PresentationModel get_PresentationModel() { }

	[CompilerGenerated]
	public DataPrivateChatMessageSource get_PrivateReceivedChat() { }

	[CompilerGenerated]
	public ProcessingScreenModel get_ProcessingScreenModel() { }

	[CompilerGenerated]
	public PublicIdModel get_PublicIdModel() { }

	[CompilerGenerated]
	public RealmBattleStateModel get_RealmBattleStateModel() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_RealmChatCooldown() { }

	[CompilerGenerated]
	public RealmInfoModel get_RealmInfoModel() { }

	[CompilerGenerated]
	public IRealmInfoSourceModel get_RealmInfoSourceModel() { }

	[CompilerGenerated]
	public RegionUserRealmModel get_RealmModel() { }

	[CompilerGenerated]
	public RealmsInfoModel get_RealmsInfo() { }

	[CompilerGenerated]
	public ReceivedRequestsModel get_ReceivedRequestsModel() { }

	[CompilerGenerated]
	public RegionClusterViewDescriptions get_RegionClusterViewDescriptions() { }

	[CompilerGenerated]
	public RegionsInfoModel get_RegionsInfo() { }

	[CompilerGenerated]
	public RegionUserBuySettlementModel get_RegionUserBuySettlementModel() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_RegionUserChatCooldown() { }

	[CompilerGenerated]
	public ICustomizationVersionModel get_RegionUserCustomizationVersionModel() { }

	[CompilerGenerated]
	public DebtPaidByClientModel get_RegionUserDebtPaidModel() { }

	[CompilerGenerated]
	public IDelayedResponsesModel get_RegionUserDelayedResponsesModel() { }

	[CompilerGenerated]
	public RegionUserExpiringResourcesModel get_RegionUserExpiringResourcesModel() { }

	[CompilerGenerated]
	public RegionUserModel get_RegionUserModel() { }

	[CompilerGenerated]
	public RegionUserNotificationModel get_RegionUserNotificationModel() { }

	[CompilerGenerated]
	public SkinCenterModel get_RegionUserSkinCenterModel() { }

	[CompilerGenerated]
	public UserTimeModel get_RegionUserTimeModel() { }

	[CompilerGenerated]
	public ReliableNotificationsModel get_ReliableNotificationsModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_RenameCooldownEndTs() { }

	[CompilerGenerated]
	public RenameModel get_RenameModel() { }

	[CompilerGenerated]
	public ReputationDialogModel get_ReputationDialogModel() { }

	[CompilerGenerated]
	public ScopesLoadingModel get_ScopesLoadingModel() { }

	[CompilerGenerated]
	public ScreensModel get_ScreensModel() { }

	[CompilerGenerated]
	public SensitivityModel get_SensitivityModel() { }

	[CompilerGenerated]
	public ServerShutdownScreenModel get_ServerShutdownTimeScreenModel() { }

	[CompilerGenerated]
	public SettingsDialogModel get_SettingsDialogModel() { }

	[CompilerGenerated]
	public RegionUserSettlementModel get_SettlementModel() { }

	[CompilerGenerated]
	public SettlementOwnersModel get_SettlementOwnersModel() { }

	[CompilerGenerated]
	public SideMenuDialogScreenModel get_SideMenuDialogScreenModel() { }

	[CompilerGenerated]
	public SkinCenterDialogModel get_SkinCenterDialogModel() { }

	[CompilerGenerated]
	public SkinsCheatStateModel get_SkinsCheatStateModel() { }

	[CompilerGenerated]
	public SocialModel get_SocialModel() { }

	[CompilerGenerated]
	public string get_SoundLanguage() { }

	[CompilerGenerated]
	public SpaceSoundModel get_SpaceSoundModel() { }

	[CompilerGenerated]
	public ISteamAdapter get_SteamAdapter() { }

	[CompilerGenerated]
	public StreamerModeModel get_StreamerModeModel() { }

	[CompilerGenerated]
	public InputModel get_SuicideInputModel() { }

	[CompilerGenerated]
	public SystemChatMessageSource get_SystemChat() { }

	[CompilerGenerated]
	public SystemChatMessageSource get_SystemRulesChat() { }

	[CompilerGenerated]
	public TattooUnlockDialogModel get_TattooUnlockDialogModel() { }

	[CompilerGenerated]
	public TooltipMiniModel get_TooltipMiniModel() { }

	[CompilerGenerated]
	public TutorialFinishDialogModel get_TutorialFinishDialogModel() { }

	[CompilerGenerated]
	public TutorialModel get_TutorialModel() { }

	[CompilerGenerated]
	public GlobalUISoundModel get_UISoundModel() { }

	[CompilerGenerated]
	public UsedTransactionsModel get_UsedTransactionsModel() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_UserChatCooldown() { }

	[CompilerGenerated]
	public PrimitiveModel<Int64> get_UserCreationTs() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_UserIsRequesting() { }

	[CompilerGenerated]
	public UserRegionModel get_UserRegionModel() { }

	[CompilerGenerated]
	public UserTimeModel get_UserTimeModel() { }

	[CompilerGenerated]
	public VoiceChatGlobalModel get_VoiceChatGlobalModel() { }

	[CompilerGenerated]
	public void set_AdvancedGameSettings(AdvancedGameSettings value) { }

	[CompilerGenerated]
	public void set_GameSetting(GameSetting value) { }

	[CompilerGenerated]
	public void set_PaymentsProcessor(IPaymentsProcessor value) { }

	[CompilerGenerated]
	public void set_SoundLanguage(string value) { }

}

