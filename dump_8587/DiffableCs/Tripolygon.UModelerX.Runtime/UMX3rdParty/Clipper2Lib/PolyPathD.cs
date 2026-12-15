namespace UMX3rdParty.Clipper2Lib;

[DefaultMember("Child")]
[Nullable(0)]
[NullableContext(2)]
public class PolyPathD : PolyPathBase
{
	[CompilerGenerated]
	private double <Scale>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private PathD <Polygon>k__BackingField; //Field offset: 0x28

	[Nullable(1)]
	public PolyPathD Child
	{
		[NullableContext(1)]
		 get { } //Length: 242
	}

	public private PathD Polygon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal double Scale
	{
		[CompilerGenerated]
		internal get { } //Length: 6
		[CompilerGenerated]
		internal set { } //Length: 6
	}

	public PolyPathD(PolyPathBase parent = null) { }

	[NullableContext(1)]
	public virtual PolyPathBase AddChild(Path64 p) { }

	[NullableContext(1)]
	public PolyPathBase AddChild(PathD p) { }

	public double Area() { }

	[NullableContext(1)]
	public PolyPathD get_Child(int index) { }

	[CompilerGenerated]
	public PathD get_Polygon() { }

	[CompilerGenerated]
	internal double get_Scale() { }

	[CompilerGenerated]
	private void set_Polygon(PathD value) { }

	[CompilerGenerated]
	internal void set_Scale(double value) { }

}

