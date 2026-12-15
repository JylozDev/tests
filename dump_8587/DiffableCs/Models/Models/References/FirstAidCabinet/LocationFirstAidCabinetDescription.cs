namespace Models.References.FirstAidCabinet;

public class LocationFirstAidCabinetDescription : IEquatable<LocationFirstAidCabinetDescription>
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x40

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

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public LocationFirstAidCabinetDescription(int EntityId, Vector3 Position, Quaternion Orientation, Vector3 InteractPoint, InteractDescription InteractDescription) { }

	[CompilerGenerated]
	protected LocationFirstAidCabinetDescription(LocationFirstAidCabinetDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationFirstAidCabinetDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int EntityId, out Vector3 Position, out Quaternion Orientation, out Vector3 InteractPoint, out InteractDescription InteractDescription) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationFirstAidCabinetDescription other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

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
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationFirstAidCabinetDescription left, LocationFirstAidCabinetDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationFirstAidCabinetDescription left, LocationFirstAidCabinetDescription right) { }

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
	public void set_Orientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

