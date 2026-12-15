namespace Models.Physics.Shapes.Data.Hull;

[BinarySerializable]
public struct HullShapeData
{
	public int VertexCount; //Field offset: 0x0
	public int EdgeCount; //Field offset: 0x4
	public int FaceCount; //Field offset: 0x8
	public int FaceMaxVertexCount; //Field offset: 0xC
	public NativeArray<float3> Vertices; //Field offset: 0x10
	public NativeArray<HullHalfEdgeData> Edges; //Field offset: 0x20
	public NativeArray<HullFaceData> Faces; //Field offset: 0x30
	public NativeArray<PlaneData> Planes; //Field offset: 0x40
	public float3 LocalBoundingBoxSize; //Field offset: 0x50

}

