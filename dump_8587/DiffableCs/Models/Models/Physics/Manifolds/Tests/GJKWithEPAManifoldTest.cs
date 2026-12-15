namespace Models.Physics.Manifolds.Tests;

public static class GJKWithEPAManifoldTest
{
	private static GJKSimplexData _gjkSimplexData; //Field offset: 0x0
	public const int MaxContactsCount = 1; //Field offset: 0x0
	private static EPAResultData _epaResultData; //Field offset: 0x18
	private static EPACacheData _epaCacheData; //Field offset: 0x38
	private static float3[] _polygon1; //Field offset: 0x50
	private static float3[] _polygon2; //Field offset: 0x58

	public static int Test(Vector3[] polygon1, int polygon1Length, float radius1, Span<Single> transformMatrix1, byte surfaceType1, Vector3[] polygon2, int polygon2Length, float radius2, Span<Single> transformMatrix2, byte surfaceType2, int gjkMaxIterations, int epaMaxIterations, in Span<ManifoldPoint>& manifolds) { }

}

