namespace Tripolygon.UModelerX.Runtime;

public class VertexBasedFaceGrowTracker : UMXTracker
{
	private Queue<Int32> que; //Field offset: 0x28
	private HashSet<Int32> set; //Field offset: 0x30
	private int initVertexID; //Field offset: 0x38
	private int currentVertexID; //Field offset: 0x3C
	private int currentLoopID; //Field offset: 0x40

	public VertexBasedFaceGrowTracker(EdMesh inEdMesh, int inFaceID) { }

	protected virtual bool StepNext() { }

}

