namespace Models.Physics.Manifolds.Tests;

public static class PlayerTerrainManifoldTest
{
	private static Vector3[] _localTerrainVerticesData; //Field offset: 0x0
	private const float _eps = 0,0001; //Field offset: 0x0
	public const int MaxContactsCount = 8; //Field offset: 0x0
	private static Boolean[] _localTerrainEnabledData; //Field offset: 0x8
	private static Int32[] _localTerrainIndicesData; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"localIndexA", "localIndexB", "localIndexC", "isACB"})]
	private static ValueTuple<Int32, Int32, Int32, Boolean>[] _trianglesData; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"normal", "dist"})]
	private static ValueTuple<Vector3, Single>[] _trianglePlanesData; //Field offset: 0x20
	private static Boolean[] _trianglesUsedData; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"normal", "dist"})]
	private static ValueTuple<Vector3, Single>[] _planesData; //Field offset: 0x30
	private static Boolean[] _planesIsContact; //Field offset: 0x38
	private static readonly Dictionary<Int32, List`1<Int32>> _planesTriangles; //Field offset: 0x40
	private static readonly ManifoldPoint[] _innerManifolds; //Field offset: 0x48
	public static readonly ManifoldTestDelegate<PlayerTerrainManifoldTestInput> TestDelegate; //Field offset: 0x50

	private static PlayerTerrainManifoldTest() { }

	private static bool IsPointOnTerrain(in Vector3 a, in Vector3 b, in Vector3 c, in Vector3 point, bool isADB, float cellSizeX, float cellSizeZ) { }

	private static int Test(in PlayerTerrainManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

	public static int Test(in Vector3 position1, float length1, float radius1, byte surfaceType1, float margin1, in Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, Single[] terrainHeightData, Byte[] surfaceTypeData, bool calculateSurfaceTypes, int maxc, in Span<ManifoldPoint>& manifolds) { }

}

