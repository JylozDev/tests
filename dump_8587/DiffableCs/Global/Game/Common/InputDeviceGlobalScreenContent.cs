namespace Game.Common;

public abstract class InputDeviceGlobalScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	protected AssetReference _sideMenu; //Field offset: 0x18
	[SerializeField]
	private AssetReference _popupNotificationDialogView; //Field offset: 0x20
	[SerializeField]
	private AssetReference _policeReinforcementInvitePopupView; //Field offset: 0x28
	[SerializeField]
	private AssetReference _currencyPopupView; //Field offset: 0x30
	[SerializeField]
	private AssetReference _modalCatchyHintView; //Field offset: 0x38
	[SerializeField]
	private AssetReference _currenciesView; //Field offset: 0x40
	[SerializeField]
	private AssetReference _slotTooltipMiniView; //Field offset: 0x48
	[SerializeField]
	private AssetReference _personalNotificationView; //Field offset: 0x50
	[SerializeField]
	private AssetReference _percentBuffNotificationView; //Field offset: 0x58
	[SerializeField]
	private AssetReference _percentBuffView; //Field offset: 0x60
	[SerializeField]
	protected AssetReference _reputationDialogView; //Field offset: 0x68
	[Header("SettingsDialog")]
	[SerializeField]
	protected AssetReference _settingsDialogView; //Field offset: 0x70
	[SerializeField]
	protected AssetReference _settingsSoundTabView; //Field offset: 0x78
	[SerializeField]
	protected AssetReference _settingsControlsTabView; //Field offset: 0x80
	[SerializeField]
	protected AssetReference _settingsSocialTabView; //Field offset: 0x88
	[SerializeField]
	protected AssetReference _settingsOtherTabView; //Field offset: 0x90
	[Header("ModalDialog")]
	[SerializeField]
	private AssetReference _modalDialogView; //Field offset: 0x98
	[SerializeField]
	private AssetReference _modalDialogDescription; //Field offset: 0xA0
	[SerializeField]
	private AssetReference _modalDialogSlider; //Field offset: 0xA8
	[SerializeField]
	private AssetReference _modalDialogSliderInputField; //Field offset: 0xB0
	[SerializeField]
	private AssetReference _modalDialogSliderMinMax; //Field offset: 0xB8
	[SerializeField]
	private AssetReference _modalDialogSliderTime; //Field offset: 0xC0
	[SerializeField]
	private AssetReference _textFieldMoney; //Field offset: 0xC8
	[SerializeField]
	private AssetReference _textField; //Field offset: 0xD0
	[SerializeField]
	private AssetReference _modalIconInfoPanel; //Field offset: 0xD8
	[SerializeField]
	private AssetReference _modalDoubleInfoPanel; //Field offset: 0xE0
	[SerializeField]
	private AssetReference _radioGroupView; //Field offset: 0xE8
	[SerializeField]
	private AssetReference _regionEntryView; //Field offset: 0xF0
	[SerializeField]
	private AssetReference _regionSwitchListView; //Field offset: 0xF8
	[SerializeField]
	private AssetReference _modalRealmSystemRequirementsView; //Field offset: 0x100
	[SerializeField]
	private AssetReference _realmRequirementView; //Field offset: 0x108
	[SerializeField]
	private AssetReference _modalLayoutItemsView; //Field offset: 0x110
	[SerializeField]
	private AssetReference _modalLayoutItemView; //Field offset: 0x118
	[Header("Tooltip")]
	[SerializeField]
	protected AssetReference _itemTooltipView; //Field offset: 0x120
	[Header("Party")]
	[SerializeField]
	protected AssetReference _partyManagerDialogView; //Field offset: 0x128
	[SerializeField]
	protected AssetReference _partyFriendLineView; //Field offset: 0x130
	[SerializeField]
	private AssetReference _partyMemberPanels; //Field offset: 0x138
	[Header("Codex & Tutorial")]
	[SerializeField]
	private AssetReference _personalCodexNotificationView; //Field offset: 0x140
	[SerializeField]
	private AssetReference _codexPageModalHintView; //Field offset: 0x148
	[SerializeField]
	private AssetReference _codexDialogView; //Field offset: 0x150
	[SerializeField]
	private AssetReference _codexPageElementView; //Field offset: 0x158
	[SerializeField]
	private AssetReference _codexBuffsPageElementView; //Field offset: 0x160
	[SerializeField]
	private AssetReference _tutorialFinishDialogView; //Field offset: 0x168
	[Header("LandOwnership")]
	[SerializeField]
	private AssetReference _landOwnershipDialogView; //Field offset: 0x170
	[SerializeField]
	private AssetReference _settlementCardView; //Field offset: 0x178
	[Header("Mail")]
	[SerializeField]
	private AssetReference _mailDialogView; //Field offset: 0x180
	[SerializeField]
	private AssetReference _logDateView; //Field offset: 0x188
	[SerializeField]
	private AssetReference _mailDialogErrorLabelView; //Field offset: 0x190
	[SerializeField]
	private AssetReference _mailDialogItemView; //Field offset: 0x198
	[SerializeField]
	private AssetReference _mailDialogSelectedItemView; //Field offset: 0x1A0
	[SerializeField]
	private AssetReference _mailDialogListItemView; //Field offset: 0x1A8
	[SerializeField]
	private AssetReference _mailDialogMoreItemsView; //Field offset: 0x1B0
	[Header("Clan")]
	[SerializeField]
	protected AssetReference _clanDialogView; //Field offset: 0x1B8
	[SerializeField]
	protected AssetReference _clanSettingsDialogView; //Field offset: 0x1C0
	[SerializeField]
	protected AssetReference _clanSearchDialogView; //Field offset: 0x1C8
	[SerializeField]
	protected AssetReference _clanRankDialogView; //Field offset: 0x1D0
	[SerializeField]
	protected AssetReference _clanInvitePopupView; //Field offset: 0x1D8
	[SerializeField]
	private AssetReference _clanBattleEnterDialogView; //Field offset: 0x1E0
	[SerializeField]
	private AssetReference _clanMemberLineView; //Field offset: 0x1E8
	[SerializeField]
	private AssetReference _clanRequestLineView; //Field offset: 0x1F0
	[SerializeField]
	private AssetReference _clanSearchLineView; //Field offset: 0x1F8
	[SerializeField]
	private AssetReference _clanProtectionLineView; //Field offset: 0x200
	[SerializeField]
	private AssetReference _clanShowdownLineView; //Field offset: 0x208
	[SerializeField]
	private AssetReference _clanBetLineView; //Field offset: 0x210
	[SerializeField]
	private AssetReference _popupClanDialogView; //Field offset: 0x218
	[Header("Reputation")]
	[SerializeField]
	private AssetReference _reputationRewardView; //Field offset: 0x220
	[SerializeField]
	private AssetReference _reputationBigRewardView; //Field offset: 0x228
	[Header("Tattoo")]
	[SerializeField]
	private AssetReference _tattooUnlockDialogView; //Field offset: 0x230
	[Header("Payments")]
	[SerializeField]
	private AssetReference _processingDialogView; //Field offset: 0x238
	[Header("SkinCenter")]
	[SerializeField]
	protected AssetReference _skinCenterDialogView; //Field offset: 0x240
	[SerializeField]
	private AssetReference _skinCenterItemView; //Field offset: 0x248
	[SerializeField]
	private AssetReference _skinCenterColorView; //Field offset: 0x250
	[SerializeField]
	private AssetReference _skinCenterCoinsPackView; //Field offset: 0x258
	[SerializeField]
	private AssetReference _skinCenterShopPackView; //Field offset: 0x260
	[SerializeField]
	private AssetReference _skinCenterSetPackView; //Field offset: 0x268
	[SerializeField]
	private AssetReference _skinCenterPackPreviewItemView; //Field offset: 0x270
	[SerializeField]
	private AssetReference _battlePassRewardView; //Field offset: 0x278
	[SerializeField]
	private AssetReference _battlePassMoreRewardsView; //Field offset: 0x280
	[SerializeField]
	private AssetReference _battlePassRewardsPageView; //Field offset: 0x288
	[SerializeField]
	private AssetReference _battlePassPageIndicatorView; //Field offset: 0x290
	[SerializeField]
	private AssetReference _battlePassPremiumDialogView; //Field offset: 0x298
	[SerializeField]
	private AssetReference _personalShopPackNotificationView; //Field offset: 0x2A0
	[CompilerGenerated]
	private CachedLoadedComponentContent<ModalDialogView> <ModalDialogView>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private CachedLoadedComponentContent<ItemTooltipView> <ItemTooltipView>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private PooledLoadedComponentContent<ModalDescriptionView> <ModalDialogDescription>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	private PooledLoadedComponentContent<SliderView> <ModalDialogSlider>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private PooledLoadedComponentContent<SliderInputFieldView> <ModalDialogSliderInputField>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private PooledLoadedComponentContent<MinMaxSliderView> <ModalMinMaxSlider>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private PooledLoadedComponentContent<TimeSliderView> <ModalSliderTime>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ModalTransferCoinView> <TextFieldMoney>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	private PooledLoadedComponentContent<InputFieldWithErrorView> <TextField>k__BackingField; //Field offset: 0x2E8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ModalIconInfoPanelView> <ModalIconInfoPanel>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	private PooledLoadedComponentContent<ModalDoubleInfoPanelView> <ModalDoubleInfoPanel>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	private PooledLoadedComponentContent<LayoutItemsModalDialogView> <ModalLayoutItemsView>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private PooledLoadedComponentContent<ItemLayoutDialogView> <ModalLayoutItemView>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	private CachedLoadedComponentContent<PopupNotificationDialogView> <PopupNotificationDialogView>k__BackingField; //Field offset: 0x310
	[CompilerGenerated]
	private CachedLoadedComponentContent<PoliceReinforcementInvitePopupView> <PoliceReinforcementInvitePopupView>k__BackingField; //Field offset: 0x318
	[CompilerGenerated]
	private CachedLoadedComponentContent<CodexDialogView> <CodexDialogView>k__BackingField; //Field offset: 0x320
	[CompilerGenerated]
	private PooledLoadedComponentContent<CodexPageElementView> <CodexPageElementView>k__BackingField; //Field offset: 0x328
	[CompilerGenerated]
	private PooledLoadedComponentContent<CodexBuffPageElementView> <CodexBuffPageElementView>k__BackingField; //Field offset: 0x330
	[CompilerGenerated]
	private CachedLoadedComponentContent<TutorialFinishDialogView> <TutorialFinishDialogView>k__BackingField; //Field offset: 0x338
	[CompilerGenerated]
	private CachedLoadedComponentContent<LandOwnershipDialogView> <LandOwnershipDialogView>k__BackingField; //Field offset: 0x340
	[CompilerGenerated]
	private PooledLoadedComponentContent<SettlementCardView> <SettlementCardView>k__BackingField; //Field offset: 0x348
	[CompilerGenerated]
	private CachedLoadedComponentContent<MailDialogView> <MailDialogView>k__BackingField; //Field offset: 0x350
	[CompilerGenerated]
	private PooledLoadedComponentContent<LogDateView> <LogDateView>k__BackingField; //Field offset: 0x358
	[CompilerGenerated]
	private PooledLoadedComponentContent<MailDialogErrorLabelView> <MailDialogErrorLabelView>k__BackingField; //Field offset: 0x360
	[CompilerGenerated]
	private PooledLoadedComponentContent<MailDialogItemView> <MailDialogItemView>k__BackingField; //Field offset: 0x368
	[CompilerGenerated]
	private PooledLoadedComponentContent<MailDialogItemView> <MailDialogSelectedItemView>k__BackingField; //Field offset: 0x370
	[CompilerGenerated]
	private PooledLoadedComponentContent<MailDialogListItemView> <MailDialogListItemView>k__BackingField; //Field offset: 0x378
	[CompilerGenerated]
	private PooledLoadedComponentContent<MailDialogMoreItemsView> <MailDialogMoreItemsView>k__BackingField; //Field offset: 0x380
	[CompilerGenerated]
	private CachedLoadedComponentContent<PopupClanDialogView> <PopupClanDialogView>k__BackingField; //Field offset: 0x388
	[CompilerGenerated]
	private PooledLoadedComponentContent<ClanParticipantLineView> <ClanMemberLineView>k__BackingField; //Field offset: 0x390
	[CompilerGenerated]
	private PooledLoadedComponentContent<ClanRequestLineView> <ClanRequestLineView>k__BackingField; //Field offset: 0x398
	[CompilerGenerated]
	private PooledLoadedComponentContent<ClanSearchLineView> <ClanSearchLineView>k__BackingField; //Field offset: 0x3A0
	[CompilerGenerated]
	private PooledLoadedComponentContent<ClanProtectionLineView> <ClanProtectionLineView>k__BackingField; //Field offset: 0x3A8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ClanShowdownLineView> <ClanShowdownLineView>k__BackingField; //Field offset: 0x3B0
	[CompilerGenerated]
	private PooledLoadedComponentContent<ClanBetLineView> <ClanBetLineView>k__BackingField; //Field offset: 0x3B8
	[CompilerGenerated]
	private CachedLoadedComponentContent<PartyMemberPanelsView> <PartyMemberPanels>k__BackingField; //Field offset: 0x3C0
	[CompilerGenerated]
	private CachedLoadedComponentContent<ClanBattleEnterDialogView> <ClanBattleEnterDialogView>k__BackingField; //Field offset: 0x3C8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ReputationRewardView> <ReputationRewardView>k__BackingField; //Field offset: 0x3D0
	[CompilerGenerated]
	private PooledLoadedComponentContent<ReputationRewardView> <ReputationBigRewardView>k__BackingField; //Field offset: 0x3D8
	[CompilerGenerated]
	private CachedLoadedComponentContent<TattooUnlockDialogView> <TattooUnlockDialogView>k__BackingField; //Field offset: 0x3E0
	[CompilerGenerated]
	private CachedLoadedComponentContent<ProcessingDialogView> <ProcessingDialogView>k__BackingField; //Field offset: 0x3E8
	[CompilerGenerated]
	private PooledLoadedComponentContent<SkinCenterItemView> <SkinCenterItemView>k__BackingField; //Field offset: 0x3F0
	[CompilerGenerated]
	private PooledLoadedComponentContent<SkinCenterColorView> <SkinCenterColorView>k__BackingField; //Field offset: 0x3F8
	[CompilerGenerated]
	private PooledLoadedComponentContent<SkinCenterCoinsPackView> <SkinCenterCoinsPackView>k__BackingField; //Field offset: 0x400
	[CompilerGenerated]
	private PooledLoadedComponentContent<SkinCenterShopPackView> <SkinCenterShopPackView>k__BackingField; //Field offset: 0x408
	[CompilerGenerated]
	private PooledLoadedComponentContent<SkinCenterSetPackView> <SkinCenterSetPackView>k__BackingField; //Field offset: 0x410
	[CompilerGenerated]
	private PooledLoadedComponentContent<SkinCenterPackPreviewItemView> <SkinCenterPackPreviewItemView>k__BackingField; //Field offset: 0x418
	[CompilerGenerated]
	private PooledLoadedComponentContent<BattlePassRewardView> <BattlePassRewardView>k__BackingField; //Field offset: 0x420
	[CompilerGenerated]
	private PooledLoadedComponentContent<BattlePassMoreRewardsView> <BattlePassMoreRewardsView>k__BackingField; //Field offset: 0x428
	[CompilerGenerated]
	private PooledLoadedComponentContent<BattlePassRewardsPageView> <BattlePassRewardsPageView>k__BackingField; //Field offset: 0x430
	[CompilerGenerated]
	private PooledLoadedComponentContent<BattlePassPageIndicatorView> <BattlePassPageIndicatorView>k__BackingField; //Field offset: 0x438
	[CompilerGenerated]
	private CachedLoadedComponentContent<BattlePassPremiumDialogView> <BattlePassPremiumDialogView>k__BackingField; //Field offset: 0x440
	[CompilerGenerated]
	private PooledLoadedComponentContent<ResourcePopupView> <CurrencyPopupView>k__BackingField; //Field offset: 0x448
	[CompilerGenerated]
	private PooledLoadedComponentContent<CodexPageView> <CodexPageModalHintView>k__BackingField; //Field offset: 0x450
	[CompilerGenerated]
	private PooledLoadedComponentContent<ModalDescriptionView> <ModalCatchyHintView>k__BackingField; //Field offset: 0x458
	[CompilerGenerated]
	private LoadedComponentContent<CurrenciesView> <CurrenciesView>k__BackingField; //Field offset: 0x460
	[CompilerGenerated]
	private CachedLoadedComponentContent<SlotTooltipMiniView> <SlotTooltipMiniView>k__BackingField; //Field offset: 0x468
	[CompilerGenerated]
	private PooledLoadedComponentContent<PersonalNotificationView> <PersonalNotificationView>k__BackingField; //Field offset: 0x470
	[CompilerGenerated]
	private PooledLoadedComponentContent<PersonalNotificationView> <PersonalCodexNotificationView>k__BackingField; //Field offset: 0x478
	[CompilerGenerated]
	private PooledLoadedComponentContent<PersonalNotificationView> <PersonalShopPackNotificationView>k__BackingField; //Field offset: 0x480
	[CompilerGenerated]
	private PooledLoadedComponentContent<PercentBuffNotificationView> <PercentBuffNotificationView>k__BackingField; //Field offset: 0x488
	[CompilerGenerated]
	private PooledLoadedComponentContent<PercentBuffView> <PercentBuffView>k__BackingField; //Field offset: 0x490
	[CompilerGenerated]
	private PooledLoadedComponentContent<RadioGroupView> <RadioGroupView>k__BackingField; //Field offset: 0x498
	[CompilerGenerated]
	private PooledLoadedComponentContent<RegionEntryView> <RegionEntryView>k__BackingField; //Field offset: 0x4A0
	[CompilerGenerated]
	private PooledLoadedComponentContent<RegionSwitchListView> <RegionSwitchListView>k__BackingField; //Field offset: 0x4A8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ModalRealmSystemRequirementsView> <ModalRealmSystemRequirementsView>k__BackingField; //Field offset: 0x4B0
	[CompilerGenerated]
	private PooledLoadedComponentContent<RealmRequirementView> <RealmRequirementView>k__BackingField; //Field offset: 0x4B8

	public private PooledLoadedComponentContent<BattlePassMoreRewardsView> BattlePassMoreRewardsView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<BattlePassPageIndicatorView> BattlePassPageIndicatorView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<BattlePassPremiumDialogView> BattlePassPremiumDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<BattlePassRewardsPageView> BattlePassRewardsPageView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<BattlePassRewardView> BattlePassRewardView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<ClanBattleEnterDialogView> ClanBattleEnterDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ClanBetLineView> ClanBetLineView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ClanParticipantLineView> ClanMemberLineView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ClanProtectionLineView> ClanProtectionLineView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ClanRequestLineView> ClanRequestLineView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ClanSearchLineView> ClanSearchLineView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ClanShowdownLineView> ClanShowdownLineView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<CodexBuffPageElementView> CodexBuffPageElementView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<CodexDialogView> CodexDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<CodexPageElementView> CodexPageElementView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<CodexPageView> CodexPageModalHintView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LoadedComponentContent<CurrenciesView> CurrenciesView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ResourcePopupView> CurrencyPopupView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<ItemTooltipView> ItemTooltipView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<LandOwnershipDialogView> LandOwnershipDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<LogDateView> LogDateView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<MailDialogErrorLabelView> MailDialogErrorLabelView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<MailDialogItemView> MailDialogItemView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<MailDialogListItemView> MailDialogListItemView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<MailDialogMoreItemsView> MailDialogMoreItemsView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<MailDialogItemView> MailDialogSelectedItemView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<MailDialogView> MailDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ModalDescriptionView> ModalCatchyHintView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ModalDescriptionView> ModalDialogDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SliderView> ModalDialogSlider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SliderInputFieldView> ModalDialogSliderInputField
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<ModalDialogView> ModalDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ModalDoubleInfoPanelView> ModalDoubleInfoPanel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ModalIconInfoPanelView> ModalIconInfoPanel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<LayoutItemsModalDialogView> ModalLayoutItemsView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ItemLayoutDialogView> ModalLayoutItemView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<MinMaxSliderView> ModalMinMaxSlider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ModalRealmSystemRequirementsView> ModalRealmSystemRequirementsView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<TimeSliderView> ModalSliderTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<PartyMemberPanelsView> PartyMemberPanels
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<PercentBuffNotificationView> PercentBuffNotificationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<PercentBuffView> PercentBuffView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<PersonalNotificationView> PersonalCodexNotificationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<PersonalNotificationView> PersonalNotificationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<PersonalNotificationView> PersonalShopPackNotificationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<PoliceReinforcementInvitePopupView> PoliceReinforcementInvitePopupView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<PopupClanDialogView> PopupClanDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<PopupNotificationDialogView> PopupNotificationDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<ProcessingDialogView> ProcessingDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<RadioGroupView> RadioGroupView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<RealmRequirementView> RealmRequirementView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<RegionEntryView> RegionEntryView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<RegionSwitchListView> RegionSwitchListView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ReputationRewardView> ReputationBigRewardView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ReputationRewardView> ReputationRewardView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SettlementCardView> SettlementCardView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SkinCenterCoinsPackView> SkinCenterCoinsPackView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SkinCenterColorView> SkinCenterColorView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SkinCenterItemView> SkinCenterItemView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SkinCenterPackPreviewItemView> SkinCenterPackPreviewItemView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SkinCenterSetPackView> SkinCenterSetPackView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SkinCenterShopPackView> SkinCenterShopPackView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<SlotTooltipMiniView> SlotTooltipMiniView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<TattooUnlockDialogView> TattooUnlockDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<InputFieldWithErrorView> TextField
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ModalTransferCoinView> TextFieldMoney
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<TutorialFinishDialogView> TutorialFinishDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	protected InputDeviceGlobalScreenContent() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<BattlePassMoreRewardsView> get_BattlePassMoreRewardsView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<BattlePassPageIndicatorView> get_BattlePassPageIndicatorView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<BattlePassPremiumDialogView> get_BattlePassPremiumDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<BattlePassRewardsPageView> get_BattlePassRewardsPageView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<BattlePassRewardView> get_BattlePassRewardView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ClanBattleEnterDialogView> get_ClanBattleEnterDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ClanBetLineView> get_ClanBetLineView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ClanParticipantLineView> get_ClanMemberLineView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ClanProtectionLineView> get_ClanProtectionLineView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ClanRequestLineView> get_ClanRequestLineView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ClanSearchLineView> get_ClanSearchLineView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ClanShowdownLineView> get_ClanShowdownLineView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CodexBuffPageElementView> get_CodexBuffPageElementView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<CodexDialogView> get_CodexDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CodexPageElementView> get_CodexPageElementView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CodexPageView> get_CodexPageModalHintView() { }

	[CompilerGenerated]
	public LoadedComponentContent<CurrenciesView> get_CurrenciesView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ResourcePopupView> get_CurrencyPopupView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ItemTooltipView> get_ItemTooltipView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<LandOwnershipDialogView> get_LandOwnershipDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<LogDateView> get_LogDateView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<MailDialogErrorLabelView> get_MailDialogErrorLabelView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<MailDialogItemView> get_MailDialogItemView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<MailDialogListItemView> get_MailDialogListItemView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<MailDialogMoreItemsView> get_MailDialogMoreItemsView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<MailDialogItemView> get_MailDialogSelectedItemView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<MailDialogView> get_MailDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ModalDescriptionView> get_ModalCatchyHintView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ModalDescriptionView> get_ModalDialogDescription() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SliderView> get_ModalDialogSlider() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SliderInputFieldView> get_ModalDialogSliderInputField() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ModalDialogView> get_ModalDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ModalDoubleInfoPanelView> get_ModalDoubleInfoPanel() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ModalIconInfoPanelView> get_ModalIconInfoPanel() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<LayoutItemsModalDialogView> get_ModalLayoutItemsView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ItemLayoutDialogView> get_ModalLayoutItemView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<MinMaxSliderView> get_ModalMinMaxSlider() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ModalRealmSystemRequirementsView> get_ModalRealmSystemRequirementsView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<TimeSliderView> get_ModalSliderTime() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<PartyMemberPanelsView> get_PartyMemberPanels() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<PercentBuffNotificationView> get_PercentBuffNotificationView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<PercentBuffView> get_PercentBuffView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<PersonalNotificationView> get_PersonalCodexNotificationView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<PersonalNotificationView> get_PersonalNotificationView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<PersonalNotificationView> get_PersonalShopPackNotificationView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<PoliceReinforcementInvitePopupView> get_PoliceReinforcementInvitePopupView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<PopupClanDialogView> get_PopupClanDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<PopupNotificationDialogView> get_PopupNotificationDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ProcessingDialogView> get_ProcessingDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RadioGroupView> get_RadioGroupView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RealmRequirementView> get_RealmRequirementView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RegionEntryView> get_RegionEntryView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RegionSwitchListView> get_RegionSwitchListView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ReputationRewardView> get_ReputationBigRewardView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ReputationRewardView> get_ReputationRewardView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SettlementCardView> get_SettlementCardView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SkinCenterCoinsPackView> get_SkinCenterCoinsPackView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SkinCenterColorView> get_SkinCenterColorView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SkinCenterItemView> get_SkinCenterItemView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SkinCenterPackPreviewItemView> get_SkinCenterPackPreviewItemView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SkinCenterSetPackView> get_SkinCenterSetPackView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SkinCenterShopPackView> get_SkinCenterShopPackView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<SlotTooltipMiniView> get_SlotTooltipMiniView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<TattooUnlockDialogView> get_TattooUnlockDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<InputFieldWithErrorView> get_TextField() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ModalTransferCoinView> get_TextFieldMoney() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<TutorialFinishDialogView> get_TutorialFinishDialogView() { }

	protected override void InnerOnAfterDeserialize() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_BattlePassMoreRewardsView(PooledLoadedComponentContent<BattlePassMoreRewardsView> value) { }

	[CompilerGenerated]
	private void set_BattlePassPageIndicatorView(PooledLoadedComponentContent<BattlePassPageIndicatorView> value) { }

	[CompilerGenerated]
	private void set_BattlePassPremiumDialogView(CachedLoadedComponentContent<BattlePassPremiumDialogView> value) { }

	[CompilerGenerated]
	private void set_BattlePassRewardsPageView(PooledLoadedComponentContent<BattlePassRewardsPageView> value) { }

	[CompilerGenerated]
	private void set_BattlePassRewardView(PooledLoadedComponentContent<BattlePassRewardView> value) { }

	[CompilerGenerated]
	private void set_ClanBattleEnterDialogView(CachedLoadedComponentContent<ClanBattleEnterDialogView> value) { }

	[CompilerGenerated]
	private void set_ClanBetLineView(PooledLoadedComponentContent<ClanBetLineView> value) { }

	[CompilerGenerated]
	private void set_ClanMemberLineView(PooledLoadedComponentContent<ClanParticipantLineView> value) { }

	[CompilerGenerated]
	private void set_ClanProtectionLineView(PooledLoadedComponentContent<ClanProtectionLineView> value) { }

	[CompilerGenerated]
	private void set_ClanRequestLineView(PooledLoadedComponentContent<ClanRequestLineView> value) { }

	[CompilerGenerated]
	private void set_ClanSearchLineView(PooledLoadedComponentContent<ClanSearchLineView> value) { }

	[CompilerGenerated]
	private void set_ClanShowdownLineView(PooledLoadedComponentContent<ClanShowdownLineView> value) { }

	[CompilerGenerated]
	private void set_CodexBuffPageElementView(PooledLoadedComponentContent<CodexBuffPageElementView> value) { }

	[CompilerGenerated]
	private void set_CodexDialogView(CachedLoadedComponentContent<CodexDialogView> value) { }

	[CompilerGenerated]
	private void set_CodexPageElementView(PooledLoadedComponentContent<CodexPageElementView> value) { }

	[CompilerGenerated]
	private void set_CodexPageModalHintView(PooledLoadedComponentContent<CodexPageView> value) { }

	[CompilerGenerated]
	private void set_CurrenciesView(LoadedComponentContent<CurrenciesView> value) { }

	[CompilerGenerated]
	private void set_CurrencyPopupView(PooledLoadedComponentContent<ResourcePopupView> value) { }

	[CompilerGenerated]
	private void set_ItemTooltipView(CachedLoadedComponentContent<ItemTooltipView> value) { }

	[CompilerGenerated]
	private void set_LandOwnershipDialogView(CachedLoadedComponentContent<LandOwnershipDialogView> value) { }

	[CompilerGenerated]
	private void set_LogDateView(PooledLoadedComponentContent<LogDateView> value) { }

	[CompilerGenerated]
	private void set_MailDialogErrorLabelView(PooledLoadedComponentContent<MailDialogErrorLabelView> value) { }

	[CompilerGenerated]
	private void set_MailDialogItemView(PooledLoadedComponentContent<MailDialogItemView> value) { }

	[CompilerGenerated]
	private void set_MailDialogListItemView(PooledLoadedComponentContent<MailDialogListItemView> value) { }

	[CompilerGenerated]
	private void set_MailDialogMoreItemsView(PooledLoadedComponentContent<MailDialogMoreItemsView> value) { }

	[CompilerGenerated]
	private void set_MailDialogSelectedItemView(PooledLoadedComponentContent<MailDialogItemView> value) { }

	[CompilerGenerated]
	private void set_MailDialogView(CachedLoadedComponentContent<MailDialogView> value) { }

	[CompilerGenerated]
	private void set_ModalCatchyHintView(PooledLoadedComponentContent<ModalDescriptionView> value) { }

	[CompilerGenerated]
	private void set_ModalDialogDescription(PooledLoadedComponentContent<ModalDescriptionView> value) { }

	[CompilerGenerated]
	private void set_ModalDialogSlider(PooledLoadedComponentContent<SliderView> value) { }

	[CompilerGenerated]
	private void set_ModalDialogSliderInputField(PooledLoadedComponentContent<SliderInputFieldView> value) { }

	[CompilerGenerated]
	private void set_ModalDialogView(CachedLoadedComponentContent<ModalDialogView> value) { }

	[CompilerGenerated]
	private void set_ModalDoubleInfoPanel(PooledLoadedComponentContent<ModalDoubleInfoPanelView> value) { }

	[CompilerGenerated]
	private void set_ModalIconInfoPanel(PooledLoadedComponentContent<ModalIconInfoPanelView> value) { }

	[CompilerGenerated]
	private void set_ModalLayoutItemsView(PooledLoadedComponentContent<LayoutItemsModalDialogView> value) { }

	[CompilerGenerated]
	private void set_ModalLayoutItemView(PooledLoadedComponentContent<ItemLayoutDialogView> value) { }

	[CompilerGenerated]
	private void set_ModalMinMaxSlider(PooledLoadedComponentContent<MinMaxSliderView> value) { }

	[CompilerGenerated]
	private void set_ModalRealmSystemRequirementsView(PooledLoadedComponentContent<ModalRealmSystemRequirementsView> value) { }

	[CompilerGenerated]
	private void set_ModalSliderTime(PooledLoadedComponentContent<TimeSliderView> value) { }

	[CompilerGenerated]
	private void set_PartyMemberPanels(CachedLoadedComponentContent<PartyMemberPanelsView> value) { }

	[CompilerGenerated]
	private void set_PercentBuffNotificationView(PooledLoadedComponentContent<PercentBuffNotificationView> value) { }

	[CompilerGenerated]
	private void set_PercentBuffView(PooledLoadedComponentContent<PercentBuffView> value) { }

	[CompilerGenerated]
	private void set_PersonalCodexNotificationView(PooledLoadedComponentContent<PersonalNotificationView> value) { }

	[CompilerGenerated]
	private void set_PersonalNotificationView(PooledLoadedComponentContent<PersonalNotificationView> value) { }

	[CompilerGenerated]
	private void set_PersonalShopPackNotificationView(PooledLoadedComponentContent<PersonalNotificationView> value) { }

	[CompilerGenerated]
	private void set_PoliceReinforcementInvitePopupView(CachedLoadedComponentContent<PoliceReinforcementInvitePopupView> value) { }

	[CompilerGenerated]
	private void set_PopupClanDialogView(CachedLoadedComponentContent<PopupClanDialogView> value) { }

	[CompilerGenerated]
	private void set_PopupNotificationDialogView(CachedLoadedComponentContent<PopupNotificationDialogView> value) { }

	[CompilerGenerated]
	private void set_ProcessingDialogView(CachedLoadedComponentContent<ProcessingDialogView> value) { }

	[CompilerGenerated]
	private void set_RadioGroupView(PooledLoadedComponentContent<RadioGroupView> value) { }

	[CompilerGenerated]
	private void set_RealmRequirementView(PooledLoadedComponentContent<RealmRequirementView> value) { }

	[CompilerGenerated]
	private void set_RegionEntryView(PooledLoadedComponentContent<RegionEntryView> value) { }

	[CompilerGenerated]
	private void set_RegionSwitchListView(PooledLoadedComponentContent<RegionSwitchListView> value) { }

	[CompilerGenerated]
	private void set_ReputationBigRewardView(PooledLoadedComponentContent<ReputationRewardView> value) { }

	[CompilerGenerated]
	private void set_ReputationRewardView(PooledLoadedComponentContent<ReputationRewardView> value) { }

	[CompilerGenerated]
	private void set_SettlementCardView(PooledLoadedComponentContent<SettlementCardView> value) { }

	[CompilerGenerated]
	private void set_SkinCenterCoinsPackView(PooledLoadedComponentContent<SkinCenterCoinsPackView> value) { }

	[CompilerGenerated]
	private void set_SkinCenterColorView(PooledLoadedComponentContent<SkinCenterColorView> value) { }

	[CompilerGenerated]
	private void set_SkinCenterItemView(PooledLoadedComponentContent<SkinCenterItemView> value) { }

	[CompilerGenerated]
	private void set_SkinCenterPackPreviewItemView(PooledLoadedComponentContent<SkinCenterPackPreviewItemView> value) { }

	[CompilerGenerated]
	private void set_SkinCenterSetPackView(PooledLoadedComponentContent<SkinCenterSetPackView> value) { }

	[CompilerGenerated]
	private void set_SkinCenterShopPackView(PooledLoadedComponentContent<SkinCenterShopPackView> value) { }

	[CompilerGenerated]
	private void set_SlotTooltipMiniView(CachedLoadedComponentContent<SlotTooltipMiniView> value) { }

	[CompilerGenerated]
	private void set_TattooUnlockDialogView(CachedLoadedComponentContent<TattooUnlockDialogView> value) { }

	[CompilerGenerated]
	private void set_TextField(PooledLoadedComponentContent<InputFieldWithErrorView> value) { }

	[CompilerGenerated]
	private void set_TextFieldMoney(PooledLoadedComponentContent<ModalTransferCoinView> value) { }

	[CompilerGenerated]
	private void set_TutorialFinishDialogView(CachedLoadedComponentContent<TutorialFinishDialogView> value) { }

}

