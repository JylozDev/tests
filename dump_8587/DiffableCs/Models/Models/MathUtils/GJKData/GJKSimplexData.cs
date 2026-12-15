namespace Models.MathUtils.GJKData;

public struct GJKSimplexData
{
	public int VerticesCount; //Field offset: 0x0
	public NativeArray<GJKSimplexVertexData> Vertices; //Field offset: 0x8

	public void Dispose() { }

}

