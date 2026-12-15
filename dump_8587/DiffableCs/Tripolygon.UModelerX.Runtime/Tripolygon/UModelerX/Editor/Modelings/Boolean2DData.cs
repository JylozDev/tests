namespace Tripolygon.UModelerX.Editor.Modelings;

public class Boolean2DData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"vertexID", "distance"})]
		public static Comparison<ValueTuple`2<Int32, Single>> <>9__25_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <SortEdgeSplit>b__25_0(ValueTuple<Int32, Single> a, ValueTuple<Int32, Single> b) { }

	}

	public Dictionary<Int32, Int32> booleanVerticesByVertexID; //Field offset: 0x10
	public Dictionary<Int32, Int32> MergeVertexIDs; //Field offset: 0x18
	public PlaneEx planeEx; //Field offset: 0x20
	public EdMeshShelf edMeshShelf; //Field offset: 0xD0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"edgeSqrtMagitude", "vertexList", "vertexID", "distance"})]
	public Dictionary<EdgePair, ValueTuple`2<Single, List`1<ValueTuple`2<Int32, Single>>>> splitEdgesVertices; //Field offset: 0xD8
	public Dictionary<Int32, List`1<EdgePair>> splitEdgesSearchByVertexID; //Field offset: 0xE0
	public HashSet<Int32> clippingFaceVertices; //Field offset: 0xE8
	public Dictionary<Int32, Vector2> planeOnVertices; //Field offset: 0xF0
	public Dictionary<Vector2Long, Int32> booleanVerticesByPos2D; //Field offset: 0xF8
	public HashSet<Int32> planeOnEdges; //Field offset: 0x100
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"v0", "v1"})]
	public Dictionary<Int32, ValueTuple`2<Int32, Int32>> clippingEdges; //Field offset: 0x108
	public int createVertexID; //Field offset: 0x110
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"vertexID", "coord"})]
	public List<ValueTuple`2<Int32, Vector2Long>> newVertices; //Field offset: 0x118

	public Boolean2DData(EdMeshShelf edMeshShelf, PlaneEx plane) { }

	public void AddEdgeSplit(ValueTuple<Single, List`1<ValueTuple`2<Int32, Single>>> split, Vector2 coordV0, Vector2 splitCoord, int splitVertexID) { }

	public int AddNewPlaneVertex(int vertexID, Vector2 pos2D) { }

	public Vector2 AddPlaneVertex(int vertexID, out int alreadyVertexID) { }

	public int AddPos(int vertexID, Vector2Long pos2d) { }

	public int AddPos(int vertexID, Vector3 pos, out Vector2Long pos2d) { }

	public void Clear() { }

	public int CreateVertex(Vector2Long coord) { }

	public ValueTuple<Single, List`1<ValueTuple`2<Int32, Single>>> GetEdgeSplit(int vertexID0, int vertexID1, out EdgePair edgePair) { }

	public ValueTuple<Single, List`1<ValueTuple`2<Int32, Single>>> GetEdgeSplit(int vertexID0, int vertexID1) { }

	public int GetIndex(int vertexID) { }

	public Vector2 GetPlanePos(int vertexID) { }

	public int GetVertexID(int vertexID) { }

	public int GetVertexIDByPos2D(Vector2Long pos2d) { }

	public bool IsEdgeSplit(int edgeID) { }

	public bool IsEdgeSplit(int vertexID0, int vertexID1) { }

	public void SortEdgeSplit() { }

	public List<EdgePair> TransEdgesToVerticesPair(List<Int32> edgeIDs) { }

	public List<Int32> TransVerticesPairToEdges(List<EdgePair> vertexPairIDs) { }

	public bool TryGetEdgeSplit(int vertexID0, int vertexID1, out ValueTuple<Single, List`1<ValueTuple`2<Int32, Single>>>& vertexLists) { }

}

