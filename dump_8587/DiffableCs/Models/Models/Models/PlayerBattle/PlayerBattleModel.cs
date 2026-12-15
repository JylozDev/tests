namespace Models.Models.PlayerBattle;

public class PlayerBattleModel
{
	[CompilerGenerated]
	private readonly PlayerBattleData <Data>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPrimitiveModel<PartyReadyCheckStatusDescription> <ReadyCheckStatusModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly PlayerVehiclesModel <Vehicles>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <LastKnockoutTickIndex>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <LastKillTickIndex>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly PlayerMapMarkModel <MapMarkModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly PlayerVehiclesData <VehiclesData>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <LastSpawnVehicleTs>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly PlayerPingMarkModel <PingMarkModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly GatherSettlementCollectionsModel <GatherSettlementCollectionsModel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsVehicleTrunkEmpty>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsCarUpgradesEmpty>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <SuicideTs>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IPrimitiveModel<QuickSlotDescription> <SelectedWeaponQuickSlotModel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly CoinsModel <CryptoCoinsModel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly CoinsModel <CoinsModel>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly CoinsAccessModel <CoinsAccessModel>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly VipModel <VipModel>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly CharacterDeathModel <DeathModel>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly ArrestingCopModel <ArrestingCopModel>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <MovePlotCooldownEndTs>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly VehicleMapTransformModel <VehicleMapTransformModel>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsChangingSpot>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <GetLocationClanConquestObjectsCooldownEndTs>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly EmotionSlotsModel <EmotionSlotsModel>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IOwnedItemsModel<EmotionDescription> <OwnedEmotionsModel>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly WeaponSkinsModel <WeaponSkinsModel>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IOwnedItemsModel<WeaponSkinDescription> <OwnedWeaponSkinsModel>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IOwnedItemsModel<CharacterBodyDescription> <OwnedCharacterBodiesSkins>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IOwnedItemsModel<CharacterFBodyDescription> <OwnedCharacterFBodiesSkins>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IOwnedItemsModel<CharacterBagDescription> <OwnedCharacterBagsSkins>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IOwnedItemsModel<CharacterMaskDescription> <OwnedCharacterMasksSkins>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly IOwnedItemsModel<CharacterKeychainDescription> <OwnedCharacterKeychainsSkins>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IOwnedItemsModel<ShopPackDescription> <OwnedShopPacks>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly ShopPackOwnershipModel <ShopPackOwnership>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly BattlePassModel <BattlePassModel>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly BattlePassAwardsModel <BattlePassAwards>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsVehicleLootDroppedOnPlayerLeave>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly ExpiringResourceModel <ChangePlotVehicleExpiringResource>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly PartyVehicleExitModel <PartyVehicleExitModel>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly BattleCharacterLocationVehicleModel <LocationVehicleModel>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly ExpiringResourceModel <SendMessageInChatExpiringResource>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <RespawnCooldownEndTs>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly RoleDeathStreaksModel <RoleDeathStreaksModel>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly TattoosModel <TattoosModel>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly CrimesModel <CrimesModel>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly ImprisonmentYearsModel <ImprisonmentYears>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly ImprisonmentYearsModel <ClaimedImprisonmentYears>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly IPrimitiveModel<PrisonEnterTypeDescription> <PrisonEnterType>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly RealmAssetsValuesModel <RealmAssetsValues>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsRealmSessionConvertedToYears>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <BeforePrisonRealmImprisonmentYears>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly ExpiringResourceModel <ImprisonmentYearsDailyLimit>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsDebtPaid>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsDebtImprisonmentYearsBonusUsed>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly BattlePassPointsModel <BattlePassPoints>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <BattlePassPointsOverflowToggle>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly IPrimitiveModel<TutorialStepDescription> <TutorialStep>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <TutorialLastStepTs>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly BattleCharacterPoliceCarBreachStateModel <PoliceCarBreachState>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <UpgradesHolderCarEntityId>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private readonly IPrimitiveModel<CarUpgradesHolderTypeDescription> <CarUpgradesHolderType>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsPlayerKickedFromClanBattle>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <PersonalDisconnectTs>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private readonly IPrimitiveModel<SectorDescription> <SelfSector>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private readonly PlayerFirstAidCabinetModel <FirstAidCabinets>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private readonly CoinsModel <CopSalary>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private readonly BattleCharacterHoldingCellModel <HoldingCell>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private readonly RobberAuthorityModel <RobberAuthorityModel>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private readonly CharacterSpawnedVehicleModel <SpawnedVehicleModel>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private readonly IPrimitiveModel<UserTargetBattleDescription> <TargetBattleModel>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsCopRewardBoxEmpty>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <CopRewardBoxEntityId>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private readonly IPrimitiveModel<CopPresetDescription> <CopPreset>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <CopPresetIsFree>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private readonly InventoryBackupModel <InventoryBackupModel>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private readonly BackupInventoryPoliceBadgesModel <BackupInventoryPoliceBadgesModel>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <WantedPoints>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <CopCryBuffEndTs>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <CopSirenBuffEndTs>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <CopSirenBuffTargetCarId>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <CopReinforcementBuffEndTs>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private readonly BattleEOSModel <EOSModel>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private readonly UnlockedVendorTreeNodesModel <UnlockedVendorTreeNodes>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private readonly ExpiringResourceModel <GetLockedVendorTreeNodesPriceItemsCountExpiringResource>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private readonly ExpiringResourceModel <GetCashItemsCountExpiringResource>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	private readonly CharacterLaunderingModel <CharacterLaundering>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private readonly CharacterRouletteRewardModel <CharacterRouletteReward>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <PersonalRepositoryEntityId>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <PoliceBadgeRepositoryEntityId>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	private readonly PoliceBadgeRepositoryAmountsModel <PoliceBadgeRepositoryAmountsModel>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	private readonly AnalyticsTakenCashModel <TakenCashModel>k__BackingField; //Field offset: 0x2E8
	[CompilerGenerated]
	private readonly IEventsSet<FoundCopData> <AssistingCops>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	private readonly ExpiringResourceModel <SellCryptoExpiringResource>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	private readonly ExpiringResourceModel <BuyCryptoExpiringResource>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private readonly MailboxModel <MailboxModel>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	private readonly BattleReadyCheckModel <CopRecruitingReadyCheckModel>k__BackingField; //Field offset: 0x310
	[CompilerGenerated]
	private readonly AchievementsModel <AchievementsModel>k__BackingField; //Field offset: 0x318
	[CompilerGenerated]
	private readonly AchievementAwardsModel <AchievementAwardsModel>k__BackingField; //Field offset: 0x320
	[CompilerGenerated]
	private readonly UsedTransactionsModel <UsedTransactionsModel>k__BackingField; //Field offset: 0x328
	[CompilerGenerated]
	private readonly LastRoleChangeDataModel <LastRoleChangeDataModel>k__BackingField; //Field offset: 0x330

	public AchievementAwardsModel AchievementAwardsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AchievementsModel AchievementsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ArrestingCopModel ArrestingCopModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventsSet<FoundCopData> AssistingCops
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BackupInventoryPoliceBadgesModel BackupInventoryPoliceBadgesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePassAwardsModel BattlePassAwards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePassModel BattlePassModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePassPointsModel BattlePassPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> BattlePassPointsOverflowToggle
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionClusterDescription BeforePrisonRealmCluster
	{
		 get { } //Length: 197
	}

	public int BeforePrisonRealmId
	{
		 get { } //Length: 82
	}

	public IPrimitiveModel<Int32> BeforePrisonRealmImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel BuyCryptoExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<CarUpgradesHolderTypeDescription> CarUpgradesHolderType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel ChangePlotVehicleExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterLaunderingModel CharacterLaundering
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterRouletteRewardModel CharacterRouletteReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ImprisonmentYearsModel ClaimedImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CoinsAccessModel CoinsAccessModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CoinsModel CoinsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> CopCryBuffEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<CopPresetDescription> CopPreset
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> CopPresetIsFree
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleReadyCheckModel CopRecruitingReadyCheckModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> CopReinforcementBuffEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> CopRewardBoxEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CoinsModel CopSalary
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> CopSirenBuffEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> CopSirenBuffTargetCarId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CrimesModel CrimesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CoinsModel CryptoCoinsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerBattleData Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterDeathModel DeathModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EmotionSlotsModel EmotionSlotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleEOSModel EOSModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerFirstAidCabinetModel FirstAidCabinets
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GatherSettlementCollectionsModel GatherSettlementCollectionsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ExpiringResourceModel GetCashItemsCountExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> GetLocationClanConquestObjectsCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel GetLockedVendorTreeNodesPriceItemsCountExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterHoldingCellModel HoldingCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ImprisonmentYearsModel ImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel ImprisonmentYearsDailyLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryBackupModel InventoryBackupModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsCarUpgradesEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> IsChangingSpot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsCopRewardBoxEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsDebtImprisonmentYearsBonusUsed
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsDebtPaid
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsPlayerKickedFromClanBattle
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsRealmSessionConvertedToYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsVehicleLootDroppedOnPlayerLeave
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsVehicleTrunkEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> LastKillTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> LastKnockoutTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LastRoleChangeDataModel LastRoleChangeDataModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> LastSpawnVehicleTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterLocationVehicleModel LocationVehicleModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MailboxModel MailboxModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerMapMarkModel MapMarkModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int64> MovePlotCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IOwnedItemsModel<CharacterBagDescription> OwnedCharacterBagsSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IOwnedItemsModel<CharacterBodyDescription> OwnedCharacterBodiesSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IOwnedItemsModel<CharacterFBodyDescription> OwnedCharacterFBodiesSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IOwnedItemsModel<CharacterKeychainDescription> OwnedCharacterKeychainsSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IOwnedItemsModel<CharacterMaskDescription> OwnedCharacterMasksSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IOwnedItemsModel<EmotionDescription> OwnedEmotionsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IOwnedItemsModel<ShopPackDescription> OwnedShopPacks
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IOwnedItemsModel<WeaponSkinDescription> OwnedWeaponSkinsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PartyVehicleExitModel PartyVehicleExitModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> PersonalDisconnectTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> PersonalRepositoryEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerPingMarkModel PingMarkModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PoliceBadgeRepositoryAmountsModel PoliceBadgeRepositoryAmountsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> PoliceBadgeRepositoryEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterPoliceCarBreachStateModel PoliceCarBreachState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<PrisonEnterTypeDescription> PrisonEnterType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<PartyReadyCheckStatusDescription> ReadyCheckStatusModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmAssetsValuesModel RealmAssetsValues
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> RespawnCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RobberAuthorityModel RobberAuthorityModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RoleDeathStreaksModel RoleDeathStreaksModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<QuickSlotDescription> SelectedWeaponQuickSlotModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<SectorDescription> SelfSector
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel SellCryptoExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel SendMessageInChatExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShopPackOwnershipModel ShopPackOwnership
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterSpawnedVehicleModel SpawnedVehicleModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> SuicideTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AnalyticsTakenCashModel TakenCashModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<UserTargetBattleDescription> TargetBattleModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TattoosModel TattoosModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> TutorialLastStepTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<TutorialStepDescription> TutorialStep
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UnlockedVendorTreeNodesModel UnlockedVendorTreeNodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> UpgradesHolderCarEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UsedTransactionsModel UsedTransactionsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleMapTransformModel VehicleMapTransformModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerVehiclesModel Vehicles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerVehiclesData VehiclesData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VipModel VipModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> WantedPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WeaponSkinsModel WeaponSkinsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerBattleModel(BattleCharacterConfig config, PlayerBattleData data) { }

	[CompilerGenerated]
	public AchievementAwardsModel get_AchievementAwardsModel() { }

	[CompilerGenerated]
	public AchievementsModel get_AchievementsModel() { }

	[CompilerGenerated]
	public ArrestingCopModel get_ArrestingCopModel() { }

	[CompilerGenerated]
	public IEventsSet<FoundCopData> get_AssistingCops() { }

	[CompilerGenerated]
	public BackupInventoryPoliceBadgesModel get_BackupInventoryPoliceBadgesModel() { }

	[CompilerGenerated]
	public BattlePassAwardsModel get_BattlePassAwards() { }

	[CompilerGenerated]
	public BattlePassModel get_BattlePassModel() { }

	[CompilerGenerated]
	public BattlePassPointsModel get_BattlePassPoints() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_BattlePassPointsOverflowToggle() { }

	public RegionClusterDescription get_BeforePrisonRealmCluster() { }

	public int get_BeforePrisonRealmId() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_BeforePrisonRealmImprisonmentYears() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_BuyCryptoExpiringResource() { }

	[CompilerGenerated]
	public IPrimitiveModel<CarUpgradesHolderTypeDescription> get_CarUpgradesHolderType() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_ChangePlotVehicleExpiringResource() { }

	[CompilerGenerated]
	public CharacterLaunderingModel get_CharacterLaundering() { }

	[CompilerGenerated]
	public CharacterRouletteRewardModel get_CharacterRouletteReward() { }

	[CompilerGenerated]
	public ImprisonmentYearsModel get_ClaimedImprisonmentYears() { }

	[CompilerGenerated]
	public CoinsAccessModel get_CoinsAccessModel() { }

	[CompilerGenerated]
	public CoinsModel get_CoinsModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_CopCryBuffEndTs() { }

	[CompilerGenerated]
	public IPrimitiveModel<CopPresetDescription> get_CopPreset() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_CopPresetIsFree() { }

	[CompilerGenerated]
	public BattleReadyCheckModel get_CopRecruitingReadyCheckModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_CopReinforcementBuffEndTs() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_CopRewardBoxEntityId() { }

	[CompilerGenerated]
	public CoinsModel get_CopSalary() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_CopSirenBuffEndTs() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_CopSirenBuffTargetCarId() { }

	[CompilerGenerated]
	public CrimesModel get_CrimesModel() { }

	[CompilerGenerated]
	public CoinsModel get_CryptoCoinsModel() { }

	[CompilerGenerated]
	public PlayerBattleData get_Data() { }

	[CompilerGenerated]
	public CharacterDeathModel get_DeathModel() { }

	[CompilerGenerated]
	public EmotionSlotsModel get_EmotionSlotsModel() { }

	[CompilerGenerated]
	public BattleEOSModel get_EOSModel() { }

	[CompilerGenerated]
	public PlayerFirstAidCabinetModel get_FirstAidCabinets() { }

	[CompilerGenerated]
	public GatherSettlementCollectionsModel get_GatherSettlementCollectionsModel() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_GetCashItemsCountExpiringResource() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_GetLocationClanConquestObjectsCooldownEndTs() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_GetLockedVendorTreeNodesPriceItemsCountExpiringResource() { }

	[CompilerGenerated]
	public BattleCharacterHoldingCellModel get_HoldingCell() { }

	[CompilerGenerated]
	public ImprisonmentYearsModel get_ImprisonmentYears() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_ImprisonmentYearsDailyLimit() { }

	[CompilerGenerated]
	public InventoryBackupModel get_InventoryBackupModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsCarUpgradesEmpty() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsChangingSpot() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsCopRewardBoxEmpty() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsDebtImprisonmentYearsBonusUsed() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsDebtPaid() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsPlayerKickedFromClanBattle() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsRealmSessionConvertedToYears() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsVehicleLootDroppedOnPlayerLeave() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsVehicleTrunkEmpty() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_LastKillTickIndex() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_LastKnockoutTickIndex() { }

	[CompilerGenerated]
	public LastRoleChangeDataModel get_LastRoleChangeDataModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_LastSpawnVehicleTs() { }

	[CompilerGenerated]
	public BattleCharacterLocationVehicleModel get_LocationVehicleModel() { }

	[CompilerGenerated]
	public MailboxModel get_MailboxModel() { }

	[CompilerGenerated]
	public PlayerMapMarkModel get_MapMarkModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_MovePlotCooldownEndTs() { }

	[CompilerGenerated]
	public IOwnedItemsModel<CharacterBagDescription> get_OwnedCharacterBagsSkins() { }

	[CompilerGenerated]
	public IOwnedItemsModel<CharacterBodyDescription> get_OwnedCharacterBodiesSkins() { }

	[CompilerGenerated]
	public IOwnedItemsModel<CharacterFBodyDescription> get_OwnedCharacterFBodiesSkins() { }

	[CompilerGenerated]
	public IOwnedItemsModel<CharacterKeychainDescription> get_OwnedCharacterKeychainsSkins() { }

	[CompilerGenerated]
	public IOwnedItemsModel<CharacterMaskDescription> get_OwnedCharacterMasksSkins() { }

	[CompilerGenerated]
	public IOwnedItemsModel<EmotionDescription> get_OwnedEmotionsModel() { }

	[CompilerGenerated]
	public IOwnedItemsModel<ShopPackDescription> get_OwnedShopPacks() { }

	[CompilerGenerated]
	public IOwnedItemsModel<WeaponSkinDescription> get_OwnedWeaponSkinsModel() { }

	[CompilerGenerated]
	public PartyVehicleExitModel get_PartyVehicleExitModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_PersonalDisconnectTs() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_PersonalRepositoryEntityId() { }

	[CompilerGenerated]
	public PlayerPingMarkModel get_PingMarkModel() { }

	[CompilerGenerated]
	public PoliceBadgeRepositoryAmountsModel get_PoliceBadgeRepositoryAmountsModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_PoliceBadgeRepositoryEntityId() { }

	[CompilerGenerated]
	public BattleCharacterPoliceCarBreachStateModel get_PoliceCarBreachState() { }

	[CompilerGenerated]
	public IPrimitiveModel<PrisonEnterTypeDescription> get_PrisonEnterType() { }

	[CompilerGenerated]
	public IPrimitiveModel<PartyReadyCheckStatusDescription> get_ReadyCheckStatusModel() { }

	[CompilerGenerated]
	public RealmAssetsValuesModel get_RealmAssetsValues() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_RespawnCooldownEndTs() { }

	[CompilerGenerated]
	public RobberAuthorityModel get_RobberAuthorityModel() { }

	[CompilerGenerated]
	public RoleDeathStreaksModel get_RoleDeathStreaksModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<QuickSlotDescription> get_SelectedWeaponQuickSlotModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<SectorDescription> get_SelfSector() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_SellCryptoExpiringResource() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_SendMessageInChatExpiringResource() { }

	[CompilerGenerated]
	public ShopPackOwnershipModel get_ShopPackOwnership() { }

	[CompilerGenerated]
	public CharacterSpawnedVehicleModel get_SpawnedVehicleModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_SuicideTs() { }

	[CompilerGenerated]
	public AnalyticsTakenCashModel get_TakenCashModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<UserTargetBattleDescription> get_TargetBattleModel() { }

	[CompilerGenerated]
	public TattoosModel get_TattoosModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_TutorialLastStepTs() { }

	[CompilerGenerated]
	public IPrimitiveModel<TutorialStepDescription> get_TutorialStep() { }

	[CompilerGenerated]
	public UnlockedVendorTreeNodesModel get_UnlockedVendorTreeNodes() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_UpgradesHolderCarEntityId() { }

	[CompilerGenerated]
	public UsedTransactionsModel get_UsedTransactionsModel() { }

	[CompilerGenerated]
	public VehicleMapTransformModel get_VehicleMapTransformModel() { }

	[CompilerGenerated]
	public PlayerVehiclesModel get_Vehicles() { }

	[CompilerGenerated]
	public PlayerVehiclesData get_VehiclesData() { }

	[CompilerGenerated]
	public VipModel get_VipModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_WantedPoints() { }

	[CompilerGenerated]
	public WeaponSkinsModel get_WeaponSkinsModel() { }

}

