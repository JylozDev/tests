namespace Models.References.LootObject;

[BinarySerializable]
public class StaticLootObjectDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		public LootObjectItemDescription lootObjectItemDescription; //Field offset: 0x10
		public LocationSecurityAlarmDescription securityAlarmDescription; //Field offset: 0x18

		public <>c__DisplayClass35_0() { }

		internal LootObjectItemDescription <New>b__0() { }

		internal LocationSecurityAlarmDescription <New>b__1() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<LootObjectItemDescription> <LootObjectItemDescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Func<LocationSecurityAlarmDescription> <SecurityAlarmDescriptionFunc>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Lazy<HashSet`1<PlayerRoleDescription>> <AvailableForUseRolesLazy>k__BackingField; //Field offset: 0x70

	public HashSet<PlayerRoleDescription> AvailableForUseRoles
	{
		 get { } //Length: 71
	}

	public Lazy<HashSet`1<PlayerRoleDescription>> AvailableForUseRolesLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public LootObjectItemDescription LootObjectItemDescription
	{
		 get { } //Length: 37
	}

	public Func<LootObjectItemDescription> LootObjectItemDescriptionFunc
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

	public StaticLootObjectDescription(string id, int index, int entityId, Func<LootObjectItemDescription> lootObjectItemDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc) { }

	private StaticLootObjectDescription(string id, int index, int entityId, Func<LootObjectItemDescription> lootObjectItemDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc, Lazy<HashSet`1<PlayerRoleDescription>> availableForUseRolesLazy) { }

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

	public LootObjectItemDescription get_LootObjectItemDescription() { }

	[CompilerGenerated]
	public Func<LootObjectItemDescription> get_LootObjectItemDescriptionFunc() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public LocationSecurityAlarmDescription get_SecurityAlarmDescription() { }

	[CompilerGenerated]
	public Func<LocationSecurityAlarmDescription> get_SecurityAlarmDescriptionFunc() { }

	public static StaticLootObjectDescription New(string id, int index, int entityId, LootObjectItemDescription lootObjectItemDescription, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, LocationSecurityAlarmDescription securityAlarmDescription, HashSet<PlayerRoleDescription> availableForUseRoles = null) { }

}

