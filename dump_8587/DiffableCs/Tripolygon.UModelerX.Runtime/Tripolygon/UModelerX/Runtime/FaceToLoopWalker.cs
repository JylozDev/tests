namespace Tripolygon.UModelerX.Runtime;

public class FaceToLoopWalker
{
	protected EdMesh edMesh; //Field offset: 0x10
	protected int faceID; //Field offset: 0x18
	protected int CurrentLoop; //Field offset: 0x1C
	private HashSet<Int32> checkLoopHash; //Field offset: 0x20

	public int Current
	{
		 get { } //Length: 4
	}

	public FaceToLoopWalker(EdMesh inEdMesh) { }

	private bool CheckNext() { }

	private string CurrentErrorData() { }

	public int get_Current() { }

	public bool MoveNextGetLoop(out int currentLoop) { }

	public bool MoveNextGetUV(int uvChannel, out int currentUV) { }

	public bool MoveNextGetVertex(out int currentVertex) { }

	public void SetFaceID(int inFaceID, bool IsReverse = false) { }

	private bool StepNext() { }

}

