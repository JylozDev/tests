namespace UMX3rdParty.Clipper2Lib;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(2)]
public class PolyPath64 : PolyPathBase
{
	[CompilerGenerated]
	private Path64 <Polygon>k__BackingField; //Field offset: 0x20

	[Nullable(1)]
	public PolyPath64 Item
	{
		[NullableContext(1)]
		 get { } //Length: 242
	}

	public private Path64 Polygon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PolyPath64(PolyPathBase parent = null) { }

	[NullableContext(1)]
	public virtual PolyPathBase AddChild(Path64 p) { }

	public double Area() { }

	[NullableContext(1)]
	public PolyPath64 Child(int index) { }

	[NullableContext(1)]
	public PolyPath64 get_Item(int index) { }

	[CompilerGenerated]
	public Path64 get_Polygon() { }

	[CompilerGenerated]
	private void set_Polygon(Path64 value) { }

}

