namespace Tripolygon.UModelerX.Runtime;

public class EdgeBorderTracker : UMXTracker
{
	private int edgeV0ID; //Field offset: 0x28
	private int edgeV1ID; //Field offset: 0x2C
	private int lastVID; //Field offset: 0x30
	private int searchStepIndex; //Field offset: 0x34
	private HashSet<Int32> edgeIDs; //Field offset: 0x38

	public EdgeBorderTracker(EdMesh inEdMesh, int inEdgeID) { }

	protected virtual bool StepNext() { }

}

