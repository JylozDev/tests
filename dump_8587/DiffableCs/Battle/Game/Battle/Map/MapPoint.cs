namespace Game.Battle.Map;

[Nullable(0)]
[NullableContext(1)]
public abstract class MapPoint : IEquatable<MapPoint>
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Dimension <Dimension>k__BackingField; //Field offset: 0x1C

	public Dimension Dimension
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	protected MapPoint(Vector3 Position, Dimension Dimension) { }

	[CompilerGenerated]
	protected MapPoint(MapPoint original) { }

	[CompilerGenerated]
	public abstract MapPoint <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Vector3 Position, out Dimension Dimension) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(MapPoint other) { }

	[CompilerGenerated]
	public Dimension get_Dimension() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(MapPoint left, MapPoint right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(MapPoint left, MapPoint right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Dimension(Dimension value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

