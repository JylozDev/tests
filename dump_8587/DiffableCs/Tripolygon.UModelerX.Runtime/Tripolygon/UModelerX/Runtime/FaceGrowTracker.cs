namespace Tripolygon.UModelerX.Runtime;

public class FaceGrowTracker : UMXTracker
{
	private FaceAndHoleToLoopWalker faceAndHoleToLoopWalker; //Field offset: 0x28
	private int currentLoopID; //Field offset: 0x30

	protected virtual int LoopCheckCurrent
	{
		 get { } //Length: 4
	}

	public FaceGrowTracker(EdMesh inEdMesh, int inFaceID) { }

	protected virtual int get_LoopCheckCurrent() { }

	protected virtual bool StepNext() { }

}

