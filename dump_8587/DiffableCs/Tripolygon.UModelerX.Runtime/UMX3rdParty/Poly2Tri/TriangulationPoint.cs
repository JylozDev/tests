namespace UMX3rdParty.Poly2Tri;

public class TriangulationPoint
{
	[CompilerGenerated]
	private List<DTSweepConstraint> <Edges>k__BackingField; //Field offset: 0x10
	public double X; //Field offset: 0x18
	public double Y; //Field offset: 0x20
	[CompilerGenerated]
	private int <id>k__BackingField; //Field offset: 0x28

	public private List<DTSweepConstraint> Edges
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool HasEdges
	{
		 get { } //Length: 9
	}

	public int id
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float Xf
	{
		 get { } //Length: 10
		 set { } //Length: 13
	}

	public float Yf
	{
		 get { } //Length: 10
		 set { } //Length: 13
	}

	public TriangulationPoint(double x, double y) { }

	public TriangulationPoint(double x, double y, int inID) { }

	public void AddEdge(DTSweepConstraint e) { }

	[CompilerGenerated]
	public List<DTSweepConstraint> get_Edges() { }

	public bool get_HasEdges() { }

	[CompilerGenerated]
	public int get_id() { }

	public float get_Xf() { }

	public float get_Yf() { }

	[CompilerGenerated]
	private void set_Edges(List<DTSweepConstraint> value) { }

	[CompilerGenerated]
	public void set_id(int value) { }

	public void set_Xf(float value) { }

	public void set_Yf(float value) { }

	public virtual string ToString() { }

}

