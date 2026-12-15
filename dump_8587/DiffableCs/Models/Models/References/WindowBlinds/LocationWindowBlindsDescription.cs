namespace Models.References.WindowBlinds;

public class LocationWindowBlindsDescription : IEquatable<LocationWindowBlindsDescription>
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x20

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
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

	public InteractDescription InteractDescription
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

	public LocationWindowBlindsDescription(int EntityId, Vector3 InteractPoint, InteractDescription InteractDescription) { }

	[CompilerGenerated]
	protected LocationWindowBlindsDescription(LocationWindowBlindsDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationWindowBlindsDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int EntityId, out Vector3 InteractPoint, out InteractDescription InteractDescription) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationWindowBlindsDescription other) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationWindowBlindsDescription left, LocationWindowBlindsDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationWindowBlindsDescription left, LocationWindowBlindsDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_EntityId(int value) { }

	[CompilerGenerated]
	public void set_InteractDescription(InteractDescription value) { }

	[CompilerGenerated]
	public void set_InteractPoint(Vector3 value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

