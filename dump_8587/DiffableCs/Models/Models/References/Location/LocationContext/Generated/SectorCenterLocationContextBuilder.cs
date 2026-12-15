namespace Models.References.Location.LocationContext.Generated;

public class SectorCenterLocationContextBuilder : ILocationContextBuilder
{

	public SectorCenterLocationContextBuilder() { }

	public override ValueTuple<Int32, ReadOnlyEnum`1<LocationContainerDescription>, ReadOnlyEnum`1<LocationDoorDescription>, ReadOnlyEnum`1<KinematicObjectsControllerEntityDescription>, ReadOnlyEnum`1<BreakableColliderSetDescription>, ReadOnlyEnum`1<LocationSecurityAlarmDescription>, ReadOnlyEnum`1<LocationPanelDescription>, ValueTuple`8<ReadOnlyEnum`1<LocationBuildingDescription>, ReadOnlyEnum`1<LocationMetalDetectorDescription>, ReadOnlyEnum`1<LocationHideObjectDescription>, ReadOnlyEnum`1<LocationNpcDescription>, IReadOnlyList`1<TriggerDescription>, IReadOnlyCollection`1<LocationCargoSellerDescription>, ReadOnlyEnum`1<LocationBollardDescription>, ValueTuple`8<IReadOnlyList`1<LocationClanBattleConquestObjectDescription>, LocationClanBattleConquestObjectDescription, ReadOnlyEnum`1<LocationCargoExchangerDescription>, LocationSettlementCashDescription, IReadOnlyList`1<LocationTattooUnlockDescription>, IReadOnlyList`1<LocationPrisonEscapeDescription>, IReadOnlyList`1<LocationBreakableColliderSetDescription>, ValueTuple`8<ReadOnlyEnum`1<LocationCashLootNodeDescription>, ReadOnlyEnum`1<LocationEventCargoSpawnPointDescription>, IReadOnlyList`1<WaterZoneEntityDescription>, ReadOnlyEnum`1<HoldingCellEntityDescription>, ReadOnlyEnum`1<LocationBuyerDescription>, ReadOnlyEnum`1<LocationBarterTraderDescription>, LocationCopRewardBoxDescription, ValueTuple`8<IReadOnlyList`1<LocationCharacterLaunderingDescription>, IReadOnlyList`1<LocationCashWithdrawalDescription>, IReadOnlyList`1<LocationBankManagerDescription>, ReadOnlyEnum`1<LocationRouletteDescription>, ReadOnlyEnum`1<LocationDefenseBlockDescription>, IReadOnlyDictionary`2<LocationDefenseBlockDescription, Int32[]>, SettlementDatabaseEntitiesDescription, ValueTuple`8<ReadOnlyEnum`1<LocationPointOfInterestDescription>, LocationPersonalRepositoryDescription, LocationPoliceBadgeRepositoryDescription, ReadOnlyEnum`1<LocationLootNodeDescription>, ReadOnlyEnum`1<StaticLootObjectDescription>, ReadOnlyEnum`1<RandomLootObjectDescription>, ReadOnlyEnum`1<LocationLootableObjectGroupDescription>, ValueTuple`4<IReadOnlyList`1<DamageZoneDescription>, IReadOnlyList`1<Int32>, ReadOnlyEnum`1<LocationReplicationGroupDescription>, OrientedPoint[]>>>>>>> Build() { }

	private IReadOnlyList<LocationAccessEntityDescription> BuildAccessEntities() { }

	private ReadOnlyEnum<LocationSecurityAlarmDescription> BuildAlarms() { }

	private ReadOnlyEnum<BreakableColliderSetDescription> BuildBreakableColliders(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms) { }

	private ReadOnlyEnum<LocationBuildingDescription> BuildBuildings(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms, ReadOnlyEnum<LocationPanelDescription> securityPanels, ReadOnlyEnum<LocationContainerDescription> containers, ReadOnlyEnum<LocationDoorDescription> doors, ReadOnlyEnum<KinematicObjectsControllerEntityDescription> kinematicObjectsControllers, ReadOnlyEnum<BreakableColliderSetDescription> breakableCollidersSets, IReadOnlyList<StaticLootObjectDescription> lootObjects, ReadOnlyEnum<LocationHideObjectDescription> hideObjects, IReadOnlyList<LocationNpcDescription> locationNpcs, IReadOnlyList<LocationLootNodeDescription> buildingLootNodes, IReadOnlyList<LocationCumulativeChargerDescription> cumulativeChargers, IReadOnlyList<LocationBuildingGroupLootDescription> groupLoots, IReadOnlyList<LocationStaticCargoDescription> staticCargos, IReadOnlyList<LocationRandomCargoDescription> randomCargos, IReadOnlyList<LocationAccessEntityDescription> accessEntities) { }

	private IReadOnlyList<LocationClanBattleConquestObjectDescription> BuildClanBattleConquestObjects() { }

	private ReadOnlyEnum<LocationContainerDescription> BuildContainers(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms) { }

	private IReadOnlyList<LocationCumulativeChargerDescription> BuildCumulativeChargers() { }

	private ReadOnlyEnum<LocationDoorDescription> BuildDoors(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms) { }

	private IReadOnlyList<LocationBuildingGroupLootDescription> BuildGroupLoots(ReadOnlyEnum<LocationContainerDescription> containers, IReadOnlyList<LocationLootNodeDescription> buildingLootNodes) { }

	private ReadOnlyEnum<LocationHideObjectDescription> BuildHideObjects() { }

	private ReadOnlyEnum<KinematicObjectsControllerEntityDescription> BuildKinematicObjectsControllers() { }

	private IReadOnlyList<LocationLootNodeDescription> BuildLootNodes(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms) { }

	private IReadOnlyList<StaticLootObjectDescription> BuildLootObjects(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms) { }

	private ValueTuple<ReadOnlyEnum`1<LocationNpcDescription>, IReadOnlyList`1<LocationNpcDescription>> BuildNpcs() { }

	private ReadOnlyEnum<LocationPointOfInterestDescription> BuildPointsOfInterest() { }

	private IReadOnlyList<LocationRandomCargoDescription> BuildRandomCargos() { }

	private ReadOnlyEnum<LocationReplicationGroupDescription> BuildReplicationGroups() { }

	private ReadOnlyEnum<LocationPanelDescription> BuildSecurityPanels(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms) { }

	private IReadOnlyList<LocationStaticCargoDescription> BuildStaticCargos() { }

	private IReadOnlyList<TriggerDescription> BuildTriggers() { }

	private IReadOnlyList<WaterZoneEntityDescription> BuildWaterZones() { }

}

