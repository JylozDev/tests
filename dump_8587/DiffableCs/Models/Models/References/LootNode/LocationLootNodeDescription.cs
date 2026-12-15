namespace Models.References.LootNode;

[BinarySerializable]
public class LocationLootNodeDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass46_0
	{
		public LootNodeDescription lootNodeDescription; //Field offset: 0x10
		public LootNodeLootDescription lootDescription; //Field offset: 0x18
		public LocationSecurityAlarmDescription securityAlarmDescription; //Field offset: 0x20

		public <>c__DisplayClass46_0() { }

		internal LootNodeDescription <New>b__0() { }

		internal LootNodeLootDescription <New>b__1() { }

		internal LocationSecurityAlarmDescription <New>b__2() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<LootNodeDescription> <LootNodeDescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<LootNodeLootDescription> <LootNodeLootDescriptionFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Func<LocationSecurityAlarmDescription> <SecurityAlarmDescriptionFunc>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly float <SpawnProbability>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly bool <IsSpawnGuaranteed>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private readonly Lazy<HashSet`1<PlayerRoleDescription>> <AvailableForUseRolesLazy>k__BackingField; //Field offset: 0x80

	public HashSet<PlayerRoleDescription> AvailableForUseRoles
	{
		 get { } //Length: 74
	}

	public Lazy<HashSet`1<PlayerRoleDescription>> AvailableForUseRolesLazy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public bool IsSpawnGuaranteed
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootNodeDescription LootNodeDescription
	{
		 get { } //Length: 37
	}

	public Func<LootNodeDescription> LootNodeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootNodeLootDescription LootNodeLootDescription
	{
		 get { } //Length: 37
	}

	public Func<LootNodeLootDescription> LootNodeLootDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationSecurityAlarmDescription SecurityAlarmDescription
	{
		 get { } //Length: 37
	}

	public Func<LocationSecurityAlarmDescription> SecurityAlarmDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SpawnProbability
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public LocationLootNodeDescription(string id, int index, int entityId, Func<LootNodeDescription> lootNodeDescriptionFunc, Func<LootNodeLootDescription> lootNodeLootDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc, float spawnProbability) { }

	private LocationLootNodeDescription(string id, int index, int entityId, Func<LootNodeDescription> lootNodeDescriptionFunc, Func<LootNodeLootDescription> lootNodeLootDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc, float spawnProbability, Lazy<HashSet`1<PlayerRoleDescription>> availableForUseRolesLazy) { }

	public HashSet<PlayerRoleDescription> get_AvailableForUseRoles() { }

	[CompilerGenerated]
	public Lazy<HashSet`1<PlayerRoleDescription>> get_AvailableForUseRolesLazy() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public bool get_IsSpawnGuaranteed() { }

	public LootNodeDescription get_LootNodeDescription() { }

	[CompilerGenerated]
	public Func<LootNodeDescription> get_LootNodeDescriptionFunc() { }

	public LootNodeLootDescription get_LootNodeLootDescription() { }

	[CompilerGenerated]
	public Func<LootNodeLootDescription> get_LootNodeLootDescriptionFunc() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public LocationSecurityAlarmDescription get_SecurityAlarmDescription() { }

	[CompilerGenerated]
	public Func<LocationSecurityAlarmDescription> get_SecurityAlarmDescriptionFunc() { }

	[CompilerGenerated]
	public float get_SpawnProbability() { }

	public static LocationLootNodeDescription New(string id, int index, int entityId, LootNodeDescription lootNodeDescription, LootNodeLootDescription lootDescription, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, LocationSecurityAlarmDescription securityAlarmDescription, float spawnProbability, HashSet<PlayerRoleDescription> availableForUseRoles = null) { }

}

