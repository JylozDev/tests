namespace Models.Physics.Shapes.Data.Hull;

[BinarySerializable]
public struct HullHalfEdgeData
{
	public int PrevPtr; //Field offset: 0x0
	public int NextPtr; //Field offset: 0x4
	public int TwinPtr; //Field offset: 0x8
	public int OriginVertexPtr; //Field offset: 0xC
	public int FacePtr; //Field offset: 0x10

}

