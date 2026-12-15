namespace Models.References.Location.LocationVehiclesSpawnPoints;

[BinarySerializable]
public class LocationVehicleSpawnPointDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public VehicleSpawnPointDescription description; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal VehicleSpawnPointDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<VehicleSpawnPointDescription> <DescriptionFunc>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <Slots>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x60

	public VehicleSpawnPointDescription Description
	{
		 get { } //Length: 37
	}

	public Func<VehicleSpawnPointDescription> DescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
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

	public IReadOnlyList<OrientedPoint> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationVehicleSpawnPointDescription(int entityId, Func<VehicleSpawnPointDescription> descriptionFunc, Vector3 position, Quaternion orientation, IReadOnlyList<OrientedPoint> slots, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

	public VehicleSpawnPointDescription get_Description() { }

	[CompilerGenerated]
	public Func<VehicleSpawnPointDescription> get_DescriptionFunc() { }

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

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_Slots() { }

	public static LocationVehicleSpawnPointDescription New(int entityId, VehicleSpawnPointDescription description, Vector3 position, Quaternion orientation, IReadOnlyList<OrientedPoint> slots, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

}

