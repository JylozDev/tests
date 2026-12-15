namespace Tripolygon.UModelerX.Runtime;

public class VertexToEdgeWalker
{
	protected readonly EdMesh edMesh; //Field offset: 0x10
	protected int vertexID; //Field offset: 0x18
	protected int currentEdgeID; //Field offset: 0x1C
	protected int edgeID; //Field offset: 0x20
	protected HashSet<Int32> checkEdgeHash; //Field offset: 0x28

	public VertexToEdgeWalker(EdMesh inEdMesh) { }

	public bool MoveNext(out int currentEdge) { }

	public void SetVertexID(int inVertexID) { }

	protected bool StepNext() { }

}

