namespace Models.Physics.Manifolds.Tests;

public static class RoundedBoxTerrainManifoldTest
{
	private struct TerrainDelayedContactData
	{
		public int TriangleLocalIndex; //Field offset: 0x0
		public int FeatureIndex; //Field offset: 0x4
		public bool IsVertexFeature; //Field offset: 0x8
		public Vector3 WorldPositionOnA; //Field offset: 0xC
		public Vector3 WorldPositionOnB; //Field offset: 0x18
		public Vector3 WorldNormalOnB; //Field offset: 0x24
		public float Distance; //Field offset: 0x30

	}

	private struct TerrainEdgeData
	{
		public int VertexLocalIndexA; //Field offset: 0x0
		public int VertexLocalIndexB; //Field offset: 0x4
		public bool Enabled; //Field offset: 0x8

	}

	private struct TerrainTriangleData
	{
		public int VertexLocalIndexA; //Field offset: 0x0
		public int VertexLocalIndexB; //Field offset: 0x4
		public int VertexLocalIndexC; //Field offset: 0x8
		public int EdgeIndexAB; //Field offset: 0xC
		public int EdgeIndexBC; //Field offset: 0x10
		public int EdgeIndexCA; //Field offset: 0x14
		public bool Enabled; //Field offset: 0x18

	}

	private struct TerrainVertexData
	{
		public Vector3 Vertex; //Field offset: 0x0
		public int Index; //Field offset: 0xC
		public bool Enabled; //Field offset: 0x10

	}

	private static GJKSimplexData _gjkSimplexData; //Field offset: 0x0
	private const int _gjkMaxIterations = 15; //Field offset: 0x0
	private const int _epaMaxIterations = 15; //Field offset: 0x0
	private const int _polygon1Length = 8; //Field offset: 0x0
	private const int _polygon2Length = 3; //Field offset: 0x0
	private const float _vectorUpPlaneEps = 0,0001; //Field offset: 0x0
	public const int MaxContactsCount = 24; //Field offset: 0x0
	private static EPAResultData _epaResultData; //Field offset: 0x18
	private static EPACacheData _epaCacheData; //Field offset: 0x38
	private static readonly float3[] _polygon1; //Field offset: 0x50
	private static readonly float3[] _polygon2; //Field offset: 0x58
	private static TerrainVertexData[] _localTerrainVertices; //Field offset: 0x60
	private static TerrainEdgeData[] _localTerrainEdges; //Field offset: 0x68
	private static TerrainTriangleData[] _localTerrainTriangles; //Field offset: 0x70
	private static TerrainDelayedContactData[] _delayedContacts; //Field offset: 0x78
	public static readonly ManifoldTestDelegate<RoundedBoxTerrainManifoldTestInput> TestDelegate; //Field offset: 0x80

	private static RoundedBoxTerrainManifoldTest() { }

	private static int CalculateTrianglesIndicesThatContainsEdge(int edgeIndex, int terrainLocalAreaCellsCountX, int terrainLocalAreaCellsCount, int rightTopDiagonalEdgesEndPtr, int bottomEdgesEndPtr, Span<Int32> trianglesIndicesResult) { }

	private static int CalculateTrianglesIndicesThatContainsVertex(int vertexIndex, int terrainLocalAreaVerticesCountX, int terrainLocalAreaVerticesCount, int terrainLocalAreaCellsCountX, Span<Int32> trianglesIndicesResult) { }

	private static int Test(in RoundedBoxTerrainManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

	public static int Test(in Vector3 position1, in Quaternion orientation1, float width1, float height1, float length1, float roundRadius1, byte surfaceType1, float margin1, in Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, Single[] terrainHeightData, Byte[] terrainSurfaceTypeData, bool calculateSurfaceTypes, in Span<ManifoldPoint>& manifolds) { }

}

