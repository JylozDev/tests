namespace Models.Physics.Manifolds.Tests;

public static class CapsuleHullManifoldTest
{
	private const int _gjkMaxIterationsCount = 20; //Field offset: 0x0
	private const int _epaMaxIterationsCount = 20; //Field offset: 0x0
	private static GJKSimplexData _gjkSimplexData; //Field offset: 0x0
	public const int MaxContactsCount = 2; //Field offset: 0x0
	private static EPAResultData _epaResultData; //Field offset: 0x18
	private static EPACacheData _epaCacheData; //Field offset: 0x38
	private static float3[] _polygon1; //Field offset: 0x50
	private static float3[] _polygon2; //Field offset: 0x58
	private static float3[] _localPolygon1; //Field offset: 0x60
	private static float3[] _clippingPolygonCache; //Field offset: 0x68
	public static readonly ManifoldTestDelegate<CapsuleHullManifoldTestInput> TestDelegate; //Field offset: 0x70

	private static CapsuleHullManifoldTest() { }

	private static int CapsuleHullTest(in float4x4 transformMatrix1, float length1, float radius1, byte surfaceType1, float margin1, in float4x4 transformMatrix2, in HullShapeData hull2, byte surfaceType2, int maxContactsCount, in Span<ManifoldPointNative>& manifolds, in Span<float3>& polygon1Cache, in Span<float3>& polygon2Cache, in Span<float3>& localPolygon1Cache, in Span<float3>& clippingPolygonCache, ref GJKSimplexData gjkSimplexData, ref EPAResultData epaResultData, ref EPACacheData epaCacheData) { }

	private static int Test(in CapsuleHullManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

	public static int Test(in Vector3 position1, in Quaternion orientation1, float length1, float radius1, byte surfaceType1, float margin1, in Vector3 position2, in Quaternion orientation2, in HullShapeData hull2, byte surfaceType2, int maxContactsCount, in Span<ManifoldPoint>& manifolds) { }

}

