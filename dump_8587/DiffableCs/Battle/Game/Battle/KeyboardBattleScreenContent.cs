namespace Game.Battle;

public class KeyboardBattleScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private InventoryScreenContent <InventoryScreenContent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private VendorTreeSettingsViewDescription <VendorTreeSettingsViewDescription>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private AssetReference _characterStatCityOverlayView; //Field offset: 0x28
	[SerializeField]
	private AssetReference _damagePopupView; //Field offset: 0x30
	[SerializeField]
	private AssetReference _battleUiView; //Field offset: 0x38
	[SerializeField]
	private AssetReference _topUiView; //Field offset: 0x40
	[SerializeField]
	private AssetReference _inventoryDialogView; //Field offset: 0x48
	[SerializeField]
	private AssetReference _itemTooltipView; //Field offset: 0x50
	[SerializeField]
	private AssetReference _trunkDialogView; //Field offset: 0x58
	[SerializeField]
	private AssetReference _carBenchDialogView; //Field offset: 0x60
	[SerializeField]
	private AssetReference _vehicleHoodDialogView; //Field offset: 0x68
	[SerializeField]
	private AssetReference _shelvingDialogView; //Field offset: 0x70
	[SerializeField]
	private AssetReference _collectionTableDialogView; //Field offset: 0x78
	[SerializeField]
	private AssetReference _mapDialogView; //Field offset: 0x80
	[SerializeField]
	private AssetReference _resourceNotificationView; //Field offset: 0x88
	[SerializeField]
	private AssetReference _achievementsDialogView; //Field offset: 0x90
	[SerializeField]
	private AssetReference _prolongedActionView; //Field offset: 0x98
	[SerializeField]
	private AssetReference _mapRewardItemView; //Field offset: 0xA0
	[SerializeField]
	private AssetReference _renderTextureMinimap; //Field offset: 0xA8
	[SerializeField]
	private AssetReference _deathScreenView; //Field offset: 0xB0
	[SerializeField]
	private AssetReference _playerContextMenuView; //Field offset: 0xB8
	[SerializeField]
	private AssetReference _emotionDialogView; //Field offset: 0xC0
	[SerializeField]
	private AssetReference _clanBattleDialogView; //Field offset: 0xC8
	[SerializeField]
	private AssetReference _clanBattleMemberView; //Field offset: 0xD0
	[SerializeField]
	private AssetReference _externalInventoryDialogView; //Field offset: 0xD8
	[SerializeField]
	private AssetReference _inventoryDropMessageView; //Field offset: 0xE0
	[SerializeField]
	private AssetReference _moneyLaunderingDialogView; //Field offset: 0xE8
	[SerializeField]
	private AssetReference _cargoExchangerDialogView; //Field offset: 0xF0
	[SerializeField]
	private AssetReference _currencyExchangeDialogView; //Field offset: 0xF8
	[SerializeField]
	private AssetReference _openBankAccountInfoDialogView; //Field offset: 0x100
	[SerializeField]
	private AssetReference _taxCollectionDialogView; //Field offset: 0x108
	[SerializeField]
	private AssetReference _prisonAccusationDialogView; //Field offset: 0x110
	[SerializeField]
	private AssetReference _communitySelectionDialogView; //Field offset: 0x118
	[SerializeField]
	private AssetReference _communityCardView; //Field offset: 0x120
	[SerializeField]
	private AssetReference _communityRequirementView; //Field offset: 0x128
	[SerializeField]
	private AssetReference _laptopDialogView; //Field offset: 0x130
	[SerializeField]
	private AssetReference _builderDialogView; //Field offset: 0x138
	[SerializeField]
	private AssetReference _plotLootDialogView; //Field offset: 0x140
	[SerializeField]
	private AssetReference _clanDefendInfoDialogView; //Field offset: 0x148
	[SerializeField]
	private AssetReference _protectionScheduleTimePanelView; //Field offset: 0x150
	[SerializeField]
	private AssetReference _rentPlotInfoDialogView; //Field offset: 0x158
	[SerializeField]
	private AssetReference _plotDefenseBlockDurabilityView; //Field offset: 0x160
	[SerializeField]
	private AssetReference _buyerDialogView; //Field offset: 0x168
	[SerializeField]
	private AssetReference _killLogLineView; //Field offset: 0x170
	[SerializeField]
	private AssetReference _locationEventHUDMarkerView; //Field offset: 0x178
	[SerializeField]
	private AssetReference _soundMarkerView; //Field offset: 0x180
	[SerializeField]
	private AssetReference _barterDialogView; //Field offset: 0x188
	[SerializeField]
	private AssetReference _barterRecipeView; //Field offset: 0x190
	[SerializeField]
	private AssetReference _copEquipDialogView; //Field offset: 0x198
	[SerializeField]
	private AssetReference _copEquipCardView; //Field offset: 0x1A0
	[SerializeField]
	private AssetReference _copSalaryDialogView; //Field offset: 0x1A8
	[SerializeField]
	private AssetReference _memberPanelView; //Field offset: 0x1B0
	[SerializeField]
	private AssetReference _vendorTreeDialogView; //Field offset: 0x1B8
	[SerializeField]
	private AssetReference _vendorTreeNodeView; //Field offset: 0x1C0
	[SerializeField]
	private AssetReference _vendorTreeEdgeView; //Field offset: 0x1C8
	[SerializeField]
	private AssetReference _vendorTreeBusEdgeView; //Field offset: 0x1D0
	[SerializeField]
	private AssetReference _vendorTreeTooltipView; //Field offset: 0x1D8
	[SerializeField]
	private AssetReference _talkDialogView; //Field offset: 0x1E0
	[SerializeField]
	private AssetReference _rouletteDialogView; //Field offset: 0x1E8
	[SerializeField]
	private AssetReference _rouletteInventoryDialogView; //Field offset: 0x1F0
	[SerializeField]
	private AssetReference _rouletteInventoryRecipeView; //Field offset: 0x1F8
	[SerializeField]
	private AssetReference _rouletteChipSelectionView; //Field offset: 0x200
	[SerializeField]
	private AssetReference _resourcePopupContainer; //Field offset: 0x208
	[SerializeField]
	private AssetReference _moneyLaunderingCurrencyPopupView; //Field offset: 0x210
	[CompilerGenerated]
	private PooledLoadedComponentContent<CharacterOverlayStatView> <CharacterStatCityOverlayView>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private PooledLoadedComponentContent<DamagePopupView> <DamagePopupView>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private LoadedComponentContent<KeyboardUiView> <BattleUiView>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private LoadedComponentContent<TopBattleUIView> <TopUiView>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardMouseInventoryDialogView> <InventoryDialogView>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardMouseItemTooltipView> <ItemTooltipView>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardMouseTrunkDialogView> <TrunkDialogView>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardMouseCopSalaryDialogView> <CopSalaryDialogView>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardMouseVehicleHoodDialogView> <CarUpgradesHolderDialogView>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private CachedLoadedComponentContent<VehicleBenchDialogView> <VehicleBenchDialogView>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private CachedLoadedComponentContent<CargoCollectionDialogView> <ShelvingDialogView>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private CachedLoadedComponentContent<CollectionDialogView> <CollectionTableDialogView>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private CachedLoadedComponentContent<ProlongedActionView> <ProlongedActionView>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardMouseMapDialogView> <MapDialogView>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private PooledLoadedComponentContent<ResourceNotificationView> <ResourceNotificationView>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardPlayerContextMenuView> <PlayerContextMenuView>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardEmotionDialogView> <EmotionDialogView>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardClanBattleDialogView> <ClanBattleDialogView>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private PooledLoadedComponentContent<ClanBattleMemberView> <ClanBattleMemberView>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private PooledLoadedComponentContent<MapObjectInfoRewardItemView> <MapRewardItemView>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private NotInstantiateLoadedContent<RenderTexture> <RenderTextureMinimap>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	private CachedLoadedComponentContent<DeathScreenView> <DeathScreenView>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private CachedLoadedComponentContent<AchievementsDialogView> <AchievementsDialogView>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardExternalInventoryDialogView> <ExternalInventoryDialogView>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private CachedLoadedComponentContent<InventoryDropMessageView> <InventoryDropMessageView>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	private CachedLoadedComponentContent<MoneyLaunderingDialogView> <MoneyLaunderingDialogView>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	private CachedLoadedComponentContent<CargoExchangerDialogView> <CargoExchangerDialogView>k__BackingField; //Field offset: 0x2E8
	[CompilerGenerated]
	private CachedLoadedComponentContent<TaxCollectionDialogView> <TaxCollectionDialogView>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	private CachedLoadedComponentContent<PrisonAccusationView> <PrisonAccusationDialogView>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	private CachedLoadedComponentContent<CommunitySelectionDialogView> <CommunitySelectionDialogView>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private PooledLoadedComponentContent<CommunityCardView> <CommunityCardView>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	private PooledLoadedComponentContent<RealmRequirementView> <CommunityRequirementView>k__BackingField; //Field offset: 0x310
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardMouseLaptopDialogView> <LaptopDialogView>k__BackingField; //Field offset: 0x318
	[CompilerGenerated]
	private CachedLoadedComponentContent<BuilderDialogView> <BuilderDialogView>k__BackingField; //Field offset: 0x320
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardMousePlotLootDialogView> <PlotLootDialogView>k__BackingField; //Field offset: 0x328
	[CompilerGenerated]
	private CachedLoadedComponentContent<ClanProtectingInfoDialogView> <ClanDefendInfoDialogView>k__BackingField; //Field offset: 0x330
	[CompilerGenerated]
	private PooledLoadedComponentContent<ProtectionScheduleTimePanelView> <ProtectionScheduleTimePanelView>k__BackingField; //Field offset: 0x338
	[CompilerGenerated]
	private CachedLoadedComponentContent<RentPlotInfoDialogView> <RentPlotInfoDialogView>k__BackingField; //Field offset: 0x340
	[CompilerGenerated]
	private CachedLoadedComponentContent<BuyerDialogUpdaterView> <BuyerDialogView>k__BackingField; //Field offset: 0x348
	[CompilerGenerated]
	private CachedLoadedComponentContent<PlotDefenseBlockDurabilityView> <PlotDefenseBlockDurabilityView>k__BackingField; //Field offset: 0x350
	[CompilerGenerated]
	private PooledLoadedComponentContent<KillLogLineView> <KillLogLineView>k__BackingField; //Field offset: 0x358
	[CompilerGenerated]
	private PooledLoadedComponentContent<LocationEventMarkerView> <LocationEventHUDMarkerView>k__BackingField; //Field offset: 0x360
	[CompilerGenerated]
	private PooledLoadedComponentContent<SoundMarkerView> <SoundMarkerView>k__BackingField; //Field offset: 0x368
	[CompilerGenerated]
	private CachedLoadedComponentContent<BarterDialogView> <BarterDialogView>k__BackingField; //Field offset: 0x370
	[CompilerGenerated]
	private PooledLoadedComponentContent<BarterRecipeView> <BarterRecipeView>k__BackingField; //Field offset: 0x378
	[CompilerGenerated]
	private CachedLoadedComponentContent<CopEquipDialogView> <CopEquipDialogView>k__BackingField; //Field offset: 0x380
	[CompilerGenerated]
	private PooledLoadedComponentContent<CopEquipmentCardView> <CopEquipmentCardView>k__BackingField; //Field offset: 0x388
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardMemberPanelView> <MemberPanelView>k__BackingField; //Field offset: 0x390
	[CompilerGenerated]
	private CachedLoadedComponentContent<VendorTreeDialogView> <VendorTreeDialogView>k__BackingField; //Field offset: 0x398
	[CompilerGenerated]
	private PooledLoadedComponentContent<VendorTreeItemView> <VendorTreeNodeView>k__BackingField; //Field offset: 0x3A0
	[CompilerGenerated]
	private PooledLoadedComponentContent<VendorTreeEdgeView> <VendorTreeEdgeView>k__BackingField; //Field offset: 0x3A8
	[CompilerGenerated]
	private PooledLoadedComponentContent<VendorTreeBusEdgeView> <VendorTreeBusEdgeView>k__BackingField; //Field offset: 0x3B0
	[CompilerGenerated]
	private CachedLoadedComponentContent<VendorTreeTooltipView> <VendorTreeTooltipView>k__BackingField; //Field offset: 0x3B8
	[CompilerGenerated]
	private CachedLoadedComponentContent<TalkDialogView> <TalkDialogView>k__BackingField; //Field offset: 0x3C0
	[CompilerGenerated]
	private CachedLoadedComponentContent<RouletteDialogView> <RouletteDialogView>k__BackingField; //Field offset: 0x3C8
	[CompilerGenerated]
	private CachedLoadedComponentContent<RouletteInventoryDialogView> <RouletteInventoryDialogView>k__BackingField; //Field offset: 0x3D0
	[CompilerGenerated]
	private PooledLoadedComponentContent<RouletteRecipeView> <RouletteInventoryRecipeView>k__BackingField; //Field offset: 0x3D8
	[CompilerGenerated]
	private PooledLoadedComponentContent<RouletteChipSelectionView> <RouletteChipSelectionView>k__BackingField; //Field offset: 0x3E0
	[CompilerGenerated]
	private CachedLoadedComponentContent<ResourcePopupContainerView> <ResourcePopupContainer>k__BackingField; //Field offset: 0x3E8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ResourcePopupView> <MoneyLaunderingCurrencyPopupView>k__BackingField; //Field offset: 0x3F0
	[CompilerGenerated]
	private CachedLoadedComponentContent<CurrencyExchangeDialogView> <CurrencyExchangeDialogView>k__BackingField; //Field offset: 0x3F8
	[CompilerGenerated]
	private CachedLoadedComponentContent<OpenBankAccountInfoDialogView> <OpenBankAccountInfoDialogView>k__BackingField; //Field offset: 0x400

	public private CachedLoadedComponentContent<AchievementsDialogView> AchievementsDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<BarterDialogView> BarterDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<BarterRecipeView> BarterRecipeView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LoadedComponentContent<KeyboardUiView> BattleUiView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<BuilderDialogView> BuilderDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<BuyerDialogUpdaterView> BuyerDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<CargoExchangerDialogView> CargoExchangerDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardMouseVehicleHoodDialogView> CarUpgradesHolderDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<CharacterOverlayStatView> CharacterStatCityOverlayView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardClanBattleDialogView> ClanBattleDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ClanBattleMemberView> ClanBattleMemberView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<ClanProtectingInfoDialogView> ClanDefendInfoDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<CollectionDialogView> CollectionTableDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<CommunityCardView> CommunityCardView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<RealmRequirementView> CommunityRequirementView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<CommunitySelectionDialogView> CommunitySelectionDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<CopEquipDialogView> CopEquipDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<CopEquipmentCardView> CopEquipmentCardView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardMouseCopSalaryDialogView> CopSalaryDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<CurrencyExchangeDialogView> CurrencyExchangeDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<DamagePopupView> DamagePopupView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<DeathScreenView> DeathScreenView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardEmotionDialogView> EmotionDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardExternalInventoryDialogView> ExternalInventoryDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardMouseInventoryDialogView> InventoryDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<InventoryDropMessageView> InventoryDropMessageView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private InventoryScreenContent InventoryScreenContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CachedLoadedComponentContent<KeyboardMouseItemTooltipView> ItemTooltipView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<KillLogLineView> KillLogLineView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardMouseLaptopDialogView> LaptopDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<LocationEventMarkerView> LocationEventHUDMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardMouseMapDialogView> MapDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<MapObjectInfoRewardItemView> MapRewardItemView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardMemberPanelView> MemberPanelView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ResourcePopupView> MoneyLaunderingCurrencyPopupView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<MoneyLaunderingDialogView> MoneyLaunderingDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<OpenBankAccountInfoDialogView> OpenBankAccountInfoDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardPlayerContextMenuView> PlayerContextMenuView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<PlotDefenseBlockDurabilityView> PlotDefenseBlockDurabilityView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardMousePlotLootDialogView> PlotLootDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<PrisonAccusationView> PrisonAccusationDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<ProlongedActionView> ProlongedActionView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ProtectionScheduleTimePanelView> ProtectionScheduleTimePanelView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private NotInstantiateLoadedContent<RenderTexture> RenderTextureMinimap
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<RentPlotInfoDialogView> RentPlotInfoDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ResourceNotificationView> ResourceNotificationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<ResourcePopupContainerView> ResourcePopupContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<RouletteChipSelectionView> RouletteChipSelectionView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<RouletteDialogView> RouletteDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<RouletteInventoryDialogView> RouletteInventoryDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<RouletteRecipeView> RouletteInventoryRecipeView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<CargoCollectionDialogView> ShelvingDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SoundMarkerView> SoundMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<TalkDialogView> TalkDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<TaxCollectionDialogView> TaxCollectionDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LoadedComponentContent<TopBattleUIView> TopUiView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardMouseTrunkDialogView> TrunkDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<VehicleBenchDialogView> VehicleBenchDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<VendorTreeBusEdgeView> VendorTreeBusEdgeView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<VendorTreeDialogView> VendorTreeDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<VendorTreeEdgeView> VendorTreeEdgeView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<VendorTreeItemView> VendorTreeNodeView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private VendorTreeSettingsViewDescription VendorTreeSettingsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CachedLoadedComponentContent<VendorTreeTooltipView> VendorTreeTooltipView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public KeyboardBattleScreenContent() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<AchievementsDialogView> get_AchievementsDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<BarterDialogView> get_BarterDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<BarterRecipeView> get_BarterRecipeView() { }

	[CompilerGenerated]
	public LoadedComponentContent<KeyboardUiView> get_BattleUiView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<BuilderDialogView> get_BuilderDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<BuyerDialogUpdaterView> get_BuyerDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<CargoExchangerDialogView> get_CargoExchangerDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardMouseVehicleHoodDialogView> get_CarUpgradesHolderDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CharacterOverlayStatView> get_CharacterStatCityOverlayView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardClanBattleDialogView> get_ClanBattleDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ClanBattleMemberView> get_ClanBattleMemberView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ClanProtectingInfoDialogView> get_ClanDefendInfoDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<CollectionDialogView> get_CollectionTableDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CommunityCardView> get_CommunityCardView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RealmRequirementView> get_CommunityRequirementView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<CommunitySelectionDialogView> get_CommunitySelectionDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<CopEquipDialogView> get_CopEquipDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CopEquipmentCardView> get_CopEquipmentCardView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardMouseCopSalaryDialogView> get_CopSalaryDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<CurrencyExchangeDialogView> get_CurrencyExchangeDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<DamagePopupView> get_DamagePopupView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<DeathScreenView> get_DeathScreenView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardEmotionDialogView> get_EmotionDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardExternalInventoryDialogView> get_ExternalInventoryDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardMouseInventoryDialogView> get_InventoryDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<InventoryDropMessageView> get_InventoryDropMessageView() { }

	[CompilerGenerated]
	public InventoryScreenContent get_InventoryScreenContent() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardMouseItemTooltipView> get_ItemTooltipView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<KillLogLineView> get_KillLogLineView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardMouseLaptopDialogView> get_LaptopDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<LocationEventMarkerView> get_LocationEventHUDMarkerView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardMouseMapDialogView> get_MapDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<MapObjectInfoRewardItemView> get_MapRewardItemView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardMemberPanelView> get_MemberPanelView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ResourcePopupView> get_MoneyLaunderingCurrencyPopupView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<MoneyLaunderingDialogView> get_MoneyLaunderingDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<OpenBankAccountInfoDialogView> get_OpenBankAccountInfoDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardPlayerContextMenuView> get_PlayerContextMenuView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<PlotDefenseBlockDurabilityView> get_PlotDefenseBlockDurabilityView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardMousePlotLootDialogView> get_PlotLootDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<PrisonAccusationView> get_PrisonAccusationDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ProlongedActionView> get_ProlongedActionView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ProtectionScheduleTimePanelView> get_ProtectionScheduleTimePanelView() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<RenderTexture> get_RenderTextureMinimap() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<RentPlotInfoDialogView> get_RentPlotInfoDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ResourceNotificationView> get_ResourceNotificationView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ResourcePopupContainerView> get_ResourcePopupContainer() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RouletteChipSelectionView> get_RouletteChipSelectionView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<RouletteDialogView> get_RouletteDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<RouletteInventoryDialogView> get_RouletteInventoryDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RouletteRecipeView> get_RouletteInventoryRecipeView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<CargoCollectionDialogView> get_ShelvingDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SoundMarkerView> get_SoundMarkerView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<TalkDialogView> get_TalkDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<TaxCollectionDialogView> get_TaxCollectionDialogView() { }

	[CompilerGenerated]
	public LoadedComponentContent<TopBattleUIView> get_TopUiView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardMouseTrunkDialogView> get_TrunkDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<VehicleBenchDialogView> get_VehicleBenchDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<VendorTreeBusEdgeView> get_VendorTreeBusEdgeView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<VendorTreeDialogView> get_VendorTreeDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<VendorTreeEdgeView> get_VendorTreeEdgeView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<VendorTreeItemView> get_VendorTreeNodeView() { }

	[CompilerGenerated]
	public VendorTreeSettingsViewDescription get_VendorTreeSettingsViewDescription() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<VendorTreeTooltipView> get_VendorTreeTooltipView() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_AchievementsDialogView(CachedLoadedComponentContent<AchievementsDialogView> value) { }

	[CompilerGenerated]
	private void set_BarterDialogView(CachedLoadedComponentContent<BarterDialogView> value) { }

	[CompilerGenerated]
	private void set_BarterRecipeView(PooledLoadedComponentContent<BarterRecipeView> value) { }

	[CompilerGenerated]
	private void set_BattleUiView(LoadedComponentContent<KeyboardUiView> value) { }

	[CompilerGenerated]
	private void set_BuilderDialogView(CachedLoadedComponentContent<BuilderDialogView> value) { }

	[CompilerGenerated]
	private void set_BuyerDialogView(CachedLoadedComponentContent<BuyerDialogUpdaterView> value) { }

	[CompilerGenerated]
	private void set_CargoExchangerDialogView(CachedLoadedComponentContent<CargoExchangerDialogView> value) { }

	[CompilerGenerated]
	private void set_CarUpgradesHolderDialogView(CachedLoadedComponentContent<KeyboardMouseVehicleHoodDialogView> value) { }

	[CompilerGenerated]
	private void set_CharacterStatCityOverlayView(PooledLoadedComponentContent<CharacterOverlayStatView> value) { }

	[CompilerGenerated]
	private void set_ClanBattleDialogView(CachedLoadedComponentContent<KeyboardClanBattleDialogView> value) { }

	[CompilerGenerated]
	private void set_ClanBattleMemberView(PooledLoadedComponentContent<ClanBattleMemberView> value) { }

	[CompilerGenerated]
	private void set_ClanDefendInfoDialogView(CachedLoadedComponentContent<ClanProtectingInfoDialogView> value) { }

	[CompilerGenerated]
	private void set_CollectionTableDialogView(CachedLoadedComponentContent<CollectionDialogView> value) { }

	[CompilerGenerated]
	private void set_CommunityCardView(PooledLoadedComponentContent<CommunityCardView> value) { }

	[CompilerGenerated]
	private void set_CommunityRequirementView(PooledLoadedComponentContent<RealmRequirementView> value) { }

	[CompilerGenerated]
	private void set_CommunitySelectionDialogView(CachedLoadedComponentContent<CommunitySelectionDialogView> value) { }

	[CompilerGenerated]
	private void set_CopEquipDialogView(CachedLoadedComponentContent<CopEquipDialogView> value) { }

	[CompilerGenerated]
	private void set_CopEquipmentCardView(PooledLoadedComponentContent<CopEquipmentCardView> value) { }

	[CompilerGenerated]
	private void set_CopSalaryDialogView(CachedLoadedComponentContent<KeyboardMouseCopSalaryDialogView> value) { }

	[CompilerGenerated]
	private void set_CurrencyExchangeDialogView(CachedLoadedComponentContent<CurrencyExchangeDialogView> value) { }

	[CompilerGenerated]
	private void set_DamagePopupView(PooledLoadedComponentContent<DamagePopupView> value) { }

	[CompilerGenerated]
	private void set_DeathScreenView(CachedLoadedComponentContent<DeathScreenView> value) { }

	[CompilerGenerated]
	private void set_EmotionDialogView(CachedLoadedComponentContent<KeyboardEmotionDialogView> value) { }

	[CompilerGenerated]
	private void set_ExternalInventoryDialogView(CachedLoadedComponentContent<KeyboardExternalInventoryDialogView> value) { }

	[CompilerGenerated]
	private void set_InventoryDialogView(CachedLoadedComponentContent<KeyboardMouseInventoryDialogView> value) { }

	[CompilerGenerated]
	private void set_InventoryDropMessageView(CachedLoadedComponentContent<InventoryDropMessageView> value) { }

	[CompilerGenerated]
	private void set_InventoryScreenContent(InventoryScreenContent value) { }

	[CompilerGenerated]
	private void set_ItemTooltipView(CachedLoadedComponentContent<KeyboardMouseItemTooltipView> value) { }

	[CompilerGenerated]
	private void set_KillLogLineView(PooledLoadedComponentContent<KillLogLineView> value) { }

	[CompilerGenerated]
	private void set_LaptopDialogView(CachedLoadedComponentContent<KeyboardMouseLaptopDialogView> value) { }

	[CompilerGenerated]
	private void set_LocationEventHUDMarkerView(PooledLoadedComponentContent<LocationEventMarkerView> value) { }

	[CompilerGenerated]
	private void set_MapDialogView(CachedLoadedComponentContent<KeyboardMouseMapDialogView> value) { }

	[CompilerGenerated]
	private void set_MapRewardItemView(PooledLoadedComponentContent<MapObjectInfoRewardItemView> value) { }

	[CompilerGenerated]
	private void set_MemberPanelView(CachedLoadedComponentContent<KeyboardMemberPanelView> value) { }

	[CompilerGenerated]
	private void set_MoneyLaunderingCurrencyPopupView(PooledLoadedComponentContent<ResourcePopupView> value) { }

	[CompilerGenerated]
	private void set_MoneyLaunderingDialogView(CachedLoadedComponentContent<MoneyLaunderingDialogView> value) { }

	[CompilerGenerated]
	private void set_OpenBankAccountInfoDialogView(CachedLoadedComponentContent<OpenBankAccountInfoDialogView> value) { }

	[CompilerGenerated]
	private void set_PlayerContextMenuView(CachedLoadedComponentContent<KeyboardPlayerContextMenuView> value) { }

	[CompilerGenerated]
	private void set_PlotDefenseBlockDurabilityView(CachedLoadedComponentContent<PlotDefenseBlockDurabilityView> value) { }

	[CompilerGenerated]
	private void set_PlotLootDialogView(CachedLoadedComponentContent<KeyboardMousePlotLootDialogView> value) { }

	[CompilerGenerated]
	private void set_PrisonAccusationDialogView(CachedLoadedComponentContent<PrisonAccusationView> value) { }

	[CompilerGenerated]
	private void set_ProlongedActionView(CachedLoadedComponentContent<ProlongedActionView> value) { }

	[CompilerGenerated]
	private void set_ProtectionScheduleTimePanelView(PooledLoadedComponentContent<ProtectionScheduleTimePanelView> value) { }

	[CompilerGenerated]
	private void set_RenderTextureMinimap(NotInstantiateLoadedContent<RenderTexture> value) { }

	[CompilerGenerated]
	private void set_RentPlotInfoDialogView(CachedLoadedComponentContent<RentPlotInfoDialogView> value) { }

	[CompilerGenerated]
	private void set_ResourceNotificationView(PooledLoadedComponentContent<ResourceNotificationView> value) { }

	[CompilerGenerated]
	private void set_ResourcePopupContainer(CachedLoadedComponentContent<ResourcePopupContainerView> value) { }

	[CompilerGenerated]
	private void set_RouletteChipSelectionView(PooledLoadedComponentContent<RouletteChipSelectionView> value) { }

	[CompilerGenerated]
	private void set_RouletteDialogView(CachedLoadedComponentContent<RouletteDialogView> value) { }

	[CompilerGenerated]
	private void set_RouletteInventoryDialogView(CachedLoadedComponentContent<RouletteInventoryDialogView> value) { }

	[CompilerGenerated]
	private void set_RouletteInventoryRecipeView(PooledLoadedComponentContent<RouletteRecipeView> value) { }

	[CompilerGenerated]
	private void set_ShelvingDialogView(CachedLoadedComponentContent<CargoCollectionDialogView> value) { }

	[CompilerGenerated]
	private void set_SoundMarkerView(PooledLoadedComponentContent<SoundMarkerView> value) { }

	[CompilerGenerated]
	private void set_TalkDialogView(CachedLoadedComponentContent<TalkDialogView> value) { }

	[CompilerGenerated]
	private void set_TaxCollectionDialogView(CachedLoadedComponentContent<TaxCollectionDialogView> value) { }

	[CompilerGenerated]
	private void set_TopUiView(LoadedComponentContent<TopBattleUIView> value) { }

	[CompilerGenerated]
	private void set_TrunkDialogView(CachedLoadedComponentContent<KeyboardMouseTrunkDialogView> value) { }

	[CompilerGenerated]
	private void set_VehicleBenchDialogView(CachedLoadedComponentContent<VehicleBenchDialogView> value) { }

	[CompilerGenerated]
	private void set_VendorTreeBusEdgeView(PooledLoadedComponentContent<VendorTreeBusEdgeView> value) { }

	[CompilerGenerated]
	private void set_VendorTreeDialogView(CachedLoadedComponentContent<VendorTreeDialogView> value) { }

	[CompilerGenerated]
	private void set_VendorTreeEdgeView(PooledLoadedComponentContent<VendorTreeEdgeView> value) { }

	[CompilerGenerated]
	private void set_VendorTreeNodeView(PooledLoadedComponentContent<VendorTreeItemView> value) { }

	[CompilerGenerated]
	private void set_VendorTreeSettingsViewDescription(VendorTreeSettingsViewDescription value) { }

	[CompilerGenerated]
	private void set_VendorTreeTooltipView(CachedLoadedComponentContent<VendorTreeTooltipView> value) { }

}

