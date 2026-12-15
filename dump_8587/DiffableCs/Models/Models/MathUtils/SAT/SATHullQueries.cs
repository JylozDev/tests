namespace Models.MathUtils.SAT;

public static class SATHullQueries
{

	public static void EdgeQuery(in HullShapeData hull1, in HullShapeData hull2, in float4x4 transformMatrix1, in float4x4 transformMatrix2, in Span<SATEdgeCacheData>& edgesCache, out HullSATEdgeQueryResultData result) { }

	public static void FaceQuery(in HullShapeData hull1, int vertexCount2, in NativeArray<float3>& vertices2, in float4x4 t1to2, out HullSATFaceQueryResultData result) { }

	public static bool SingleEdgeQuery(in HullShapeData hull1, int edgeIndex1, in HullShapeData hull2, int edgeIndex2, in float4x4 transformMatrix1, in float4x4 transformMatrix2, out float distance) { }

	public static float SingleFaceQuery(in HullShapeData hull1, int faceIndex1, int vertexCount2, in NativeArray<float3>& vertices2, in float4x4 t1to2) { }

}

