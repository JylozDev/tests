namespace Tripolygon.UModelerX.Runtime;

public class FaceLoopTracker : UMXTracker
{
	private readonly int initFace1ID; //Field offset: 0x28
	private int currentEdgeID; //Field offset: 0x2C
	private byte stepDir; //Field offset: 0x30
	private int maxStepCount; //Field offset: 0x34
	private int stepCounter; //Field offset: 0x38

	private int initFace0ID
	{
		private get { } //Length: 4
	}

	public FaceLoopTracker(EdMesh inEdMesh, int inFace0ID, int inFace1ID, int inMaxStepCount = -1) { }

	private int get_initFace0ID() { }

	private int GetInitSharedEdgeID() { }

	protected virtual bool StepNext() { }

	private bool TurnAround() { }

}

