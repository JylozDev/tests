namespace Tripolygon.UModelerX.Runtime;

public class FaceRingTracker : UMXTracker
{
	private readonly int initFace1ID; //Field offset: 0x28
	private int currentLoopID; //Field offset: 0x2C
	private readonly int initEdgeID; //Field offset: 0x30
	private int currentEdgeID; //Field offset: 0x34
	private int lastVID; //Field offset: 0x38
	private byte stepDir; //Field offset: 0x3C

	private int initFace0ID
	{
		private get { } //Length: 4
	}

	public FaceRingTracker(EdMesh inEdMesh, int inFace0ID, int inFace1ID) { }

	private int get_initFace0ID() { }

	private int GetCurrentFace() { }

	private int GetFirstLoopIDOfCurrentEdge() { }

	protected virtual bool StepNext() { }

}

