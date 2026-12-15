namespace Models.References.PointOfInterest;

[BinarySerializable]
public class LocationPointOfInterestDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public PointOfInterestDescription pointOfInterestDescription; //Field offset: 0x10

		public <>c__DisplayClass29_0() { }

		internal PointOfInterestDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<PointOfInterestDescription> <PointOfInterestDescriptionFunc>k__BackingField; //Field offset: 0x28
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
	private readonly Lazy<HashSet`1<PlayerRoleDescription>> <AvailableForUseRolesLazy>k__BackingField; //Field offset: 0x68

	public HashSet<PlayerRoleDescription> AvailableForUseRoles
	{
		 get { } //Length: 68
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

	public PointOfInterestDescription PointOfInterestDescription
	{
		 get { } //Length: 37
	}

	public Func<PointOfInterestDescription> PointOfInterestDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationPointOfInterestDescription(string id, int index, int entityId, Func<PointOfInterestDescription> pointOfInterestDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, Lazy<HashSet`1<PlayerRoleDescription>> availableForUseRolesLazy) { }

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

	public PointOfInterestDescription get_PointOfInterestDescription() { }

	[CompilerGenerated]
	public Func<PointOfInterestDescription> get_PointOfInterestDescriptionFunc() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public static LocationPointOfInterestDescription New(string id, int index, int entityId, PointOfInterestDescription pointOfInterestDescription, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, HashSet<PlayerRoleDescription> availableForUseRoles) { }

}

