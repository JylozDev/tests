namespace Models.References.LootObject;

[BinarySerializable]
public class RandomLootObjectDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public LocationSecurityAlarmDescription securityAlarmDescription; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal LocationSecurityAlarmDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Func<LocationSecurityAlarmDescription> <SecurityAlarmDescriptionFunc>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Lazy<HashSet`1<PlayerRoleDescription>> <AvailableForUseRolesLazy>k__BackingField; //Field offset: 0x68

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

	public RandomLootObjectDescription(string id, int index, int entityId, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc) { }

	private RandomLootObjectDescription(string id, int index, int entityId, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc, Lazy<HashSet`1<PlayerRoleDescription>> availableForUseRolesLazy) { }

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
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public LocationSecurityAlarmDescription get_SecurityAlarmDescription() { }

	[CompilerGenerated]
	public Func<LocationSecurityAlarmDescription> get_SecurityAlarmDescriptionFunc() { }

	public static RandomLootObjectDescription New(string id, int index, int entityId, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, LocationSecurityAlarmDescription securityAlarmDescription, HashSet<PlayerRoleDescription> availableForUseRoles = null) { }

}

