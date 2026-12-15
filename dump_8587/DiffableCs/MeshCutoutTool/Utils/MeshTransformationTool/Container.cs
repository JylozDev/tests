namespace Utils.MeshTransformationTool;

internal struct Container
{
	public NativeReference<Int32> SubMeshCount; //Field offset: 0x0
	public NativeArray<Int32> SubMeshOffsets; //Field offset: 0x10
	public NativeList<Triangle> Triangles; //Field offset: 0x20
	public NativeList<Vertex> Vertices; //Field offset: 0x28
	public NativeList<Ref> Refs; //Field offset: 0x30
	public NativeList<Vector3> VertNormals; //Field offset: 0x38
	public NativeList<Vector4> VertTangents; //Field offset: 0x40
	public NativeList<Color> VertColors; //Field offset: 0x48
	public UVChannels<Vector2> VertUVs; //Field offset: 0x50
	public bool HasColor; //Field offset: 0x90
	public bool HasTangents; //Field offset: 0x91
	public bool HasUV0; //Field offset: 0x92
	public NativeArray<Double> ErrArr; //Field offset: 0x98
	public NativeArray<Int32> AttributeIndexArr; //Field offset: 0xA8
	public NativeHashSet<Triangle> TriangleHashSet1; //Field offset: 0xB8
	public NativeHashSet<Triangle> TriangleHashSet2; //Field offset: 0xC0

}

