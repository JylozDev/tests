namespace Models.MathUtils.SAT;

public static class SATHullManifolds
{

	public static int CalculateEdgeManifold(in HullSATEdgeQueryResultData edgeQueryResult, in float4x4 transformMatrix1, in float4x4 invTransformMatrix1, in HullShapeData hull1, byte surfaceType1, in float4x4 transformMatrix2, in float4x4 invTransformMatrix2, in HullShapeData hull2, byte surfaceType2, in Span<ManifoldPointNative>& manifolds) { }

	public static int CalculateFaceManifold(in HullSATFaceQueryResultData faceQueryResult1, in float4x4 transformMatrix1, in float4x4 invTransformMatrix1, in HullShapeData hull1, byte surfaceType1, in float4x4 transformMatrix2, in float4x4 invTransformMatrix2, in HullShapeData hull2, byte surfaceType2, in float4x4 t1to2, bool inverted, in Span<float3>& clippingPolygonCache, int maxContactsCount, in Span<ManifoldPointNative>& manifolds) { }

	public static int CalculateManifoldFromResult(in HullSATResultData result, HullContactType contactType, in HullShapeData hull1, byte surfaceType1, in float4x4 transformMatrix1, in float4x4 invTransformMatrix1, in HullShapeData hull2, byte surfaceType2, in float4x4 transformMatrix2, in float4x4 invTransformMatrix2, in float4x4 t1to2, in float4x4 t2to1, in Span<float3>& clippingPolygonCache, int maxContactsCount, in Span<ManifoldPointNative>& manifolds) { }

	public static HullContactType GetContactType(in HullSATResultData result) { }

}

