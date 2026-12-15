namespace Tripolygon.UModelerX.Runtime;

public class EdgeGrowTracker : UMXTracker
{
	private int currentVertexID; //Field offset: 0x28

	public EdgeGrowTracker(EdMesh inEdMesh, int inEdgeID) { }

	protected virtual bool StepNext() { }

}

