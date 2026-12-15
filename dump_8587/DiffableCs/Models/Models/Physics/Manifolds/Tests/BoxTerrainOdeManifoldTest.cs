namespace Models.Physics.Manifolds.Tests;

public static class BoxTerrainOdeManifoldTest
{
	private struct TerrainEdgeData
	{
		public int VertexIndexA; //Field offset: 0x0
		public int VertexIndexB; //Field offset: 0x4
		public Vector3 NormalData; //Field offset: 0x8
		public int NormalCounter; //Field offset: 0x14

	}

	private struct TerrainPlaneData
	{
		public Vector3 Normal; //Field offset: 0x0
		public float Distance; //Field offset: 0xC
		public float MaxAABB; //Field offset: 0x10

	}

	private struct TerrainTriangleData
	{
		public bool State; //Field offset: 0x0
		public int VertexIndexA; //Field offset: 0x4
		public int VertexIndexB; //Field offset: 0x8
		public int VertexIndexC; //Field offset: 0xC
		public int EdgeIndexAB; //Field offset: 0x10
		public int EdgeIndexBC; //Field offset: 0x14
		public int EdgeIndexCA; //Field offset: 0x18
		public bool IsADB; //Field offset: 0x1C
		public float MaxAABB; //Field offset: 0x20
		public Vector3 PlaneNormal; //Field offset: 0x24
		public float PlaneDistance; //Field offset: 0x30

	}

	private struct TerrainVertexData
	{
		public bool Enabled; //Field offset: 0x0
		public bool State; //Field offset: 0x1
		public bool Used; //Field offset: 0x2
		public Vector3 Vertex; //Field offset: 0x4
		public int Index; //Field offset: 0x10
		public Vector3 NormalData; //Field offset: 0x14
		public int NormalCounter; //Field offset: 0x20

	}

	private static TerrainVertexData[] _verticesData; //Field offset: 0x0
	private const float _eps = 0,0001; //Field offset: 0x0
	private const float _pointOnTriangleEps = 0,1001; //Field offset: 0x0
	public const int MaxContactsCount = 24; //Field offset: 0x0
	private static TerrainEdgeData[] _edgesData; //Field offset: 0x8
	private static TerrainTriangleData[] _trianglesData; //Field offset: 0x10
	private static TerrainPlaneData[] _planesData; //Field offset: 0x18
	private static Int32[] _prevRowBottomEdgesIndices; //Field offset: 0x20
	private static int _localTerrainVerticesConcaveCandidatesCount; //Field offset: 0x28
	private static Int32[] _localTerrainVerticesConcaveCandidates; //Field offset: 0x30
	private static Int32[] _sortedPlanesIndices; //Field offset: 0x38
	private static readonly Dictionary<Int32, List`1<Int32>> _planesTriangles; //Field offset: 0x40

	private static BoxTerrainOdeManifoldTest() { }

	private static bool IsPointOnTerrain(in Vector3 a, in Vector3 b, in Vector3 c, in Vector3 point, bool isADB, float cellSizeX, float cellSizeZ) { }

	public static int Test(in Vector3 position1, in Quaternion orientation1, float width1, float height1, float length1, byte surfaceType1, float margin1, in Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, Single[] terrainHeightData, Byte[] surfaceTypeData, bool calculateSurfaceTypes, int maxc, in Span<ManifoldPoint>& manifolds) { }

}

