namespace Models.References.Location;

public class LocationDescription : EnumItem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal BreakableCollidersResetConfig <.cctor>b__267_0() { }

		internal LocationPlotSpotsDescription <.cctor>b__267_1() { }

		internal BreakableCollidersResetConfig <.cctor>b__267_2() { }

		internal BreakableCollidersResetConfig <.cctor>b__267_3() { }

		internal LocationPlotSpotsDescription <.cctor>b__267_4() { }

		internal BreakableCollidersResetConfig <.cctor>b__267_5() { }

		internal BreakableCollidersResetConfig <.cctor>b__267_6() { }

		internal BreakableCollidersResetConfig <.cctor>b__267_7() { }

		internal BreakableCollidersResetConfig <.cctor>b__267_8() { }

		internal BreakableCollidersResetConfig <.cctor>b__267_9() { }

	}

	private static readonly Enum<LocationDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly LocationDescription <Settlement>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly LocationDescription <SectorCenter>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly LocationDescription <Settlement2>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly LocationDescription <Hub>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly LocationDescription <City>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly LocationDescription <Prison>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static readonly LocationDescription <Test>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private static readonly LocationDescription <Blocking>k__BackingField; //Field offset: 0x40
	private readonly Func<LocationPlotSpotsDescription> _plotSpotsPresetsFunc; //Field offset: 0x20
	private readonly Func<BreakableCollidersResetConfig> _breakableCollidersResetConfigFunc; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <StartEntityId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly LocationEntersDescription <Enters>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <StaticGeometryFile>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <RandomStaticGeometryFile>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly PhysicsSceneSettingsDescription <PhysicsSettings>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationContainerDescription> <Containers>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationDoorDescription> <Doors>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ReadOnlyEnum<KinematicObjectsControllerEntityDescription> <KinematicObjectsControllers>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly LocationBorderExitDescription <Exits>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ReadOnlyEnum<BreakableColliderSetDescription> <BreakableCollidersSets>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly ValueTuple<Vector3, Quaternion>[] <BotWithVehiclesTransforms>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly LocationVehicleSpawnDescription <CarSpawnPoints>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly LocationVehicleSpawnDescription <HelicopterSpawnPoints>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly LocationCopPointDescription <CopPoint>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationSecurityAlarmDescription> <SecurityAlarms>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationPanelDescription> <SecurityPanels>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationBuildingDescription> <Buildings>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly LocationSpatialDescription <SpatialProperties>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationMetalDetectorDescription> <MetalDetectors>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationHideObjectDescription> <HideObjects>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationNpcDescription> <NpcDescriptions>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IReadOnlyList<TriggerDescription> <TriggerDescriptions>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly IReadOnlyList<WaterZoneEntityDescription> <WaterZones>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly LocationSettlementCashDescription <SettlementCashDescription>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly bool <IsTest>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly bool <ContainPlots>k__BackingField; //Field offset: 0xF1
	[CompilerGenerated]
	private readonly IReadOnlyCollection<LocationCargoSellerDescription> <CargoSellerDescriptions>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationBollardDescription> <Bollards>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationClanBattleConquestObjectDescription> <ClanBattleConquestObjects>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly LocationClanBattleConquestObjectDescription <SectorLocationClanBattleConquestObject>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationCargoExchangerDescription> <CargoExchangerDescriptions>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly LocationReplicationGridDescription <ReplicationGridDescription>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationTattooUnlockDescription> <LocationTattooUnlockDescriptions>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationPrisonEscapeDescription> <LocationPrisonEscapeDescriptions>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationBreakableColliderSetDescription> <LocationBreakableColliderSets>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly DirtyingLevelSettings <DirtyingLevelSettings>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly bool <IsCustomizationAvailable>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly bool <IsUnique>k__BackingField; //Field offset: 0x149
	[CompilerGenerated]
	private readonly bool <HasDynamicCulling>k__BackingField; //Field offset: 0x14A
	[CompilerGenerated]
	private readonly bool <HasLocationEvents>k__BackingField; //Field offset: 0x14B
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationCashLootNodeDescription> <CashLootNodes>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationPointOfInterestDescription> <PointsOfInterest>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly LocationPersonalRepositoryDescription <PersonalRepository>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly LocationPoliceBadgeRepositoryDescription <PoliceBadgeRepository>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationEventCargoSpawnPointDescription> <LocationEventCargos>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly bool <HasPlayersPersonalTimer>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly bool <HasPlayersCountCheck>k__BackingField; //Field offset: 0x179
	[CompilerGenerated]
	private readonly bool <HasWaterZones>k__BackingField; //Field offset: 0x17A
	[CompilerGenerated]
	private readonly bool <HasDamageZones>k__BackingField; //Field offset: 0x17B
	[CompilerGenerated]
	private readonly bool <HasKillLogs>k__BackingField; //Field offset: 0x17C
	[CompilerGenerated]
	private readonly bool <HasTradersWeaponTierRestriction>k__BackingField; //Field offset: 0x17D
	[CompilerGenerated]
	private readonly ReadOnlyEnum<HoldingCellEntityDescription> <HoldingCells>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationBuyerDescription> <Buyers>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationBarterTraderDescription> <BarterTraders>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly LocationCopRewardBoxDescription <CopRewardBox>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationCharacterLaunderingDescription> <CharacterLaunderers>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationCashWithdrawalDescription> <CashWithdrawals>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationBankManagerDescription> <BankManagers>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationRouletteDescription> <Roulettes>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationDefenseBlockDescription> <DefenseBlocks>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<LocationDefenseBlockDescription, Int32[]> <DefenseBlocksConnectedEntityIds>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly SettlementDatabaseEntitiesDescription <SettlementDatabaseEntities>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly float <LocationSellBonus>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly float <CargoExchangeRevenueBonus>k__BackingField; //Field offset: 0x1DC
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationLootNodeDescription> <LootNodes>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly ReadOnlyEnum<StaticLootObjectDescription> <StaticLootObjects>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly ReadOnlyEnum<RandomLootObjectDescription> <RandomLootObjects>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationLootableObjectGroupDescription> <LootableObjectGroups>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private readonly IReadOnlyList<DamageZoneDescription> <DamageZones>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private readonly LootableObjectGroupResetSettingsDescription <LootableObjectGroupResetSettings>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <RentSignIdBySpotIndex>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationReplicationGroupDescription> <ReplicationGroups>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private readonly OrientedPoint[] <CopRecruitingSpawnPoints>k__BackingField; //Field offset: 0x220

	public IReadOnlyList<LocationBankManagerDescription> BankManagers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationBarterTraderDescription> BarterTraders
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public static LocationDescription Blocking
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public ReadOnlyEnum<LocationBollardDescription> Bollards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ValueTuple<Vector3, Quaternion>[] BotWithVehiclesTransforms
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BreakableCollidersResetConfig BreakableCollidersResetConfig
	{
		 get { } //Length: 37
	}

	public ReadOnlyEnum<BreakableColliderSetDescription> BreakableCollidersSets
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlyEnum<LocationBuildingDescription> Buildings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationBuyerDescription> Buyers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationCargoExchangerDescription> CargoExchangerDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float CargoExchangeRevenueBonus
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public IReadOnlyCollection<LocationCargoSellerDescription> CargoSellerDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationVehicleSpawnDescription CarSpawnPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationCashLootNodeDescription> CashLootNodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<LocationCashWithdrawalDescription> CashWithdrawals
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<LocationCharacterLaunderingDescription> CharacterLaunderers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public static LocationDescription City
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public IReadOnlyList<LocationClanBattleConquestObjectDescription> ClanBattleConquestObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationContainerDescription> Containers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool ContainPlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationCopPointDescription CopPoint
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public OrientedPoint[] CopRecruitingSpawnPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationCopRewardBoxDescription CopRewardBox
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<DamageZoneDescription> DamageZones
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationDefenseBlockDescription> DefenseBlocks
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<LocationDefenseBlockDescription, Int32[]> DefenseBlocksConnectedEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DirtyingLevelSettings DirtyingLevelSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationDoorDescription> Doors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationEntersDescription Enters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static ReadOnlyEnum<LocationDescription> Enum
	{
		 get { } //Length: 78
	}

	public LocationBorderExitDescription Exits
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasBuyers
	{
		 get { } //Length: 77
	}

	public bool HasCargoExchanger
	{
		 get { } //Length: 77
	}

	public bool HasCharacterLaundererCash
	{
		 get { } //Length: 82
	}

	public bool HasDamageZones
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasDynamicCulling
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasHoldingCells
	{
		 get { } //Length: 77
	}

	public bool HasKillLogs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasLocationEvents
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasMoneyLaundering
	{
		 get { } //Length: 99
	}

	public bool HasPlayersCountCheck
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasPlayersPersonalTimer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasRoulette
	{
		 get { } //Length: 77
	}

	public bool HasSettlementCash
	{
		 get { } //Length: 12
	}

	public bool HasTradersWeaponTierRestriction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasWaterZones
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationVehicleSpawnDescription HelicopterSpawnPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationHideObjectDescription> HideObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<HoldingCellEntityDescription> HoldingCells
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public static LocationDescription Hub
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public bool IsCustomizationAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsTest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsUnique
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<LocationBreakableColliderSetDescription> LocationBreakableColliderSets
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationEventCargoSpawnPointDescription> LocationEventCargos
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<LocationPrisonEscapeDescription> LocationPrisonEscapeDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float LocationSellBonus
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public IReadOnlyList<LocationTattooUnlockDescription> LocationTattooUnlockDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LootableObjectGroupResetSettingsDescription LootableObjectGroupResetSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationLootableObjectGroupDescription> LootableObjectGroups
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationLootNodeDescription> LootNodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationMetalDetectorDescription> MetalDetectors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationNpcDescription> NpcDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationPersonalRepositoryDescription PersonalRepository
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PhysicsSceneSettingsDescription PhysicsSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationPlotSpotsDescription PlotSpotsPresets
	{
		 get { } //Length: 29
	}

	public ReadOnlyEnum<LocationPointOfInterestDescription> PointsOfInterest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationPoliceBadgeRepositoryDescription PoliceBadgeRepository
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public static LocationDescription Prison
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public ReadOnlyEnum<RandomLootObjectDescription> RandomLootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string RandomStaticGeometryFile
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int32> RentSignIdBySpotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationReplicationGridDescription ReplicationGridDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationReplicationGroupDescription> ReplicationGroups
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationRouletteDescription> Roulettes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public static LocationDescription SectorCenter
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public LocationClanBattleConquestObjectDescription SectorLocationClanBattleConquestObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationSecurityAlarmDescription> SecurityAlarms
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationPanelDescription> SecurityPanels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public static LocationDescription Settlement
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static LocationDescription Settlement2
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public LocationSettlementCashDescription SettlementCashDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SettlementDatabaseEntitiesDescription SettlementDatabaseEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationSpatialDescription SpatialProperties
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int StartEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string StaticGeometryFile
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlyEnum<StaticLootObjectDescription> StaticLootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public static LocationDescription Test
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public IReadOnlyList<TriggerDescription> TriggerDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<WaterZoneEntityDescription> WaterZones
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static LocationDescription() { }

	private LocationDescription(string id, LocationEntersDescription enters, string staticGeometryFile, string randomStaticGeometryFile, LocationBorderExitDescription exits, PhysicsSceneSettingsDescription physicsSettings, ValueTuple<Vector3, Quaternion>[] botWithVehiclesTransforms, LocationVehicleSpawnDescription carSpawnPoints, LocationCopPointDescription copPoint, ILocationContextBuilder contextBuilder, LocationSpatialDescription spatialProperties, bool isTest, LocationVehicleSpawnDescription helicopterSpawnPoints, bool containPlots, Func<LocationPlotSpotsDescription> plotSpotsPresetsFunc, LocationReplicationGridDescription replicationGridDescription, Func<BreakableCollidersResetConfig> breakableCollidersResetConfigFunc, DirtyingLevelSettings dirtyingLevelSettings, bool isCustomizationAvailable, bool isUnique, bool hasDynamicCulling, bool hasLocationEvents, bool hasPlayersPersonalTimer, bool hasPlayersCountCheck, bool hasWaterZones, bool hasDamageZones, bool hasKillLogs, float locationSellBonus, float cargoExchangeRevenueBonus, LootableObjectGroupResetSettingsDescription lootableObjectGroupResetSettings, bool hasTradersWeaponTierRestrictionRestriction) { }

	[CompilerGenerated]
	public IReadOnlyList<LocationBankManagerDescription> get_BankManagers() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationBarterTraderDescription> get_BarterTraders() { }

	[CompilerGenerated]
	public static LocationDescription get_Blocking() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationBollardDescription> get_Bollards() { }

	[CompilerGenerated]
	public ValueTuple<Vector3, Quaternion>[] get_BotWithVehiclesTransforms() { }

	public BreakableCollidersResetConfig get_BreakableCollidersResetConfig() { }

	[CompilerGenerated]
	public ReadOnlyEnum<BreakableColliderSetDescription> get_BreakableCollidersSets() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationBuildingDescription> get_Buildings() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationBuyerDescription> get_Buyers() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationCargoExchangerDescription> get_CargoExchangerDescriptions() { }

	[CompilerGenerated]
	public float get_CargoExchangeRevenueBonus() { }

	[CompilerGenerated]
	public IReadOnlyCollection<LocationCargoSellerDescription> get_CargoSellerDescriptions() { }

	[CompilerGenerated]
	public LocationVehicleSpawnDescription get_CarSpawnPoints() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationCashLootNodeDescription> get_CashLootNodes() { }

	[CompilerGenerated]
	public IReadOnlyList<LocationCashWithdrawalDescription> get_CashWithdrawals() { }

	[CompilerGenerated]
	public IReadOnlyList<LocationCharacterLaunderingDescription> get_CharacterLaunderers() { }

	[CompilerGenerated]
	public static LocationDescription get_City() { }

	[CompilerGenerated]
	public IReadOnlyList<LocationClanBattleConquestObjectDescription> get_ClanBattleConquestObjects() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationContainerDescription> get_Containers() { }

	[CompilerGenerated]
	public bool get_ContainPlots() { }

	[CompilerGenerated]
	public LocationCopPointDescription get_CopPoint() { }

	[CompilerGenerated]
	public OrientedPoint[] get_CopRecruitingSpawnPoints() { }

	[CompilerGenerated]
	public LocationCopRewardBoxDescription get_CopRewardBox() { }

	[CompilerGenerated]
	public IReadOnlyList<DamageZoneDescription> get_DamageZones() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationDefenseBlockDescription> get_DefenseBlocks() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<LocationDefenseBlockDescription, Int32[]> get_DefenseBlocksConnectedEntityIds() { }

	[CompilerGenerated]
	public DirtyingLevelSettings get_DirtyingLevelSettings() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationDoorDescription> get_Doors() { }

	[CompilerGenerated]
	public LocationEntersDescription get_Enters() { }

	public static ReadOnlyEnum<LocationDescription> get_Enum() { }

	[CompilerGenerated]
	public LocationBorderExitDescription get_Exits() { }

	public bool get_HasBuyers() { }

	public bool get_HasCargoExchanger() { }

	public bool get_HasCharacterLaundererCash() { }

	[CompilerGenerated]
	public bool get_HasDamageZones() { }

	[CompilerGenerated]
	public bool get_HasDynamicCulling() { }

	public bool get_HasHoldingCells() { }

	[CompilerGenerated]
	public bool get_HasKillLogs() { }

	[CompilerGenerated]
	public bool get_HasLocationEvents() { }

	public bool get_HasMoneyLaundering() { }

	[CompilerGenerated]
	public bool get_HasPlayersCountCheck() { }

	[CompilerGenerated]
	public bool get_HasPlayersPersonalTimer() { }

	public bool get_HasRoulette() { }

	public bool get_HasSettlementCash() { }

	[CompilerGenerated]
	public bool get_HasTradersWeaponTierRestriction() { }

	[CompilerGenerated]
	public bool get_HasWaterZones() { }

	[CompilerGenerated]
	public LocationVehicleSpawnDescription get_HelicopterSpawnPoints() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationHideObjectDescription> get_HideObjects() { }

	[CompilerGenerated]
	public ReadOnlyEnum<HoldingCellEntityDescription> get_HoldingCells() { }

	[CompilerGenerated]
	public static LocationDescription get_Hub() { }

	[CompilerGenerated]
	public bool get_IsCustomizationAvailable() { }

	[CompilerGenerated]
	public bool get_IsTest() { }

	[CompilerGenerated]
	public bool get_IsUnique() { }

	[CompilerGenerated]
	public ReadOnlyEnum<KinematicObjectsControllerEntityDescription> get_KinematicObjectsControllers() { }

	[CompilerGenerated]
	public IReadOnlyList<LocationBreakableColliderSetDescription> get_LocationBreakableColliderSets() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationEventCargoSpawnPointDescription> get_LocationEventCargos() { }

	[CompilerGenerated]
	public IReadOnlyList<LocationPrisonEscapeDescription> get_LocationPrisonEscapeDescriptions() { }

	[CompilerGenerated]
	public float get_LocationSellBonus() { }

	[CompilerGenerated]
	public IReadOnlyList<LocationTattooUnlockDescription> get_LocationTattooUnlockDescriptions() { }

	[CompilerGenerated]
	public LootableObjectGroupResetSettingsDescription get_LootableObjectGroupResetSettings() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationLootableObjectGroupDescription> get_LootableObjectGroups() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationLootNodeDescription> get_LootNodes() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationMetalDetectorDescription> get_MetalDetectors() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationNpcDescription> get_NpcDescriptions() { }

	[CompilerGenerated]
	public LocationPersonalRepositoryDescription get_PersonalRepository() { }

	[CompilerGenerated]
	public PhysicsSceneSettingsDescription get_PhysicsSettings() { }

	public LocationPlotSpotsDescription get_PlotSpotsPresets() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationPointOfInterestDescription> get_PointsOfInterest() { }

	[CompilerGenerated]
	public LocationPoliceBadgeRepositoryDescription get_PoliceBadgeRepository() { }

	[CompilerGenerated]
	public static LocationDescription get_Prison() { }

	[CompilerGenerated]
	public ReadOnlyEnum<RandomLootObjectDescription> get_RandomLootObjects() { }

	[CompilerGenerated]
	public string get_RandomStaticGeometryFile() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_RentSignIdBySpotIndex() { }

	[CompilerGenerated]
	public LocationReplicationGridDescription get_ReplicationGridDescription() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationReplicationGroupDescription> get_ReplicationGroups() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationRouletteDescription> get_Roulettes() { }

	[CompilerGenerated]
	public static LocationDescription get_SectorCenter() { }

	[CompilerGenerated]
	public LocationClanBattleConquestObjectDescription get_SectorLocationClanBattleConquestObject() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationSecurityAlarmDescription> get_SecurityAlarms() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationPanelDescription> get_SecurityPanels() { }

	[CompilerGenerated]
	public static LocationDescription get_Settlement() { }

	[CompilerGenerated]
	public static LocationDescription get_Settlement2() { }

	[CompilerGenerated]
	public LocationSettlementCashDescription get_SettlementCashDescription() { }

	[CompilerGenerated]
	public SettlementDatabaseEntitiesDescription get_SettlementDatabaseEntities() { }

	[CompilerGenerated]
	public LocationSpatialDescription get_SpatialProperties() { }

	[CompilerGenerated]
	public int get_StartEntityId() { }

	[CompilerGenerated]
	public string get_StaticGeometryFile() { }

	[CompilerGenerated]
	public ReadOnlyEnum<StaticLootObjectDescription> get_StaticLootObjects() { }

	[CompilerGenerated]
	public static LocationDescription get_Test() { }

	[CompilerGenerated]
	public IReadOnlyList<TriggerDescription> get_TriggerDescriptions() { }

	[CompilerGenerated]
	public IReadOnlyList<WaterZoneEntityDescription> get_WaterZones() { }

}

