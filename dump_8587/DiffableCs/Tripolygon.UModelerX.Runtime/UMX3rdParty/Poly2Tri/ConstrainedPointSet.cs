namespace UMX3rdParty.Poly2Tri;

public class ConstrainedPointSet : PointSet
{
	[CompilerGenerated]
	private Int32[] <EdgeIndex>k__BackingField; //Field offset: 0x20

	public private Int32[] EdgeIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public virtual TriangulationMode TriangulationMode
	{
		 get { } //Length: 6
	}

	public ConstrainedPointSet(List<TriangulationPoint> points, Int32[] index) { }

	[CompilerGenerated]
	public Int32[] get_EdgeIndex() { }

	public virtual TriangulationMode get_TriangulationMode() { }

	public virtual void Prepare(TriangulationContext tcx) { }

	[CompilerGenerated]
	private void set_EdgeIndex(Int32[] value) { }

}

