namespace Tripolygon.UModelerX.UModelerClassic;

public class SimplePolygon
{
	internal enum EPolygonPrivateFlag : int
	{
		Open = 1,
		Convexhull = 2,
		HasHoles = 4,
		NonplanarQuad = 8,
	}

	public List<Vertex> vertices_; //Field offset: 0x10
	public List<IndexPair> edges_; //Field offset: 0x18
	[FormerlySerializedAs("uv_params_")]
	public UVParameter uvParams_; //Field offset: 0x20
	public PlaneEx plane_; //Field offset: 0x28
	[FormerlySerializedAs("mat_id_")]
	public int matID_; //Field offset: 0x30
	public EPolygonFlag flags_; //Field offset: 0x34
	public ulong instanceID_; //Field offset: 0x38
	public ulong groupID; //Field offset: 0x40

	public SimplePolygon(BinaryReader binaryReader) { }

	public List<IndexPair> FindNextEdges(IndexPair e) { }

	public List<IndexPair> FindPrevEdges(IndexPair e) { }

	public int GetEdgeCount() { }

	public bool IsCCW(List<Vertex> loop, PlaneEx plane) { }

	public bool IsConvexhull(List<Vertex> vertices, PlaneEx plane) { }

	public bool IsOpen() { }

	public bool IsQuad() { }

	public bool IsTriangle() { }

	private void Read(BinaryReader binaryReader) { }

	public static List<Vertex> RemoveLinkVertices(List<Vertex> loop) { }

}

