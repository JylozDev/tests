namespace Models.MathUtils.SAT;

public static class SATHull
{

	private static void SATQueriesTest(in float4x4 transformMatrix1, in HullShapeData hull1, in float4x4 transformMatrix2, in HullShapeData hull2, in float4x4 t1to2, in float4x4 t2to1, in Span<SATEdgeCacheData>& edgesCache, out HullSATResultData result) { }

	private static void SaveCache(HullContactType contactType, in HullSATResultData result, in float3 position1, in quaternion orientation1, in HullShapeData hull1, in float3 position2, in quaternion orientation2, in HullShapeData hull2, out NarrowPhaseContactCacheNative contactCache) { }

	public static int TestManifold(in float3 position1, in quaternion orientation1, in HullShapeData hull1, byte surfaceType1, in float3 position2, in quaternion orientation2, in HullShapeData hull2, byte surfaceType2, int maxContactsCount, in Span<SATEdgeCacheData>& edgesCache, in Span<float3>& clippingPolygonCache, in Span<ManifoldPointNative>& manifolds, in NarrowPhaseContactCacheNative contactCachePrev, out NarrowPhaseContactCacheNative contactCache) { }

	private static bool TryRestoreManifoldFromCache(in float4x4 transformMatrix1, in float4x4 invTransformMatrix1, in float3 position1, in quaternion orientation1, in HullShapeData hull1, byte surfaceType1, in float4x4 transformMatrix2, in float4x4 invTransformMatrix2, in float3 position2, in quaternion orientation2, in HullShapeData hull2, byte surfaceType2, in float4x4 t1to2, in float4x4 t2to1, int maxContactsCount, in Span<float3>& clippingPolygonCache, in Span<ManifoldPointNative>& manifolds, in NarrowPhaseContactCacheNative contactCachePrev, out NarrowPhaseContactCacheNative contactCache, out int contactPointsCount) { }

}

