namespace Utils.MeshTransformationTool;

public struct MeshVertices
{
	public NativeArray<Byte> VerticesData; //Field offset: 0x0
	public int Stride; //Field offset: 0x10
	public int PositionOffset; //Field offset: 0x14

	[IsReadOnly]
	public Vector3 GetPosition(int index) { }

	public NativeArray<Byte> GetVertex(int index) { }

	[IsReadOnly]
	public void SetVertex(in NativeArray<Byte>& vertex, int index) { }

}

