namespace UnityEngine.Splines;

public static class SplineJobs
{

	public static void EvaluatePosition(T spline, NativeArray<float3> positions) { }

	public static void EvaluatePosition(NativeSpline spline, NativeArray<float3> positions) { }

	public static void EvaluatePositionTangentNormal(T spline, NativeArray<float3> positions, NativeArray<float3> tangents, NativeArray<float3> normals) { }

	public static void EvaluatePositionTangentNormal(NativeSpline spline, NativeArray<float3> positions, NativeArray<float3> tangents, NativeArray<float3> normals) { }

}

