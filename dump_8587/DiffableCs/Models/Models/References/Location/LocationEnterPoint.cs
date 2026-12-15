namespace Models.References.Location;

[BinarySerializable]
public class LocationEnterPoint : IEquatable<LocationEnterPoint>
{
	[CompilerGenerated]
	private readonly OrientedPoint <Ground>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly OrientedPoint <Helicopter>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public OrientedPoint Ground
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public OrientedPoint Helicopter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LocationEnterPoint(OrientedPoint Ground, OrientedPoint Helicopter) { }

	[CompilerGenerated]
	protected LocationEnterPoint(LocationEnterPoint original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationEnterPoint <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out OrientedPoint Ground, out OrientedPoint Helicopter) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationEnterPoint other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public OrientedPoint get_Ground() { }

	[CompilerGenerated]
	public OrientedPoint get_Helicopter() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationEnterPoint left, LocationEnterPoint right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationEnterPoint left, LocationEnterPoint right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Ground(OrientedPoint value) { }

	[CompilerGenerated]
	public void set_Helicopter(OrientedPoint value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

