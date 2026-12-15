namespace Models.References.Location;

public class ComputedLocationDescription
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LocationContainerDescription, Boolean> <>9__0_0; //Field offset: 0x8
		public static Func<LocationBuildingDescription, Boolean> <>9__0_1; //Field offset: 0x10
		public static Func<LocationBuildingDescription, Boolean> <>9__0_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__0_0(LocationContainerDescription item) { }

		internal bool <.ctor>b__0_1(LocationBuildingDescription building) { }

		internal bool <.ctor>b__0_2(LocationBuildingDescription building) { }

	}

	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationAccessEntityDescription> <AccessEntities>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationAccessEntityDescription> <AccessEntitiesByLockedEntityIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Dictionary<LocationAccessEntityDescription, Int32> <LockedEntityIdsByAccessEntities>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationBuildingDescription> <BuildingsByEntityIds>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationBuildingDescription> <BuildingsByBuildingEntityId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationLootableObjectGroupDescription> <LootableObjectGroupsByEntityIds>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Dictionary<Int32, Int32> <GroupEntityIdByMemberEntityId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationContainerDescription> <ContainersByEntityId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationDoorDescription> <DoorsByEntityId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Dictionary<Int32, BreakableColliderSetDescription> <BreakableColliderSetsByEntityId>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationMetalDetectorDescription> <MetalDetectorsByEntityId>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationHideObjectDescription> <HideObjectsByEntityId>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationCargoSellerDescription> <CargoSellersByEntityId>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationBollardDescription> <BollardsByKinematicObjectEntityId>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly Dictionary<Int32, KinematicObjectsControllerEntityDescription> <KinematicObjectsControllersByEntityId>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly Dictionary<Int32, String> <SettlementDatabaseIdsByKinematicObjectsControllerEntityId>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationCargoExchangerDescription> <CargoExchangersByEntityId>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationBankManagerDescription> <BankManagersByEntityId>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly Dictionary<ClanConquestObjectTypeDescription, LocationClanBattleConquestObjectDescription> <ClanConquestObjectsByType>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly Dictionary<LocationVigilantNpcDescription, LocationNpcDescription> <LocationNpcsByVigilantNpc>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationTattooUnlockDescription> <TattooUnlockDescriptionsByEntityId>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationEventCargoSpawnPointDescription> <LocationEventCargosByEntityId>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly Dictionary<CargoDescription, List`1<LocationEventCargoSpawnPointDescription>> <LocationEventCargosByCargo>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationCashLootNodeDescription> <CashLootNodesByEntityId>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationPointOfInterestDescription> <PointsOfInterestByEntityId>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly Dictionary<Int32, HoldingCellEntityDescription> <HoldingCellsByEntityId>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationBuyerDescription> <BuyersByEntityId>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationBuyerDescription> <BuyersByCashLootNodeEntityId>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationRouletteDescription> <RoulettesByEntityId>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationDefenseBlockDescription> <DefenseBlocksByEntityId>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly Dictionary<Int32, String> <SettlementDatabaseIdsByDefenseBlockEntityId>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationLootNodeDescription> <LootNodesByEntityId>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly Dictionary<Int32, StaticLootObjectDescription> <StaticLootObjectsByEntityId>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly Dictionary<Int32, RandomLootObjectDescription> <RandomLootObjectsByEntityId>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationNpcDescription> <AllNpcs>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationContainerDescription> <EventContainers>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly bool <HasLootableObjectGroups>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly bool <HasAnyLootNodes>k__BackingField; //Field offset: 0x131
	[CompilerGenerated]
	private readonly bool <HasAnyLootObjects>k__BackingField; //Field offset: 0x132
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationReplicationGroupDescription> <ReplicationGroups>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly Dictionary<Int32, LocationReplicationGroupDescription> <ReplicationGroupsByEntityIds>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly Dictionary<Int32, Int32> <ReplicationGroupEntityIdByMemberEntityId>k__BackingField; //Field offset: 0x148

	public Dictionary<Int32, LocationAccessEntityDescription> AccessEntities
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, LocationAccessEntityDescription> AccessEntitiesByLockedEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, LocationNpcDescription> AllNpcs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationBankManagerDescription> BankManagersByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationBollardDescription> BollardsByKinematicObjectEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, BreakableColliderSetDescription> BreakableColliderSetsByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, LocationBuildingDescription> BuildingsByBuildingEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, LocationBuildingDescription> BuildingsByEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, LocationBuyerDescription> BuyersByCashLootNodeEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationBuyerDescription> BuyersByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationCargoExchangerDescription> CargoExchangersByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationCargoSellerDescription> CargoSellersByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, LocationCashLootNodeDescription> CashLootNodesByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<ClanConquestObjectTypeDescription, LocationClanBattleConquestObjectDescription> ClanConquestObjectsByType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEnumerable<ClanConquestObjectTypeDescription> ConquestObjectTypes
	{
		 get { } //Length: 71
	}

	public Dictionary<Int32, LocationContainerDescription> ContainersByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, LocationDefenseBlockDescription> DefenseBlocksByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationDoorDescription> DoorsByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<LocationContainerDescription> EventContainers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, Int32> GroupEntityIdByMemberEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasAnyLootNodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasAnyLootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasLootableObjectGroups
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationHideObjectDescription> HideObjectsByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, HoldingCellEntityDescription> HoldingCellsByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, KinematicObjectsControllerEntityDescription> KinematicObjectsControllersByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<CargoDescription, List`1<LocationEventCargoSpawnPointDescription>> LocationEventCargosByCargo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationEventCargoSpawnPointDescription> LocationEventCargosByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<LocationVigilantNpcDescription, LocationNpcDescription> LocationNpcsByVigilantNpc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<LocationAccessEntityDescription, Int32> LockedEntityIdsByAccessEntities
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, LocationLootableObjectGroupDescription> LootableObjectGroupsByEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, LocationLootNodeDescription> LootNodesByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationMetalDetectorDescription> MetalDetectorsByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, LocationPointOfInterestDescription> PointsOfInterestByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, RandomLootObjectDescription> RandomLootObjectsByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, Int32> ReplicationGroupEntityIdByMemberEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationReplicationGroupDescription> ReplicationGroups
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationReplicationGroupDescription> ReplicationGroupsByEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationRouletteDescription> RoulettesByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, String> SettlementDatabaseIdsByDefenseBlockEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, String> SettlementDatabaseIdsByKinematicObjectsControllerEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, StaticLootObjectDescription> StaticLootObjectsByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<Int32, LocationTattooUnlockDescription> TattooUnlockDescriptionsByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ComputedLocationDescription(LocationDescription location) { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationAccessEntityDescription> get_AccessEntities() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationAccessEntityDescription> get_AccessEntitiesByLockedEntityIds() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationNpcDescription> get_AllNpcs() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationBankManagerDescription> get_BankManagersByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationBollardDescription> get_BollardsByKinematicObjectEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, BreakableColliderSetDescription> get_BreakableColliderSetsByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationBuildingDescription> get_BuildingsByBuildingEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationBuildingDescription> get_BuildingsByEntityIds() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationBuyerDescription> get_BuyersByCashLootNodeEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationBuyerDescription> get_BuyersByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationCargoExchangerDescription> get_CargoExchangersByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationCargoSellerDescription> get_CargoSellersByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationCashLootNodeDescription> get_CashLootNodesByEntityId() { }

	[CompilerGenerated]
	public Dictionary<ClanConquestObjectTypeDescription, LocationClanBattleConquestObjectDescription> get_ClanConquestObjectsByType() { }

	public IEnumerable<ClanConquestObjectTypeDescription> get_ConquestObjectTypes() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationContainerDescription> get_ContainersByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationDefenseBlockDescription> get_DefenseBlocksByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationDoorDescription> get_DoorsByEntityId() { }

	[CompilerGenerated]
	public IReadOnlyList<LocationContainerDescription> get_EventContainers() { }

	[CompilerGenerated]
	public Dictionary<Int32, Int32> get_GroupEntityIdByMemberEntityId() { }

	[CompilerGenerated]
	public bool get_HasAnyLootNodes() { }

	[CompilerGenerated]
	public bool get_HasAnyLootObjects() { }

	[CompilerGenerated]
	public bool get_HasLootableObjectGroups() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationHideObjectDescription> get_HideObjectsByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, HoldingCellEntityDescription> get_HoldingCellsByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, KinematicObjectsControllerEntityDescription> get_KinematicObjectsControllersByEntityId() { }

	[CompilerGenerated]
	public Dictionary<CargoDescription, List`1<LocationEventCargoSpawnPointDescription>> get_LocationEventCargosByCargo() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationEventCargoSpawnPointDescription> get_LocationEventCargosByEntityId() { }

	[CompilerGenerated]
	public Dictionary<LocationVigilantNpcDescription, LocationNpcDescription> get_LocationNpcsByVigilantNpc() { }

	[CompilerGenerated]
	public Dictionary<LocationAccessEntityDescription, Int32> get_LockedEntityIdsByAccessEntities() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationLootableObjectGroupDescription> get_LootableObjectGroupsByEntityIds() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationLootNodeDescription> get_LootNodesByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationMetalDetectorDescription> get_MetalDetectorsByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationPointOfInterestDescription> get_PointsOfInterestByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, RandomLootObjectDescription> get_RandomLootObjectsByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, Int32> get_ReplicationGroupEntityIdByMemberEntityId() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationReplicationGroupDescription> get_ReplicationGroups() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationReplicationGroupDescription> get_ReplicationGroupsByEntityIds() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationRouletteDescription> get_RoulettesByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, String> get_SettlementDatabaseIdsByDefenseBlockEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, String> get_SettlementDatabaseIdsByKinematicObjectsControllerEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, StaticLootObjectDescription> get_StaticLootObjectsByEntityId() { }

	[CompilerGenerated]
	public Dictionary<Int32, LocationTattooUnlockDescription> get_TattooUnlockDescriptionsByEntityId() { }

}

