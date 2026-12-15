namespace Models.References.Location;

[BinarySerializable]
public class LocationCopPointDescription : IEquatable<LocationCopPointDescription>
{
	[CompilerGenerated]
	private readonly bool <IsAvailable>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <ChangeRolePoint>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <CarSpawnerEntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <HelicopterSpawnerEntityId>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <AfterDeathPoints>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x48

	public IReadOnlyList<OrientedPoint> AfterDeathPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int CarSpawnerEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Vector3 ChangeRolePoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public int HelicopterSpawnerEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public bool IsAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LocationCopPointDescription(bool IsAvailable, Vector3 ChangeRolePoint, int CarSpawnerEntityId, int HelicopterSpawnerEntityId, IReadOnlyList<OrientedPoint> AfterDeathPoints, int EntityId, Vector3 InteractPoint, InteractDescription InteractDescription, HashSet<PhysicsBodyId> InteractIgnoreStaticBodies) { }

	[CompilerGenerated]
	protected LocationCopPointDescription(LocationCopPointDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationCopPointDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out bool IsAvailable, out Vector3 ChangeRolePoint, out int CarSpawnerEntityId, out int HelicopterSpawnerEntityId, out IReadOnlyList<OrientedPoint>& AfterDeathPoints, out int EntityId, out Vector3 InteractPoint, out InteractDescription InteractDescription, out HashSet<PhysicsBodyId>& InteractIgnoreStaticBodies) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationCopPointDescription other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_AfterDeathPoints() { }

	[CompilerGenerated]
	public int get_CarSpawnerEntityId() { }

	[CompilerGenerated]
	public Vector3 get_ChangeRolePoint() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_HelicopterSpawnerEntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public bool get_IsAvailable() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationCopPointDescription left, LocationCopPointDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationCopPointDescription left, LocationCopPointDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_AfterDeathPoints(IReadOnlyList<OrientedPoint> value) { }

	[CompilerGenerated]
	public void set_CarSpawnerEntityId(int value) { }

	[CompilerGenerated]
	public void set_ChangeRolePoint(Vector3 value) { }

	[CompilerGenerated]
	public void set_EntityId(int value) { }

	[CompilerGenerated]
	public void set_HelicopterSpawnerEntityId(int value) { }

	[CompilerGenerated]
	public void set_InteractDescription(InteractDescription value) { }

	[CompilerGenerated]
	public void set_InteractIgnoreStaticBodies(HashSet<PhysicsBodyId> value) { }

	[CompilerGenerated]
	public void set_InteractPoint(Vector3 value) { }

	[CompilerGenerated]
	public void set_IsAvailable(bool value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

