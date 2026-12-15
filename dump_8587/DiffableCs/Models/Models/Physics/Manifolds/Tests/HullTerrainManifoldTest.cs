namespace Models.Physics.Manifolds.Tests;

public static class HullTerrainManifoldTest
{
	[BurstCompile]
	private struct HullTerrainTriangleManifoldTestJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<TerrainOverlapsQueryTriangle> Triangles; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Single> TrianglesEdgeAngles; //Field offset: 0x10
		[ReadOnly]
		public HullShapeData Hull1; //Field offset: 0x20
		[ReadOnly]
		public byte SurfaceType1; //Field offset: 0x80
		[ReadOnly]
		public float4x4 TransformMatrix1; //Field offset: 0x84
		[ReadOnly]
		public float4x4 TransformMatrix2; //Field offset: 0xC4
		public NativeArray<float3> TrianglesFacePolygonVerticesCache; //Field offset: 0x108
		public NativeArray<float3> TrianglesClippingPolygonCache; //Field offset: 0x118
		[WriteOnly]
		public NativeArray<ManifoldPointNative> TrianglesManifolds; //Field offset: 0x128
		[WriteOnly]
		public NativeArray<Int32> TrianglesManifoldPointsCount; //Field offset: 0x138

		public override void Execute(int index) { }

	}

	private static readonly TerrainOverlapsQueryResult _queryResult; //Field offset: 0x0
	private const int MaxTriangleCount = 24; //Field offset: 0x0
	private const int MaxTriangleContactsCount = 4; //Field offset: 0x0
	public const int MaxContactsCount = 96; //Field offset: 0x0
	private static HullTerrainTriangleManifoldTestJob _job; //Field offset: 0x8
	public static readonly ManifoldTestDelegate<HullTerrainManifoldTestInput> TestDelegate; //Field offset: 0x150

	private static HullTerrainManifoldTest() { }

	private static int ProcessTriangle(int index, in NativeArray<TerrainOverlapsQueryTriangle>& triangles, in NativeArray<Single>& trianglesEdgeAngles, in HullShapeData hull1, byte surfaceType1, in float4x4 transformMatrix1, in float4x4 invTransformMatrix1, in float4x4 transformMatrix2, in float4x4 invTransformMatrix2, in float4x4 t1to2, in float4x4 t2to1, in NativeArray<float3>& trianglesFacePolygonVerticesCache, in NativeArray<float3>& trianglesClippingPolygonCache, in NativeArray<ManifoldPointNative>& trianglesManifolds) { }

	private static int Test(in HullTerrainManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

	public static int Test(in Vector3 position1, in Quaternion orientation1, in HullShapeData hull1, byte surfaceType1, in Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, Single[] terrainHeightData, Byte[] terrainSurfaceTypeData, Single[] edgeAnglesData, bool calculateSurfaceTypes, in Span<ManifoldPoint>& manifolds) { }

}

