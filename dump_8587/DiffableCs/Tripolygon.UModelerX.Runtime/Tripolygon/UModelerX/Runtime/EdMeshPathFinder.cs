namespace Tripolygon.UModelerX.Runtime;

public class EdMeshPathFinder
{
	internal sealed class EdgeCheckerDelegate : MulticastDelegate
	{

		public EdgeCheckerDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(EdEdgeHelper edge, AsyncCallback callback, object object) { }

		public override bool EndInvoke(IAsyncResult result) { }

		public override bool Invoke(EdEdgeHelper edge) { }

	}

	private struct Node
	{
		public int elemID; //Field offset: 0x0
		public int parentID; //Field offset: 0x4
		public int gScore; //Field offset: 0x8
		public int hScore; //Field offset: 0xC

		public int fScore
		{
			 get { } //Length: 7
		}

		public int get_fScore() { }

	}

	private int startID; //Field offset: 0x10
	private int destID; //Field offset: 0x14
	private EdMeshElemType elemType; //Field offset: 0x18
	private List<Int32> resultPath; //Field offset: 0x20
	private EdMesh edMesh; //Field offset: 0x28
	private readonly Dictionary<Int32, Node> openDict; //Field offset: 0x30
	private readonly Dictionary<Int32, Node> closedDict; //Field offset: 0x38
	public EdgeCheckerDelegate EdgeChecker; //Field offset: 0x40

	public EdMeshPathFinder(EdMesh inEdMesh, int inStartID, int inDestID, EdMeshElemType inElemType) { }

	private int CalcHeuristic(int elemID) { }

	private void ConstructPath() { }

	private List<Int32> GetNeighbours(int id) { }

	public List<Int32> GetResultPath() { }

	private int PickBestCandidate() { }

	public void Run() { }

}

