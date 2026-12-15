namespace Tripolygon.UModelerX.Runtime;

public class EdMeshVertexSpatialMap
{
	private readonly Dictionary<Int64, List`1<Int32>> _cells; //Field offset: 0x10
	private readonly Dictionary<Int32, Vector3> _positions; //Field offset: 0x18
	private readonly float _cellSize; //Field offset: 0x20
	private readonly float _epsilon; //Field offset: 0x24
	private readonly float _epsilonSq; //Field offset: 0x28

	public int CellCount
	{
		 get { } //Length: 68
	}

	public int Count
	{
		 get { } //Length: 68
	}

	public EdMeshVertexSpatialMap(float epsilon = 0,0001) { }

	public EdMeshVertexSpatialMap(EdMesh edMesh, float epsilon = 0,0001) { }

	public void Add(int id, Vector3 position) { }

	public void BuildFromEdMesh(EdMesh edMesh) { }

	public void Clear() { }

	public bool Contains(Vector3 position) { }

	private static long CoordsToKey(int x, int y, int z) { }

	public int FindVertex(Vector3 position) { }

	public List<Int32> FindVertices(Vector3 position) { }

	public int get_CellCount() { }

	public int get_Count() { }

	private long PosToKey(Vector3 pos) { }

}

