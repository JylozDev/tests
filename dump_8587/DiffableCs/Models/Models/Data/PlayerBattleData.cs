namespace Models.Data;

public class PlayerBattleData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CollectionTableSlotDescription, CollectionTableSlotData> <>9__0_0; //Field offset: 0x8
		public static Func<PoliceBadgeDescription, IPrimitiveData`1<Int32>> <>9__0_1; //Field offset: 0x10
		public static Func<PoliceBadgeDescription, IPrimitiveData`1<Int32>> <>9__0_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal CollectionTableSlotData <.ctor>b__0_0(CollectionTableSlotDescription _) { }

		internal IPrimitiveData<Int32> <.ctor>b__0_1(PoliceBadgeDescription _) { }

		internal IPrimitiveData<Int32> <.ctor>b__0_2(PoliceBadgeDescription _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <LastKillTickIndex>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<PartyReadyCheckStatusDescription> <ReadyCheckStatus>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <CopName>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <CopClanTag>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <CopPublicId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly PlayerVehiclesData <Vehicles>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <LastKnockoutTickIndex>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasMark>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <MarkX>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <MarkY>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <MarkZ>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastSpawnVehicleTs>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <PingMarkX>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <PingMarkY>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <PingMarkZ>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PingMarkTs>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveData<PingMarkTypeDescription> <PingMarkType>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> <SettlementCollectionSlots>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SuicideTs>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CryptoCoins>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Coins>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <BankAccount>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsVehicleTrunkEmpty>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsCarUpgradesEmpty>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly IPrimitiveData<QuickSlotDescription> <SelectedWeaponQuickSlot>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <DeathTs>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <KillerName>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <KillerPublicId>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <KillerClanTag>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IPrimitiveData<DeathReasonDescription> <DeathReason>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <MovePlotCooldownEndTs>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IPrimitiveData<VehicleTypeDescription> <VehicleType>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <VehicleX>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <VehicleZ>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsChangingSpot>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly IPrimitiveData<PlotGradeDescription> <PlotGrade>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <GetLocationClanConquestObjectsCooldownEndTs>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly EmotionsData <Emotions>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly WeaponSkinsData <WeaponSkins>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly SetData<ShopPackDescription> <ShopPacks>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly OwnedCharacterSkinsData <OwnedCharacterSkins>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ChangePlotVehicleRequestTs>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ChangePlotVehicleRequestAmount>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SendMessageInChatExpiringResourceTs>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <SendMessageInChatExpiringResourceAmount>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <GetLockedVendorTreeNodesPriceItemsCountExpiringResourceTs>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <GetLockedVendorTreeNodesPriceItemsCountExpiringResourceAmount>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <GetCashItemCountExpiringResourceTs>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <GetCashItemCountExpiringResourceAmount>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <RespawnCooldownEndTs>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly TattoosData <Tattoos>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly CrimesData <Crimes>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ImprisonmentYears>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ClaimedImprisonmentYears>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly IPrimitiveData<PrisonEnterTypeDescription> <PrisonEnterType>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly RealmAssetsValuesData <RealmAssetsValues>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly PrimitiveData<Boolean> <IsRealmSessionConvertedToYears>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <BeforePrisonRealmId>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly IPrimitiveData<RegionClusterDescription> <BeforePrisonRealmCluster>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <BeforePrisonRealmImprisonmentYears>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private readonly ImprisonmentYearsDailyLimitData <ImprisonmentYearsDailyLimit>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private readonly IPrimitiveData<TutorialStepDescription> <TutorialStep>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <TutorialLastStepTs>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <UpgradesHolderCarEntityId>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private readonly IPrimitiveData<CarUpgradesHolderTypeDescription> <CarUpgradesHolderType>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PersonalDisconnectTs>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private readonly IPrimitiveData<SectorDescription> <SelfSector>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private readonly FirstAidCabinetPlayerData <FirstAidCabinets>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CopSalary>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <HoldingCellReleaseTs>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <RobberAuthorityPoints>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private readonly CharacterSpawnedVehicleData <SpawnedVehicleData>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private readonly PrimitiveData<Boolean> <IsCopRewardBoxEmpty>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private readonly PrimitiveData<Int32> <CopRewardBoxEntityId>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private readonly IPrimitiveData<CopPresetDescription> <CopPreset>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private readonly IReferenceMapData<PoliceBadgeDescription, IPrimitiveData`1<Int32>> <BackupInventoryPoliceBadges>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private readonly WantedPointsData <WantedPoints>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <CopCryBuffEndTs>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <CopSirenBuffEndTs>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <CopReinforcementBuffEndTs>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <EOSIsRequesting>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <EOSUpdateRoomTokenCooldownEndTs>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <EOSClientBaseUrl>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <EOSRoomToken>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	private readonly UnlockedVendorTreeNodesData <UnlockedVendorTreeNodes>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private readonly CharacterLaunderingData <CharacterLaundering>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private readonly CashAmountData <RouletteReward>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private readonly PrimitiveData<Int32> <PersonalRepositoryEntityId>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	private readonly PrimitiveData<Int32> <PoliceBadgeRepositoryEntityId>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	private readonly IReferenceMapData<PoliceBadgeDescription, IPrimitiveData`1<Int32>> <PoliceBadgeRepositoryAmounts>k__BackingField; //Field offset: 0x2E8
	[CompilerGenerated]
	private readonly CurrencyExchangeExpiringResourceData <CurrencyExchangeExpiringResource>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <VipEndTs>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	private readonly MailboxData <Mailbox>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <MailboxLastChangeTs>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <CopRecruitingReadyCheckEndTs>k__BackingField; //Field offset: 0x310
	[CompilerGenerated]
	private readonly AchievementsData <Achievements>k__BackingField; //Field offset: 0x318
	[CompilerGenerated]
	private readonly PrimitiveData<Boolean> <IsDebtPaid>k__BackingField; //Field offset: 0x320
	[CompilerGenerated]
	private readonly PrimitiveData<Boolean> <IsDebtImprisonmentYearsBonusUsed>k__BackingField; //Field offset: 0x328
	[CompilerGenerated]
	private readonly UsedTransactionsData <UsedTransactions>k__BackingField; //Field offset: 0x330
	[CompilerGenerated]
	private readonly BattlePassPointsData <BattlePassPoints>k__BackingField; //Field offset: 0x338
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <BattlePassPointsOverflowToggle>k__BackingField; //Field offset: 0x340
	[CompilerGenerated]
	private readonly BattlePassesData <BattlePasses>k__BackingField; //Field offset: 0x348

	public AchievementsData Achievements
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReferenceMapData<PoliceBadgeDescription, IPrimitiveData`1<Int32>> BackupInventoryPoliceBadges
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> BankAccount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePassesData BattlePasses
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePassPointsData BattlePassPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> BattlePassPointsOverflowToggle
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<RegionClusterDescription> BeforePrisonRealmCluster
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> BeforePrisonRealmId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> BeforePrisonRealmImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<CarUpgradesHolderTypeDescription> CarUpgradesHolderType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ChangePlotVehicleRequestAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ChangePlotVehicleRequestTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterLaunderingData CharacterLaundering
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ClaimedImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> Coins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> CopClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> CopCryBuffEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> CopName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<CopPresetDescription> CopPreset
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> CopPublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> CopRecruitingReadyCheckEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> CopReinforcementBuffEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PrimitiveData<Int32> CopRewardBoxEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> CopSalary
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> CopSirenBuffEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CrimesData Crimes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> CryptoCoins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CurrencyExchangeExpiringResourceData CurrencyExchangeExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<DeathReasonDescription> DeathReason
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> DeathTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EmotionsData Emotions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> EOSClientBaseUrl
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> EOSIsRequesting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> EOSRoomToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> EOSUpdateRoomTokenCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public FirstAidCabinetPlayerData FirstAidCabinets
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> GetCashItemCountExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> GetCashItemCountExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> GetLocationClanConquestObjectsCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> GetLockedVendorTreeNodesPriceItemsCountExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> GetLockedVendorTreeNodesPriceItemsCountExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> HasMark
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> HoldingCellReleaseTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ImprisonmentYearsDailyLimitData ImprisonmentYearsDailyLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsCarUpgradesEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsChangingSpot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PrimitiveData<Boolean> IsCopRewardBoxEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PrimitiveData<Boolean> IsDebtImprisonmentYearsBonusUsed
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PrimitiveData<Boolean> IsDebtPaid
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PrimitiveData<Boolean> IsRealmSessionConvertedToYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsVehicleTrunkEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> KillerClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> KillerName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> KillerPublicId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> LastKillTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> LastKnockoutTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> LastSpawnVehicleTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailboxData Mailbox
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> MailboxLastChangeTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> MarkX
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Single> MarkY
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Single> MarkZ
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> MovePlotCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public OwnedCharacterSkinsData OwnedCharacterSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> PersonalDisconnectTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PrimitiveData<Int32> PersonalRepositoryEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> PingMarkTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<PingMarkTypeDescription> PingMarkType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> PingMarkX
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> PingMarkY
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> PingMarkZ
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<PlotGradeDescription> PlotGrade
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReferenceMapData<PoliceBadgeDescription, IPrimitiveData`1<Int32>> PoliceBadgeRepositoryAmounts
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PrimitiveData<Int32> PoliceBadgeRepositoryEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<PrisonEnterTypeDescription> PrisonEnterType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<PartyReadyCheckStatusDescription> ReadyCheckStatus
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmAssetsValuesData RealmAssetsValues
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> RespawnCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> RobberAuthorityPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CashAmountData RouletteReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<QuickSlotDescription> SelectedWeaponQuickSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<SectorDescription> SelfSector
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> SendMessageInChatExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> SendMessageInChatExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> SettlementCollectionSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SetData<ShopPackDescription> ShopPacks
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterSpawnedVehicleData SpawnedVehicleData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> SuicideTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TattoosData Tattoos
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> TutorialLastStepTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<TutorialStepDescription> TutorialStep
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UnlockedVendorTreeNodesData UnlockedVendorTreeNodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> UpgradesHolderCarEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UsedTransactionsData UsedTransactions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerVehiclesData Vehicles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<VehicleTypeDescription> VehicleType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> VehicleX
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> VehicleZ
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> VipEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WantedPointsData WantedPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WeaponSkinsData WeaponSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerBattleData(LocationBoundsModel locationBoundsModel) { }

	[CompilerGenerated]
	public AchievementsData get_Achievements() { }

	[CompilerGenerated]
	public IReferenceMapData<PoliceBadgeDescription, IPrimitiveData`1<Int32>> get_BackupInventoryPoliceBadges() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_BankAccount() { }

	[CompilerGenerated]
	public BattlePassesData get_BattlePasses() { }

	[CompilerGenerated]
	public BattlePassPointsData get_BattlePassPoints() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_BattlePassPointsOverflowToggle() { }

	[CompilerGenerated]
	public IPrimitiveData<RegionClusterDescription> get_BeforePrisonRealmCluster() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_BeforePrisonRealmId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_BeforePrisonRealmImprisonmentYears() { }

	[CompilerGenerated]
	public IPrimitiveData<CarUpgradesHolderTypeDescription> get_CarUpgradesHolderType() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ChangePlotVehicleRequestAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ChangePlotVehicleRequestTs() { }

	[CompilerGenerated]
	public CharacterLaunderingData get_CharacterLaundering() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ClaimedImprisonmentYears() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Coins() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_CopClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_CopCryBuffEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_CopName() { }

	[CompilerGenerated]
	public IPrimitiveData<CopPresetDescription> get_CopPreset() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_CopPublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_CopRecruitingReadyCheckEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_CopReinforcementBuffEndTs() { }

	[CompilerGenerated]
	public PrimitiveData<Int32> get_CopRewardBoxEntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CopSalary() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_CopSirenBuffEndTs() { }

	[CompilerGenerated]
	public CrimesData get_Crimes() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CryptoCoins() { }

	[CompilerGenerated]
	public CurrencyExchangeExpiringResourceData get_CurrencyExchangeExpiringResource() { }

	[CompilerGenerated]
	public IPrimitiveData<DeathReasonDescription> get_DeathReason() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_DeathTs() { }

	[CompilerGenerated]
	public EmotionsData get_Emotions() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_EOSClientBaseUrl() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_EOSIsRequesting() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_EOSRoomToken() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_EOSUpdateRoomTokenCooldownEndTs() { }

	[CompilerGenerated]
	public FirstAidCabinetPlayerData get_FirstAidCabinets() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_GetCashItemCountExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_GetCashItemCountExpiringResourceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_GetLocationClanConquestObjectsCooldownEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_GetLockedVendorTreeNodesPriceItemsCountExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_GetLockedVendorTreeNodesPriceItemsCountExpiringResourceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasMark() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_HoldingCellReleaseTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ImprisonmentYears() { }

	[CompilerGenerated]
	public ImprisonmentYearsDailyLimitData get_ImprisonmentYearsDailyLimit() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsCarUpgradesEmpty() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsChangingSpot() { }

	[CompilerGenerated]
	public PrimitiveData<Boolean> get_IsCopRewardBoxEmpty() { }

	[CompilerGenerated]
	public PrimitiveData<Boolean> get_IsDebtImprisonmentYearsBonusUsed() { }

	[CompilerGenerated]
	public PrimitiveData<Boolean> get_IsDebtPaid() { }

	[CompilerGenerated]
	public PrimitiveData<Boolean> get_IsRealmSessionConvertedToYears() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsVehicleTrunkEmpty() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_KillerClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_KillerName() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_KillerPublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_LastKillTickIndex() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_LastKnockoutTickIndex() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastSpawnVehicleTs() { }

	[CompilerGenerated]
	public MailboxData get_Mailbox() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_MailboxLastChangeTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_MarkX() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_MarkY() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_MarkZ() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_MovePlotCooldownEndTs() { }

	[CompilerGenerated]
	public OwnedCharacterSkinsData get_OwnedCharacterSkins() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PersonalDisconnectTs() { }

	[CompilerGenerated]
	public PrimitiveData<Int32> get_PersonalRepositoryEntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PingMarkTs() { }

	[CompilerGenerated]
	public IPrimitiveData<PingMarkTypeDescription> get_PingMarkType() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_PingMarkX() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_PingMarkY() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_PingMarkZ() { }

	[CompilerGenerated]
	public IPrimitiveData<PlotGradeDescription> get_PlotGrade() { }

	[CompilerGenerated]
	public IReferenceMapData<PoliceBadgeDescription, IPrimitiveData`1<Int32>> get_PoliceBadgeRepositoryAmounts() { }

	[CompilerGenerated]
	public PrimitiveData<Int32> get_PoliceBadgeRepositoryEntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<PrisonEnterTypeDescription> get_PrisonEnterType() { }

	[CompilerGenerated]
	public IPrimitiveData<PartyReadyCheckStatusDescription> get_ReadyCheckStatus() { }

	[CompilerGenerated]
	public RealmAssetsValuesData get_RealmAssetsValues() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_RespawnCooldownEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_RobberAuthorityPoints() { }

	[CompilerGenerated]
	public CashAmountData get_RouletteReward() { }

	[CompilerGenerated]
	public IPrimitiveData<QuickSlotDescription> get_SelectedWeaponQuickSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<SectorDescription> get_SelfSector() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_SendMessageInChatExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SendMessageInChatExpiringResourceTs() { }

	[CompilerGenerated]
	public ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> get_SettlementCollectionSlots() { }

	[CompilerGenerated]
	public SetData<ShopPackDescription> get_ShopPacks() { }

	[CompilerGenerated]
	public CharacterSpawnedVehicleData get_SpawnedVehicleData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SuicideTs() { }

	[CompilerGenerated]
	public TattoosData get_Tattoos() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_TutorialLastStepTs() { }

	[CompilerGenerated]
	public IPrimitiveData<TutorialStepDescription> get_TutorialStep() { }

	[CompilerGenerated]
	public UnlockedVendorTreeNodesData get_UnlockedVendorTreeNodes() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_UpgradesHolderCarEntityId() { }

	[CompilerGenerated]
	public UsedTransactionsData get_UsedTransactions() { }

	[CompilerGenerated]
	public PlayerVehiclesData get_Vehicles() { }

	[CompilerGenerated]
	public IPrimitiveData<VehicleTypeDescription> get_VehicleType() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_VehicleX() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_VehicleZ() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_VipEndTs() { }

	[CompilerGenerated]
	public WantedPointsData get_WantedPoints() { }

	[CompilerGenerated]
	public WeaponSkinsData get_WeaponSkins() { }

}

