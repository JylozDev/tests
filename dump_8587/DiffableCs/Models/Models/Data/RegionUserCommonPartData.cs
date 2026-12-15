namespace Models.Data;

public class RegionUserCommonPartData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UserClanRequestSlotDescription, RegionUserClanRequestData> <>9__0_0; //Field offset: 0x8
		public static Func<Int32, OwnedSettlementData> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal RegionUserClanRequestData <.ctor>b__0_0(UserClanRequestSlotDescription _) { }

		internal OwnedSettlementData <.ctor>b__0_1(int _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsInRegion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsLeavingRegion>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsJoiningRealm>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <RealmId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<RealmTypeDescription> <RealmType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<LeaveRealmReasonDescription> <LeaveRealmReason>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly RealmNameData <RealmName>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <RealmStartTs>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<RealmVersion> <RealmVersion>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsInPrison>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CryptoCoins>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Coins>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <BankAccount>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly CustomizationData <Customization>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly OwnedCharacterSkinsData <OwnedCharacterSkins>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly PlayerVehiclesData <Vehicles>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly PrimitiveData<Int64> <SuicideTs>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IPrimitiveData<SectorDescription> <SelfSector>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IPrimitiveData<SettlementDescription> <SelfSettlement>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IPrimitiveData<PlotSlotDescription> <PlotSlot>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IPrimitiveData<UserTargetBattleDescription> <TargetBattle>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsCreatingClan>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanJoinTypeDescription> <ClanJoinType>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsLeavingClan>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly RegionUserClanData <UserClan>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly ReferenceMapData<UserClanRequestSlotDescription, RegionUserClanRequestData> <ClanRequests>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <MovePlotToAnotherSettlementCooldownEndTs>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <CreateClanCooldownTs>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <JoinClanCooldownTs>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <ChangePlotAddressIsActive>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly IPrimitiveData<SectorDescription> <ChangePlotAddressSector>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IPrimitiveData<SettlementDescription> <ChangePlotAddressSettlement>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ChangePlotAddressSpotIndex>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IPrimitiveData<SectorDescription> <BuyingSettlementSector>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly IPrimitiveData<SettlementDescription> <BuyingSettlement>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <BuyingSettlementName>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly DictionaryData<Int32, OwnedSettlementData> <OwnedSettlements>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly EmotionsData <Emotions>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly WeaponSkinsData <WeaponSkins>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly TattoosData <TattoosData>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ImprisonmentYears>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ClaimedImprisonmentYears>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <BeforePrisonRealmId>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly RealmNameData <BeforePrisonRealmName>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsRealmSessionConvertedToYears>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly IPrimitiveData<TutorialStepDescription> <TutorialStep>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsDebtPaid>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsDebtImprisonmentYearsBonusUsed>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PlotRaidLockEndTs>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <EOSProductUserId>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly ISetData<ReliableNotificationDescription> <ReliableNotifications>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly SetData<ShopPackDescription> <ShopPacks>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <VipEndTs>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly MailboxData <Mailbox>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly AchievementsData <Achievements>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly UsedTransactionsData <UsedTransactions>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly BattlePassPointsData <BattlePassPoints>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly BattlePassesData <BattlePasses>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly TransactionsTotalUsdData <TransactionsTotalUsd>k__BackingField; //Field offset: 0x1F0

	public AchievementsData Achievements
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

	public IPrimitiveData<Int32> BeforePrisonRealmId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RealmNameData BeforePrisonRealmName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<SettlementDescription> BuyingSettlement
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> BuyingSettlementName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<SectorDescription> BuyingSettlementSector
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> ChangePlotAddressIsActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<SectorDescription> ChangePlotAddressSector
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<SettlementDescription> ChangePlotAddressSettlement
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ChangePlotAddressSpotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ClaimedImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<ClanJoinTypeDescription> ClanJoinType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<UserClanRequestSlotDescription, RegionUserClanRequestData> ClanRequests
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> Coins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> CreateClanCooldownTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> CryptoCoins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CustomizationData Customization
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EmotionsData Emotions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> EOSProductUserId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsCreatingClan
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsDebtImprisonmentYearsBonusUsed
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsDebtPaid
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsInPrison
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsInRegion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsJoiningRealm
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsLeavingClan
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsLeavingRegion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsRealmSessionConvertedToYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> JoinClanCooldownTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<LeaveRealmReasonDescription> LeaveRealmReason
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailboxData Mailbox
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> MovePlotToAnotherSettlementCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public OwnedCharacterSkinsData OwnedCharacterSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DictionaryData<Int32, OwnedSettlementData> OwnedSettlements
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> PlotRaidLockEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<PlotSlotDescription> PlotSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> RealmId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmNameData RealmName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> RealmStartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<RealmTypeDescription> RealmType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<RealmVersion> RealmVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ISetData<ReliableNotificationDescription> ReliableNotifications
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<SectorDescription> SelfSector
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<SettlementDescription> SelfSettlement
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SetData<ShopPackDescription> ShopPacks
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PrimitiveData<Int64> SuicideTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<UserTargetBattleDescription> TargetBattle
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TattoosData TattoosData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TransactionsTotalUsdData TransactionsTotalUsd
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<TutorialStepDescription> TutorialStep
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UsedTransactionsData UsedTransactions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionUserClanData UserClan
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerVehiclesData Vehicles
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> VipEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WeaponSkinsData WeaponSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionUserCommonPartData() { }

	[CompilerGenerated]
	public AchievementsData get_Achievements() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_BankAccount() { }

	[CompilerGenerated]
	public BattlePassesData get_BattlePasses() { }

	[CompilerGenerated]
	public BattlePassPointsData get_BattlePassPoints() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_BeforePrisonRealmId() { }

	[CompilerGenerated]
	public RealmNameData get_BeforePrisonRealmName() { }

	[CompilerGenerated]
	public IPrimitiveData<SettlementDescription> get_BuyingSettlement() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_BuyingSettlementName() { }

	[CompilerGenerated]
	public IPrimitiveData<SectorDescription> get_BuyingSettlementSector() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_ChangePlotAddressIsActive() { }

	[CompilerGenerated]
	public IPrimitiveData<SectorDescription> get_ChangePlotAddressSector() { }

	[CompilerGenerated]
	public IPrimitiveData<SettlementDescription> get_ChangePlotAddressSettlement() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ChangePlotAddressSpotIndex() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ClaimedImprisonmentYears() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanJoinTypeDescription> get_ClanJoinType() { }

	[CompilerGenerated]
	public ReferenceMapData<UserClanRequestSlotDescription, RegionUserClanRequestData> get_ClanRequests() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Coins() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_CreateClanCooldownTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CryptoCoins() { }

	[CompilerGenerated]
	public CustomizationData get_Customization() { }

	[CompilerGenerated]
	public EmotionsData get_Emotions() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_EOSProductUserId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ImprisonmentYears() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsCreatingClan() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsDebtImprisonmentYearsBonusUsed() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsDebtPaid() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsInPrison() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsInRegion() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsJoiningRealm() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsLeavingClan() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsLeavingRegion() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsRealmSessionConvertedToYears() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_JoinClanCooldownTs() { }

	[CompilerGenerated]
	public IPrimitiveData<LeaveRealmReasonDescription> get_LeaveRealmReason() { }

	[CompilerGenerated]
	public MailboxData get_Mailbox() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_MovePlotToAnotherSettlementCooldownEndTs() { }

	[CompilerGenerated]
	public OwnedCharacterSkinsData get_OwnedCharacterSkins() { }

	[CompilerGenerated]
	public DictionaryData<Int32, OwnedSettlementData> get_OwnedSettlements() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PlotRaidLockEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<PlotSlotDescription> get_PlotSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_RealmId() { }

	[CompilerGenerated]
	public RealmNameData get_RealmName() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_RealmStartTs() { }

	[CompilerGenerated]
	public IPrimitiveData<RealmTypeDescription> get_RealmType() { }

	[CompilerGenerated]
	public IPrimitiveData<RealmVersion> get_RealmVersion() { }

	[CompilerGenerated]
	public ISetData<ReliableNotificationDescription> get_ReliableNotifications() { }

	[CompilerGenerated]
	public IPrimitiveData<SectorDescription> get_SelfSector() { }

	[CompilerGenerated]
	public IPrimitiveData<SettlementDescription> get_SelfSettlement() { }

	[CompilerGenerated]
	public SetData<ShopPackDescription> get_ShopPacks() { }

	[CompilerGenerated]
	public PrimitiveData<Int64> get_SuicideTs() { }

	[CompilerGenerated]
	public IPrimitiveData<UserTargetBattleDescription> get_TargetBattle() { }

	[CompilerGenerated]
	public TattoosData get_TattoosData() { }

	[CompilerGenerated]
	public TransactionsTotalUsdData get_TransactionsTotalUsd() { }

	[CompilerGenerated]
	public IPrimitiveData<TutorialStepDescription> get_TutorialStep() { }

	[CompilerGenerated]
	public UsedTransactionsData get_UsedTransactions() { }

	[CompilerGenerated]
	public RegionUserClanData get_UserClan() { }

	[CompilerGenerated]
	public PlayerVehiclesData get_Vehicles() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_VipEndTs() { }

	[CompilerGenerated]
	public WeaponSkinsData get_WeaponSkins() { }

}

