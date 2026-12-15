namespace Models.Physics.Utils.Terrain;

public static class TerrainSpatialTree
{
	private static TerrainSpatialTreeRaycastQuery _raycastQuery; //Field offset: 0x0
	private const int _nodeDataCount = 2; //Field offset: 0x0
	private const int _minHeightDataOffset = 0; //Field offset: 0x0
	private const int _maxHeightDataOffset = 1; //Field offset: 0x0
	private const float _aabbExtension = 0,01; //Field offset: 0x0
	private static TerrainSpatialTreeOverlapsQuery _overlapsQuery; //Field offset: 0x8
	private static readonly Vector3[] _vector3Memory; //Field offset: 0x10
	private static readonly Int32[] _intMemory; //Field offset: 0x18

	private static TerrainSpatialTree() { }

	public static Single[] Build(int verticesCountX, int verticesCountZ, Single[] heightData) { }

	private static void BuildTerrainSpatialTree(Single[] tree, int treeNodeIndex, int startX, int countX, int startZ, int countZ, int verticesCountX, Single[] heightData) { }

	public static void OverlapsQuery(Single[] tree, in Vector3 overlapsMin, in Vector3 overlapsMax, in Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, Single[] heightData, Byte[] surfaceTypeData, TerrainSpatialTreeQueryResult result) { }

	private static void Query(Single[] tree, ITerrainSpatialTreeQuery query, in Vector3 startPosition, float cellSizeX, float cellSizeZ, int verticesCountX, Single[] heightData, Byte[] surfaceTypeData, int treeNodeIndex, int startX, int countX, int startZ, int countZ, TerrainSpatialTreeQueryResult result) { }

	private static void QueryLeaf(in Span<Vector3>& leafPoints, in Span<Int32>& leafPointsIndices, in Span<Int32>& leafTriangles, int trianglesCount, ITerrainSpatialTreeQuery query, TerrainSpatialTreeQueryResult result) { }

	public static void RaycastQuery(Single[] tree, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, Single[] heightData, Byte[] surfaceTypeData, TerrainSpatialTreeQueryResult result) { }

}

