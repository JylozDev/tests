namespace Tripolygon.UModelerX.Runtime;

public class FaceAndHoleToLoopWalker
{
	protected EdMesh edMesh; //Field offset: 0x10
	protected int faceID; //Field offset: 0x18
	protected int holeID; //Field offset: 0x1C
	protected int loopID; //Field offset: 0x20
	protected int CurrentLoop; //Field offset: 0x24
	private HashSet<Int32> checkLoopHash; //Field offset: 0x28
	private HashSet<Int32> checkHoleHash; //Field offset: 0x30

	public int Current
	{
		 get { } //Length: 4
	}

	public FaceAndHoleToLoopWalker(EdMesh inEdMesh) { }

	private bool CheckNext() { }

	private string CurrentErrorData() { }

	public int get_Current() { }

	public bool MoveNextGetEdge(out int currentEdge) { }

	public bool MoveNextGetLoop(out int currentLoop) { }

	public bool MoveNextGetUV(int uvChannel, out int currentUV) { }

	public bool MoveNextGetVertex(out int currentVertex) { }

	public void SetFaceID(int inFaceID) { }

	private bool StepNext() { }

}

