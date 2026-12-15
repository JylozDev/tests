namespace Tripolygon.UModelerX.Runtime;

public struct EdEdgeKey
{
	public int vertexID0; //Field offset: 0x0
	public int vertexID1; //Field offset: 0x4

	public bool IsVertex
	{
		 get { } //Length: 9
	}

	public EdEdgeKey(int inVertexID0, int inVertexID1) { }

	public bool get_IsVertex() { }

	public virtual string ToString() { }

}

