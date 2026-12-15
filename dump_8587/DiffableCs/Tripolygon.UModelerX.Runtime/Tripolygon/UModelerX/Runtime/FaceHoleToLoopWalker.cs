namespace Tripolygon.UModelerX.Runtime;

public class FaceHoleToLoopWalker
{
	protected EdMesh edMesh; //Field offset: 0x10
	protected int faceHoleID; //Field offset: 0x18
	protected int CurrentLoop; //Field offset: 0x1C
	private HashSet<Int32> checkLoopHash; //Field offset: 0x20

	public int Current
	{
		 get { } //Length: 4
	}

	public FaceHoleToLoopWalker(EdMesh inEdMesh) { }

	private bool CheckNext() { }

	private string CurrentErrorData() { }

	public int get_Current() { }

	public bool MoveNextGetLoop(out int currentLoop) { }

	public bool MoveNextGetUV(int uvChannel, out int currentUV) { }

	public bool MoveNextGetVertex(out int currentVertex) { }

	public void SetFaceHoleID(int inFaceHoleID) { }

	private bool StepNext() { }

}

