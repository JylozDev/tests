namespace Game.Global.Models;

public class RegionUserModel
{
	private readonly RegionUserClientData _regionUserData; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ClanBattleJoinCooldownModel <ClanBattleJoinCooldownModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly VipModel <VipModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IOwnedItemsModel<ShopPackDescription> <OwnedShopPacks>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ShopPackOwnershipModel <ShopPackOwnership>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly BattlePassAwardsModel <BattlePassAwards>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly PlayerVehiclesModel <Vehicles>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly CoinsModel <CryptoCoinsModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IOwnedItemsModel<CharacterBodyDescription> <OwnedCharacterBodiesSkins>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IOwnedItemsModel<CharacterFBodyDescription> <OwnedCharacterFBodiesSkins>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IOwnedItemsModel<CharacterBagDescription> <OwnedCharacterBagsSkins>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IOwnedItemsModel<CharacterMaskDescription> <OwnedCharacterMasksSkins>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IOwnedItemsModel<CharacterKeychainDescription> <OwnedCharacterKeychainsSkins>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IOwnedItemsModel<WeaponSkinDescription> <OwnedWeaponSkins>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IOwnedItemsModel<EmotionDescription> <OwnedEmotions>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly ExpiringResourceModel <SettlementConnectionExpiringResource>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly ExpiringResourceModel <ShooterConnectionExpiringResource>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly ExpiringResourceModel <SendRequestExpiringResource>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly ReportedPlayersModel <ReportedPlayersModel>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly ReportedSettlementNamesModel <ReportedSettlementNamesModel>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly MailboxModel <MailboxModel>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly ICustomizationModel <CustomizationModel>k__BackingField; //Field offset: 0xC0

	public BattlePassAwardsModel BattlePassAwards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int BeforePrisonFirstWordIndex
	{
		 get { } //Length: 100
	}

	public int BeforePrisonRealmId
	{
		 get { } //Length: 91
	}

	public int BeforePrisonSecondWordIndex
	{
		 get { } //Length: 100
	}

	public bool ChangePlotAddressIsActive
	{
		 get { } //Length: 91
	}

	public ClanBattleJoinCooldownModel ClanBattleJoinCooldownModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CoinsModel CryptoCoinsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ICustomizationModel CustomizationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool EosIsRequesting
	{
		 get { } //Length: 91
	}

	public string EosProductUserId
	{
		 get { } //Length: 91
	}

	public long EosSetProductUserIdCooldownEndTs
	{
		 get { } //Length: 91
	}

	public int FirstWordIndex
	{
		 get { } //Length: 97
	}

	public bool HasOwnedSettlements
	{
		 get { } //Length: 95
	}

	public bool HasSettlementVehicleLootLifetimeEndTs
	{
		 get { } //Length: 158
	}

	public bool HasVehicle
	{
		 get { } //Length: 88
	}

	public bool IsDebtPaid
	{
		 get { } //Length: 91
	}

	public bool IsInPrison
	{
		 get { } //Length: 88
	}

	public bool IsInRegion
	{
		 get { } //Length: 88
	}

	public bool IsLeavingRegion
	{
		 get { } //Length: 88
	}

	public bool IsRealmInfoSubscribed
	{
		 get { } //Length: 91
	}

	public bool IsRealmSessionConvertedToYears
	{
		 get { } //Length: 91
	}

	public bool IsRequesting
	{
		 get { } //Length: 88
	}

	public MailboxModel MailboxModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long MovePlotToAnotherSettlementCooldownEndTs
	{
		 get { } //Length: 91
	}

	public IOwnedItemsModel<CharacterBagDescription> OwnedCharacterBagsSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IOwnedItemsModel<CharacterBodyDescription> OwnedCharacterBodiesSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IOwnedItemsModel<CharacterFBodyDescription> OwnedCharacterFBodiesSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IOwnedItemsModel<CharacterKeychainDescription> OwnedCharacterKeychainsSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IOwnedItemsModel<CharacterMaskDescription> OwnedCharacterMasksSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IOwnedItemsModel<EmotionDescription> OwnedEmotions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int OwnedSettlementAmount
	{
		 get { } //Length: 89
	}

	public IOwnedItemsModel<ShopPackDescription> OwnedShopPacks
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IOwnedItemsModel<WeaponSkinDescription> OwnedWeaponSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlatformDescription PlatformDescription
	{
		 get { } //Length: 211
	}

	public long PlotRaidLockEndTs
	{
		 get { } //Length: 91
	}

	public int RealmId
	{
		 get { } //Length: 88
	}

	public long RealmStartTs
	{
		 get { } //Length: 88
	}

	public RealmVersion RealmVersion
	{
		 get { } //Length: 211
	}

	public long RegionTsOffset
	{
		 get { } //Length: 88
	}

	public ReportedPlayersModel ReportedPlayersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReportedSettlementNamesModel ReportedSettlementNamesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int SecondWordIndex
	{
		 get { } //Length: 97
	}

	public ExpiringResourceModel SendRequestExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel SettlementConnectionExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel ShooterConnectionExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShopPackOwnershipModel ShopPackOwnership
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long SuicideTs
	{
		 get { } //Length: 82
	}

	public UserTargetBattleDescription TargetBattle
	{
		 get { } //Length: 211
	}

	public int TransactionsTotalUsd
	{
		 get { } //Length: 81
	}

	public TutorialStepDescription TutorialStep
	{
		 get { } //Length: 211
	}

	public PlayerVehiclesModel Vehicles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VipModel VipModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RegionUserModel(RegionUserClientData regionUserData, INow now) { }

	[CompilerGenerated]
	public BattlePassAwardsModel get_BattlePassAwards() { }

	public int get_BeforePrisonFirstWordIndex() { }

	public int get_BeforePrisonRealmId() { }

	public int get_BeforePrisonSecondWordIndex() { }

	public bool get_ChangePlotAddressIsActive() { }

	[CompilerGenerated]
	public ClanBattleJoinCooldownModel get_ClanBattleJoinCooldownModel() { }

	[CompilerGenerated]
	public CoinsModel get_CryptoCoinsModel() { }

	[CompilerGenerated]
	public ICustomizationModel get_CustomizationModel() { }

	public bool get_EosIsRequesting() { }

	public string get_EosProductUserId() { }

	public long get_EosSetProductUserIdCooldownEndTs() { }

	public int get_FirstWordIndex() { }

	public bool get_HasOwnedSettlements() { }

	public bool get_HasSettlementVehicleLootLifetimeEndTs() { }

	public bool get_HasVehicle() { }

	public bool get_IsDebtPaid() { }

	public bool get_IsInPrison() { }

	public bool get_IsInRegion() { }

	public bool get_IsLeavingRegion() { }

	public bool get_IsRealmInfoSubscribed() { }

	public bool get_IsRealmSessionConvertedToYears() { }

	public bool get_IsRequesting() { }

	[CompilerGenerated]
	public MailboxModel get_MailboxModel() { }

	public long get_MovePlotToAnotherSettlementCooldownEndTs() { }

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
	public IOwnedItemsModel<EmotionDescription> get_OwnedEmotions() { }

	public int get_OwnedSettlementAmount() { }

	[CompilerGenerated]
	public IOwnedItemsModel<ShopPackDescription> get_OwnedShopPacks() { }

	[CompilerGenerated]
	public IOwnedItemsModel<WeaponSkinDescription> get_OwnedWeaponSkins() { }

	public PlatformDescription get_PlatformDescription() { }

	public long get_PlotRaidLockEndTs() { }

	public int get_RealmId() { }

	public long get_RealmStartTs() { }

	public RealmVersion get_RealmVersion() { }

	public long get_RegionTsOffset() { }

	[CompilerGenerated]
	public ReportedPlayersModel get_ReportedPlayersModel() { }

	[CompilerGenerated]
	public ReportedSettlementNamesModel get_ReportedSettlementNamesModel() { }

	public int get_SecondWordIndex() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_SendRequestExpiringResource() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_SettlementConnectionExpiringResource() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_ShooterConnectionExpiringResource() { }

	[CompilerGenerated]
	public ShopPackOwnershipModel get_ShopPackOwnership() { }

	public long get_SuicideTs() { }

	public UserTargetBattleDescription get_TargetBattle() { }

	public int get_TransactionsTotalUsd() { }

	public TutorialStepDescription get_TutorialStep() { }

	[CompilerGenerated]
	public PlayerVehiclesModel get_Vehicles() { }

	[CompilerGenerated]
	public VipModel get_VipModel() { }

	public ValueCollection<Int32, OwnedSettlementData> GetOwnedSettlementData() { }

}

