namespace Models.References.Building;

[BinarySerializable]
public class LocationBuildingDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass115_0
	{
		public BuildingTypeDescription type; //Field offset: 0x10
		public LocationSecurityAlarmDescription securityAlarm; //Field offset: 0x18
		public LocationPanelDescription securityPanel; //Field offset: 0x20

		public <>c__DisplayClass115_0() { }

		internal BuildingTypeDescription <New>b__0() { }

		internal LocationSecurityAlarmDescription <New>b__1() { }

		internal LocationPanelDescription <New>b__2() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<BuildingTypeDescription> <TypeFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Region>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Vector3 <SpawnPoint>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3 <SpawnOrientation>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly OrientedPoint[] <VehicleSpawnPoints>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly long <ResetTime>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Func<LocationSecurityAlarmDescription> <SecurityAlarmFunc>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Func<LocationPanelDescription> <SecurityPanelFunc>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<LocationContainerDescription>> <ContainersLazy>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<LocationDoorDescription>> <DoorsLazy>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<KinematicObjectsControllerEntityDescription>> <KinematicObjectsControllersLazy>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<BreakableColliderSetDescription>> <BreakableColliderSetsLazy>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<LocationBuildingGroupLootDescription>> <GroupLootDescriptionsLazy>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationCopEquipBoxDescription> <CopEquipBoxes>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly ReadOnlyEnum<RandomLootObjectDescription> <RandomLootObjects>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly ReadOnlyEnum<StaticLootObjectDescription> <StaticLootObjects>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationCameraDescription> <Cameras>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<LocationHideObjectDescription>> <HideObjectsLazy>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationNpcDescription> <Npcs>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationLootNodeDescription> <LootNodes>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationCumulativeChargerDescription> <CumulativeChargers>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationStaticCargoDescription> <StaticCargos>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationRandomCargoDescription> <RandomCargos>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationAccessEntityDescription> <AccessEntities>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly SafeDoorDescription <SafeDoor>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly SafeClosePanelDescription <SafeClosePanel>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly AABB <Aabb>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<Int32, LocationAccessEntityDescription>> <AccessEntitiesByLockedEntityIdsLazy>k__BackingField; //Field offset: 0x128

	public AABB Aabb
	{
		[CompilerGenerated]
		 get { } //Length: 27
	}

	public ReadOnlyEnum<LocationAccessEntityDescription> AccessEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<Int32, LocationAccessEntityDescription> AccessEntitiesByLockedEntityIds
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyDictionary`2<Int32, LocationAccessEntityDescription>> AccessEntitiesByLockedEntityIdsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<BreakableColliderSetDescription> BreakableColliderSets
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyList`1<BreakableColliderSetDescription>> BreakableColliderSetsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationCameraDescription> Cameras
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<LocationContainerDescription> Containers
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyList`1<LocationContainerDescription>> ContainersLazy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationCopEquipBoxDescription> CopEquipBoxes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationCumulativeChargerDescription> CumulativeChargers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<LocationDoorDescription> Doors
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyList`1<LocationDoorDescription>> DoorsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IReadOnlyList<LocationBuildingGroupLootDescription> GroupLootDescriptions
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyList`1<LocationBuildingGroupLootDescription>> GroupLootDescriptionsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasSafeClosePanel
	{
		 get { } //Length: 12
	}

	public bool HasSafeDoor
	{
		 get { } //Length: 12
	}

	public IReadOnlyList<LocationHideObjectDescription> HideObjects
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyList`1<LocationHideObjectDescription>> HideObjectsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<KinematicObjectsControllerEntityDescription> KinematicObjectsControllers
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyList`1<KinematicObjectsControllerEntityDescription>> KinematicObjectsControllersLazy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationLootNodeDescription> LootNodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<LocationNpcDescription> Npcs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public ReadOnlyEnum<LocationRandomCargoDescription> RandomCargos
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<RandomLootObjectDescription> RandomLootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<OBB> Region
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ResetTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SafeClosePanelDescription SafeClosePanel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SafeDoorDescription SafeDoor
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationSecurityAlarmDescription SecurityAlarm
	{
		 get { } //Length: 37
	}

	public Func<LocationSecurityAlarmDescription> SecurityAlarmFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationPanelDescription SecurityPanel
	{
		 get { } //Length: 37
	}

	public Func<LocationPanelDescription> SecurityPanelFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 SpawnOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 SpawnPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public ReadOnlyEnum<LocationStaticCargoDescription> StaticCargos
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyEnum<StaticLootObjectDescription> StaticLootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BuildingTypeDescription Type
	{
		 get { } //Length: 37
	}

	public Func<BuildingTypeDescription> TypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OrientedPoint[] VehicleSpawnPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationBuildingDescription(string id, int index, int entityId, Func<BuildingTypeDescription> typeFunc, Vector3 position, IReadOnlyList<OBB> region, Vector3 spawnPoint, Vector3 spawnOrientation, OrientedPoint[] vehicleSpawnPoints, long resetTime, Func<LocationSecurityAlarmDescription> securityAlarmFunc, Func<LocationPanelDescription> securityPanelFunc, Lazy<IReadOnlyList`1<LocationContainerDescription>> containersLazy, Lazy<IReadOnlyList`1<LocationDoorDescription>> doorsLazy, Lazy<IReadOnlyList`1<KinematicObjectsControllerEntityDescription>> kinematicObjectsControllersLazy, Lazy<IReadOnlyList`1<BreakableColliderSetDescription>> breakableColliderSetsLazy, ReadOnlyEnum<RandomLootObjectDescription> randomLootObjects, ReadOnlyEnum<StaticLootObjectDescription> staticLootObjects, ReadOnlyEnum<LocationCameraDescription> cameras, Lazy<IReadOnlyList`1<LocationHideObjectDescription>> hideObjectsLazy, ReadOnlyEnum<LocationNpcDescription> npcs, ReadOnlyEnum<LocationLootNodeDescription> lootNodes, Lazy<IReadOnlyList`1<LocationBuildingGroupLootDescription>> groupLootDescriptionsLazy, ReadOnlyEnum<LocationCopEquipBoxDescription> copEquipBoxes, ReadOnlyEnum<LocationStaticCargoDescription> staticCargos, ReadOnlyEnum<LocationRandomCargoDescription> randomCargos, SafeDoorDescription safeDoor, SafeClosePanelDescription safeClosePanel, ReadOnlyEnum<LocationCumulativeChargerDescription> cumulativeChargers, ReadOnlyEnum<LocationAccessEntityDescription> accessEntities, Lazy<IReadOnlyDictionary`2<Int32, LocationAccessEntityDescription>> accessEntitiesByLockedEntityIdsLazy) { }

	[CompilerGenerated]
	public AABB get_Aabb() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationAccessEntityDescription> get_AccessEntities() { }

	public IReadOnlyDictionary<Int32, LocationAccessEntityDescription> get_AccessEntitiesByLockedEntityIds() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<Int32, LocationAccessEntityDescription>> get_AccessEntitiesByLockedEntityIdsLazy() { }

	public IReadOnlyList<BreakableColliderSetDescription> get_BreakableColliderSets() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<BreakableColliderSetDescription>> get_BreakableColliderSetsLazy() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationCameraDescription> get_Cameras() { }

	public IReadOnlyList<LocationContainerDescription> get_Containers() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<LocationContainerDescription>> get_ContainersLazy() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationCopEquipBoxDescription> get_CopEquipBoxes() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationCumulativeChargerDescription> get_CumulativeChargers() { }

	public IReadOnlyList<LocationDoorDescription> get_Doors() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<LocationDoorDescription>> get_DoorsLazy() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	public IReadOnlyList<LocationBuildingGroupLootDescription> get_GroupLootDescriptions() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<LocationBuildingGroupLootDescription>> get_GroupLootDescriptionsLazy() { }

	public bool get_HasSafeClosePanel() { }

	public bool get_HasSafeDoor() { }

	public IReadOnlyList<LocationHideObjectDescription> get_HideObjects() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<LocationHideObjectDescription>> get_HideObjectsLazy() { }

	public IReadOnlyList<KinematicObjectsControllerEntityDescription> get_KinematicObjectsControllers() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<KinematicObjectsControllerEntityDescription>> get_KinematicObjectsControllersLazy() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationLootNodeDescription> get_LootNodes() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationNpcDescription> get_Npcs() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationRandomCargoDescription> get_RandomCargos() { }

	[CompilerGenerated]
	public ReadOnlyEnum<RandomLootObjectDescription> get_RandomLootObjects() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Region() { }

	[CompilerGenerated]
	public long get_ResetTime() { }

	[CompilerGenerated]
	public SafeClosePanelDescription get_SafeClosePanel() { }

	[CompilerGenerated]
	public SafeDoorDescription get_SafeDoor() { }

	public LocationSecurityAlarmDescription get_SecurityAlarm() { }

	[CompilerGenerated]
	public Func<LocationSecurityAlarmDescription> get_SecurityAlarmFunc() { }

	public LocationPanelDescription get_SecurityPanel() { }

	[CompilerGenerated]
	public Func<LocationPanelDescription> get_SecurityPanelFunc() { }

	[CompilerGenerated]
	public Vector3 get_SpawnOrientation() { }

	[CompilerGenerated]
	public Vector3 get_SpawnPoint() { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationStaticCargoDescription> get_StaticCargos() { }

	[CompilerGenerated]
	public ReadOnlyEnum<StaticLootObjectDescription> get_StaticLootObjects() { }

	public BuildingTypeDescription get_Type() { }

	[CompilerGenerated]
	public Func<BuildingTypeDescription> get_TypeFunc() { }

	[CompilerGenerated]
	public OrientedPoint[] get_VehicleSpawnPoints() { }

	public static LocationBuildingDescription New(string id, int index, int entityId, BuildingTypeDescription type, Vector3 position, IReadOnlyList<OBB> region, Vector3 spawnPoint, Vector3 spawnOrientation, OrientedPoint[] vehicleSpawnPoints, long resetTime, LocationSecurityAlarmDescription securityAlarm, LocationPanelDescription securityPanel, IReadOnlyList<LocationContainerDescription> containers, IReadOnlyList<LocationDoorDescription> doors, IReadOnlyList<KinematicObjectsControllerEntityDescription> kinematicObjectsControllers, IReadOnlyList<BreakableColliderSetDescription> breakableColliderSets, ReadOnlyEnum<RandomLootObjectDescription> randomLootObjects, ReadOnlyEnum<StaticLootObjectDescription> staticLootObjects, ReadOnlyEnum<LocationCameraDescription> cameras, IReadOnlyList<LocationHideObjectDescription> hideObjects, ReadOnlyEnum<LocationNpcDescription> npcs, ReadOnlyEnum<LocationLootNodeDescription> lootNodes, IReadOnlyList<LocationBuildingGroupLootDescription> groupLootDescriptions, ReadOnlyEnum<LocationCopEquipBoxDescription> copEquipBoxes, ReadOnlyEnum<LocationStaticCargoDescription> staticCargos, ReadOnlyEnum<LocationRandomCargoDescription> randomCargos, SafeDoorDescription safeDoor, SafeClosePanelDescription safeClosePanel, ReadOnlyEnum<LocationCumulativeChargerDescription> cumulativeChargers, ReadOnlyEnum<LocationAccessEntityDescription> accessEntities, IReadOnlyDictionary<Int32, LocationAccessEntityDescription> lockedEntityIdsByAccessEntities) { }

}

