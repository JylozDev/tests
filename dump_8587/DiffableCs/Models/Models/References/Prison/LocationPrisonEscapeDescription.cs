namespace Models.References.Prison;

[BinarySerializable]
public class LocationPrisonEscapeDescription : IEquatable<LocationPrisonEscapeDescription>
{
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x30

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

	public int Index
	{
		[CompilerGenerated]
		 get { } //Length: 95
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

	public LocationPrisonEscapeDescription(int Index, int EntityId, Vector3 InteractPoint, InteractDescription InteractDescription, HashSet<PhysicsBodyId> InteractIgnoreStaticBodies) { }

	[CompilerGenerated]
	protected LocationPrisonEscapeDescription(LocationPrisonEscapeDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationPrisonEscapeDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int Index, out int EntityId, out Vector3 InteractPoint, out InteractDescription InteractDescription, out HashSet<PhysicsBodyId>& InteractIgnoreStaticBodies) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationPrisonEscapeDescription other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_Index() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationPrisonEscapeDescription left, LocationPrisonEscapeDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationPrisonEscapeDescription left, LocationPrisonEscapeDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_EntityId(int value) { }

	[CompilerGenerated]
	public void set_Index(int value) { }

	[CompilerGenerated]
	public void set_InteractDescription(InteractDescription value) { }

	[CompilerGenerated]
	public void set_InteractIgnoreStaticBodies(HashSet<PhysicsBodyId> value) { }

	[CompilerGenerated]
	public void set_InteractPoint(Vector3 value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

