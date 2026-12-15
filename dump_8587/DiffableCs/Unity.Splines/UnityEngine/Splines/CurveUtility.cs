namespace UnityEngine.Splines;

public static class CurveUtility
{
	private struct FrenetFrame
	{
		public float3 origin; //Field offset: 0x0
		public float3 tangent; //Field offset: 0xC
		public float3 normal; //Field offset: 0x18
		public float3 binormal; //Field offset: 0x24

	}

	private const int k_NormalsPerCurve = 16; //Field offset: 0x0
	private const float k_Epsilon = 0,0001; //Field offset: 0x0
	private static readonly DistanceToInterpolation[] k_DistanceLUT; //Field offset: 0x0

	private static CurveUtility() { }

	public static float ApproximateLength(BezierCurve curve) { }

	private static bool Approximately(float a, float b) { }

	public static void CalculateCurveLengths(BezierCurve curve, DistanceToInterpolation[] lookupTable) { }

	public static void CalculateCurveLengths(BezierCurve curve, NativeArray<DistanceToInterpolation> lookupTable) { }

	public static float CalculateLength(BezierCurve curve, int resolution = 30) { }

	private static float3 DeCasteljau(BezierCurve curve, float t) { }

	public static float3 EvaluateAcceleration(BezierCurve curve, float t) { }

	public static float EvaluateCurvature(BezierCurve curve, float t) { }

	public static float3 EvaluatePosition(BezierCurve curve, float t) { }

	public static float3 EvaluateTangent(BezierCurve curve, float t) { }

	internal static float3 EvaluateUpVector(BezierCurve curve, float t, float3 startUp, float3 endUp, bool fixEndUpMismatch = true) { }

	internal static void EvaluateUpVectors(BezierCurve curve, float3 startUp, float3 endUp, NativeArray<float3> upVectors) { }

	public static float GetDistanceToInterpolation(BezierCurve curve, float distance) { }

	public static float GetDistanceToInterpolation(T lut, float distance) { }

	public static float GetNearestPoint(BezierCurve curve, Ray ray, out float3 position, out float interpolation, int resolution = 16) { }

	public static float3 GetNearestPoint(BezierCurve curve, Ray ray, int resolution = 16) { }

	private static FrenetFrame GetNextRotationMinimizingFrame(BezierCurve curve, FrenetFrame previousRMFrame, float nextRMFrameT) { }

	public static void Split(BezierCurve curve, float t, out BezierCurve left, out BezierCurve right) { }

}

