namespace Tripolygon.UModelerX.Runtime;

public class BackupEdgeToLoopWalker
{
	protected readonly EdMeshShelf edMeshShelf; //Field offset: 0x10
	protected int CurrentLoop; //Field offset: 0x18
	public int edgeID; //Field offset: 0x1C
	public int loopID; //Field offset: 0x20
	private HashSet<Int32> checkLoopHash; //Field offset: 0x28

	public int Current
	{
		 get { } //Length: 4
	}

	public BackupEdgeToLoopWalker(EdMeshShelf inEdMeshShelf) { }

	public bool CheckNext() { }

	public int get_Current() { }

	internal bool MoveNextGetFace(out int faceID) { }

	public bool MoveNextGetLoop(out int currentLoop) { }

	public bool MoveNextGetUV(int uvChannel, out int currentUV) { }

	public bool MoveNextGetVertex(out int currentVertex) { }

	private void Reset() { }

	public void SetEdgeID(int inEdgeID) { }

	protected bool StepNext() { }

}

