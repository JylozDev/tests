namespace UnityEngine.Splines;

public static class SplineMath
{

	public static float DistancePointLine(float3 p, float3 a, float3 b) { }

	internal static float GetUnitCircleTangentLength() { }

	public static float3 PointLineNearestPoint(float3 p, float3 a, float3 b, out float lineParam) { }

	public static float3 RayLineDistance(float3 ro, float3 rd, float3 a, float3 b) { }

	public static ValueTuple<float3, float3> RayLineNearestPoint(float3 ro, float3 rd, float3 a, float3 b) { }

	public static ValueTuple<float3, float3> RayLineNearestPoint(float3 ro, float3 rd, float3 a, float3 b, out float rayParam, out float lineParam) { }

	public static float RayLineParameter(float3 ro, float3 rd, float3 lineOrigin, float3 lineDir) { }

}

