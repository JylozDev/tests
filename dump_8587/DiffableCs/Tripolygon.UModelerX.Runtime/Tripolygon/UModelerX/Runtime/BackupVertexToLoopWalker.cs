namespace Tripolygon.UModelerX.Runtime;

public class BackupVertexToLoopWalker
{
	protected readonly EdMeshShelf edMeshShelf; //Field offset: 0x10
	protected int vertexID; //Field offset: 0x18
	protected int CurrentLoop; //Field offset: 0x1C
	protected int loopID; //Field offset: 0x20
	protected int edgeID; //Field offset: 0x24
	protected int CurrentEdgeID; //Field offset: 0x28
	protected HashSet<Int32> checkLoopHash; //Field offset: 0x30
	protected HashSet<Int32> checkEdgeHash; //Field offset: 0x38

	public int Current
	{
		 get { } //Length: 4
	}

	public BackupVertexToLoopWalker(EdMeshShelf inEdMesh) { }

	public BackupVertexToLoopWalker(EdMeshShelf inEdMesh, int inVertexID) { }

	[CompilerGenerated]
	private int <StepNext>b__16_0(int a) { }

	[CompilerGenerated]
	private int <StepNext>b__16_1(int a) { }

	private bool EdgeNext() { }

	public int get_Current() { }

	private bool LoopNext() { }

	public bool MoveNextGetFace(out int currentFace) { }

	public bool MoveNextGetLoop(out int currentLoopID) { }

	public bool MoveNextGetUV(int uvChannel, out int currentUV) { }

	public void SetVertexID(int inVertexID) { }

	protected bool StepNext() { }

}

