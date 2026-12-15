namespace Models.References.Location.LocationPlotSpotsPresets;

[BinarySerializable]
public class PlotSpotOrientedPoint : IEquatable<PlotSpotOrientedPoint>
{
	[CompilerGenerated]
	private readonly OrientedPoint <Point>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x18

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
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public OrientedPoint Point
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PlotSpotOrientedPoint(OrientedPoint Point, int Index) { }

	[CompilerGenerated]
	protected PlotSpotOrientedPoint(PlotSpotOrientedPoint original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override PlotSpotOrientedPoint <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out OrientedPoint Point, out int Index) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(PlotSpotOrientedPoint other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_Index() { }

	[CompilerGenerated]
	public OrientedPoint get_Point() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(PlotSpotOrientedPoint left, PlotSpotOrientedPoint right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(PlotSpotOrientedPoint left, PlotSpotOrientedPoint right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Index(int value) { }

	[CompilerGenerated]
	public void set_Point(OrientedPoint value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

