namespace Models.MathUtils;

public static class GJKSimplex
{

	public static GJKSimplexData BuildData() { }

	public static void ClearData(ref GJKSimplexData simplex) { }

	public static int Evolve(int simplexVerticesCount, in Span<GJKSimplexVertexData>& simplexVertices, in ReadOnlySpan<float3>& polygon1, in ReadOnlySpan<float3>& polygon2, int indexA, int indexB) { }

	public static void GetSupportPointSearchDirection(int simplexVerticesCount, in Span<GJKSimplexVertexData>& simplexVertices, out float searchDirectionX, out float searchDirectionY, out float searchDirectionZ) { }

	public static void InitializeCacheForCalculations(int cacheVerticesCount, in Span<GJKSimplexVertexData>& cacheVertices, in ReadOnlySpan<float3>& polygon1, in ReadOnlySpan<float3>& polygon2) { }

	public static bool IsSimplexBuilt(in GJKSimplexData simplex) { }

	public static int Reduce(int simplexVerticesCount, in Span<GJKSimplexVertexData>& simplexVertices) { }

	private static int Reduce2(in Span<GJKSimplexVertexData>& simplexVertices) { }

	private static int Reduce3(in Span<GJKSimplexVertexData>& simplexVertices) { }

	private static int Reduce4(in Span<GJKSimplexVertexData>& simplexVertices) { }

}

