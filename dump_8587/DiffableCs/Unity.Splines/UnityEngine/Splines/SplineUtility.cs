namespace UnityEngine.Splines;

[Extension]
public static class SplineUtility
{
	private struct Segment
	{
		public float start; //Field offset: 0x0
		public float length; //Field offset: 0x4

		public Segment(float start, float length) { }

	}

	private const int k_SubdivisionCountMin = 6; //Field offset: 0x0
	private const int k_SubdivisionCountMax = 1024; //Field offset: 0x0
	public const float DefaultTension = 0,3333333; //Field offset: 0x0
	public const float CatmullRomTension = 0,5; //Field offset: 0x0
	public const int PickResolutionMin = 2; //Field offset: 0x0
	public const int PickResolutionDefault = 4; //Field offset: 0x0
	public const int PickResolutionMax = 64; //Field offset: 0x0
	public const int DrawResolutionDefault = 10; //Field offset: 0x0

	[Extension]
	public static Spline AddSpline(T container) { }

	[Extension]
	public static void AddSpline(T container, Spline spline) { }

	[Extension]
	public static bool AreKnotLinked(ISplineContainer container, SplineKnotIndex knotA, SplineKnotIndex knotB) { }

	internal static bool AreTangentsModifiable(TangentMode mode) { }

	private static float3 Bernstein(float t, float3[] bezier, int degree) { }

	private static float3 CalculateCenterTangent(float3 prevPoint, float3 centerPoint, float3 nextPoint) { }

	[Extension]
	public static float CalculateLength(T spline, float4x4 transform) { }

	private static float3 CalculatePreferredNormalForDirection(float3 splineDirection) { }

	[Extension]
	public static float3 CalculateUpVector(T spline, float t) { }

	[Extension]
	internal static float3 CalculateUpVector(T spline, int curveIndex, float curveT) { }

	private static ValueTuple<Single, Int32> ComputeMaxError(IReadOnlyList<float3> allPoints, int rangeStart, int rangeEnd, float3[] positions, float errorThreshold, bool splineClosed) { }

	[Extension]
	public static float ConvertIndexUnit(T spline, float value, PathIndexUnit fromPathUnit, PathIndexUnit targetPathUnit) { }

	[Extension]
	public static float ConvertIndexUnit(T spline, float t, PathIndexUnit targetPathUnit) { }

	[Extension]
	internal static float ConvertIndexUnit(T spline, float dataPointIndex, PathIndexUnit fromPathUnit, PathIndexUnit targetPathUnit, bool preserveRevolutions) { }

	private static float ConvertNormalizedIndexUnit(T spline, float t, PathIndexUnit targetPathUnit) { }

	[Extension]
	public static void CopyKnotLinks(T container, int srcSplineIndex, int destSplineIndex) { }

	[Extension]
	public static float CurveToSplineT(T spline, float curve) { }

	[Extension]
	internal static SplineKnotIndex DuplicateKnot(ISplineContainer container, SplineKnotIndex originalKnot, int targetIndex) { }

	[Extension]
	public static void DuplicateSpline(ISplineContainer container, SplineKnotIndex fromKnot, SplineKnotIndex toKnot, out int newSplineIndex) { }

	[Extension]
	public static bool Evaluate(T spline, float t, out float3 position, out float3 tangent, out float3 upVector) { }

	[Extension]
	public static float3 EvaluateAcceleration(T spline, float t) { }

	[Extension]
	public static float EvaluateCurvature(T spline, float t) { }

	[Extension]
	public static float3 EvaluateCurvatureCenter(T spline, float t) { }

	public static bool EvaluateNurbs(float t, List<float3> controlPoints, List<Double> knotVector, int order, out float3 position) { }

	[Extension]
	public static float3 EvaluatePosition(T spline, float t) { }

	[Extension]
	public static float3 EvaluateTangent(T spline, float t) { }

	[Extension]
	public static float3 EvaluateUpVector(T spline, float t) { }

	[Extension]
	internal static void EvaluateUpVectorsForCurve(T spline, int curveIndex, float3[] upVectors) { }

	[Extension]
	internal static void EvaluateUpVectorsForCurve(T spline, int curveIndex, NativeArray<float3> upVectors) { }

	public static bool FitSplineToPoints(List<float3> points, float errorThreshold, bool closed, out Spline spline) { }

	private static bool FitSplineToPointsStepInternal(IReadOnlyList<float3> allPoints, int rangeStart, int rangeEnd, float3 leftTangent, float3 rightTangent, float errorThreshold, bool closed, bool splineClosed, out Spline spline) { }

	private static Spline GenerateSplineFromTValues(IReadOnlyList<float3> allPoints, int rangeStart, int rangeEnd, bool closed, Single[] tValues, float3 leftTangent, float3 rightTangent) { }

	public static BezierKnot GetAutoSmoothKnot(float3 position, float3 previous, float3 next, float3 normal, float tension = 0,3333333) { }

	public static BezierKnot GetAutoSmoothKnot(float3 position, float3 previous, float3 next, float3 normal) { }

	public static BezierKnot GetAutoSmoothKnot(float3 position, float3 previous, float3 next) { }

	public static float3 GetAutoSmoothTangent(float3 previous, float3 next, float tension = 0,3333333) { }

	public static float3 GetAutoSmoothTangent(float3 previous, float3 current, float3 next, float tension = 0,3333333) { }

	[Extension]
	public static Bounds GetBounds(T spline, float4x4 transform) { }

	[Extension]
	public static Bounds GetBounds(T spline) { }

	public static float3 GetCatmullRomTangent(float3 previous, float3 next) { }

	[Extension]
	public static int GetCurveCount(T spline) { }

	internal static float3 GetExplicitLinearTangent(BezierKnot from, BezierKnot to) { }

	internal static float3 GetExplicitLinearTangent(float3 point, float3 to) { }

	internal static quaternion GetKnotRotation(float3 tangent, float3 normal) { }

	public static float GetNearestPoint(T spline, float3 point, out float3 nearest, out float t, int resolution = 4, int iterations = 2) { }

	private static Segment GetNearestPoint(T spline, float3 ro, float3 rd, Segment range, out float distance, out float3 nearest, out float time, int segments) { }

	private static Segment GetNearestPoint(T spline, float3 point, Segment range, out float distance, out float3 nearest, out float time, int segments) { }

	public static float GetNearestPoint(T spline, Ray ray, out float3 nearest, out float t, int resolution = 4, int iterations = 2) { }

	public static float GetNormalizedInterpolation(T spline, float t, PathIndexUnit originalPathUnit) { }

	private static Single[] GetNurbsBasisFunctions(int degree, float t, List<Double> knotVector, int span) { }

	[Extension]
	public static float3 GetPointAtLinearDistance(T spline, float fromT, float relativeDistance, out float resultPointT) { }

	private static float GetRevolutionLength(T spline, PathIndexUnit pathUnit) { }

	[Obsolete("Use GetSubdivisionCount instead.", False)]
	public static int GetSegmentCount(float length, int resolution) { }

	public static int GetSubdivisionCount(float length, int resolution) { }

	private static float3 GetUniformAutoSmoothTangent(float3 previous, float3 next, float tension) { }

	internal static bool IsIndexValid(T container, SplineKnotIndex index) { }

	[Extension]
	public static SplineKnotIndex JoinSplinesOnKnots(ISplineContainer container, SplineKnotIndex mainKnot, SplineKnotIndex otherKnot) { }

	[Extension]
	public static void LinkKnots(T container, SplineKnotIndex knotA, SplineKnotIndex knotB) { }

	[Extension]
	public static BezierKnot Next(T spline, int index) { }

	internal static int NextIndex(int index, int count, bool wrap) { }

	[Extension]
	public static int NextIndex(T spline, int index) { }

	[Extension]
	public static BezierKnot Previous(T spline, int index) { }

	internal static int PreviousIndex(int index, int count, bool wrap) { }

	[Extension]
	public static int PreviousIndex(T spline, int index) { }

	public static List<float3> ReducePoints(T line, float epsilon = 0,15) { }

	public static void ReducePoints(T line, List<float3> results, float epsilon = 0,15) { }

	[Extension]
	public static bool RemoveSpline(T container, Spline spline) { }

	[Extension]
	public static bool RemoveSplineAt(T container, int splineIndex) { }

	[Extension]
	public static bool ReorderSpline(T container, int previousSplineIndex, int newSplineIndex) { }

	[Extension]
	public static void ReverseFlow(ISplineContainer container, int splineIndex) { }

	public static void ReverseFlow(SplineInfo splineInfo) { }

	public static void ReverseFlow(Spline spline) { }

	[Extension]
	public static void SetLinkedKnotPosition(T container, SplineKnotIndex index) { }

	public static void SetPivot(SplineContainer container, Vector3 position) { }

	[Extension]
	private static int SplineToCurveT(T spline, float splineT, out float curveT, bool useLUT) { }

	[Extension]
	public static int SplineToCurveT(T spline, float splineT, out float curveT) { }

	[Extension]
	public static SplineKnotIndex SplitSplineOnKnot(ISplineContainer container, SplineKnotIndex knotInfo) { }

	[Extension]
	public static void UnlinkKnots(T container, IReadOnlyList<SplineKnotIndex> knots) { }

	private static float WrapInterpolation(float t, bool closed) { }

}

