namespace Models.MathUtils;

public static class GJK
{
	public const int NoIntersectionCode = 0; //Field offset: 0x0
	public const int SmallIntersectionCode = 1; //Field offset: 0x0
	public const int DeepIntersectionCode = 2; //Field offset: 0x0

	public static void DistancePolygonPolygon(in ReadOnlySpan<float3>& polygon1, int polygon1Length, in ReadOnlySpan<float3>& polygon2, int polygon2Length, int maxIterations, ref GJKSimplexData cache) { }

	private static int DistancePolygonPolygonCalculation(int simplexVerticesCount, in Span<GJKSimplexVertexData>& simplexVertices, in ReadOnlySpan<float3>& polygon1, int polygon1Length, in ReadOnlySpan<float3>& polygon2, int polygon2Length, int maxIterations) { }

	private static int FindSupportPoint(in ReadOnlySpan<float3>& polygon, int polygonLength, float directionX, float directionY, float directionZ, float minDistance) { }

	public static void GetClosestPointsFromSimplex(ref GJKSimplexData simplex, out Vector3 closestPoint1, out Vector3 closestPoint2) { }

	public static void GetClosestPointsFromSimplex(ref GJKSimplexData simplex, out float3 closestPoint1, out float3 closestPoint2) { }

	public static int GetFeatureDataFromSimplex(ref GJKSimplexData cache, bool useIndexB, in Span<Int32>& featurePolygonVerticesResult) { }

	public static int GetIntersectionCodeFromSimplex(ref GJKSimplexData simplex) { }

}

