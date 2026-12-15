namespace Tripolygon.UModelerX.Runtime;

public class VertexGrowTracker : UMXTracker
{
	private int currentDiskEdgeID; //Field offset: 0x28
	private readonly int initEdgeID; //Field offset: 0x2C
	private bool cycled; //Field offset: 0x30

	public VertexGrowTracker(EdMesh inEdMesh, int inVertexID) { }

	protected virtual bool StepNext() { }

}

