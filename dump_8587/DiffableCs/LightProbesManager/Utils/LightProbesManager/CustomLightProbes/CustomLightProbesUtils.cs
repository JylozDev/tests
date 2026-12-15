namespace Utils.LightProbesManager.CustomLightProbes;

public static class CustomLightProbesUtils
{
	public const int IsOuterCell = -1; //Field offset: 0x0
	private const int _isOuterCellQuadraticPolynomial = -2; //Field offset: 0x0

	private static float3 Barycentric(float3 position, float3 a, float3 b, float3 c) { }

	public static void CalculateOuterCellMatrix(ref CustomLightProbesTetrahedron tetrahedron, float3[] vertices, float3[] hullRays) { }

	private static float cbrt(float x) { }

	private static float CubicPolynomialRoot(float a, float b, float c) { }

	private static float4 GetBarycentricCoordinates(CustomLightProbesTetrahedron tetrahedron, NativeArray<float3> vertices, NativeArray<float3> hullRays, float3 position) { }

	private static float4 GetBarycentricCoordinatesForInnerTetrahedron(CustomLightProbesTetrahedron tetrahedron, NativeArray<float3> vertices, float3 position) { }

	private static float4 GetBarycentricCoordinatesForOuterCell(CustomLightProbesTetrahedron tetrahedron, NativeArray<float3> vertices, NativeArray<float3> hullRays, float3 position) { }

	public static bool GetCustomLightProbe(NativeArray<CustomLightProbesTetrahedron> tetrahedrons, NativeArray<float3> vertices, NativeArray<float3> hullRays, NativeArray<LightAndOcclusionProbeData> lightAndOcclusionProbeDatas, int currentTetrahedronIndex, float3 position, out int tetrahedronIndex, out LightAndOcclusionProbeData lightAndOcclusionProbeData) { }

	private static bool GetLightProbeInterpolationWeights(NativeArray<CustomLightProbesTetrahedron> tetrahedrons, NativeArray<float3> vertices, NativeArray<float3> hullRays, int currentTetrahedronIndex, float3 position, out int resultTetrahedronIndex, out float4 interpolationWeights) { }

	private static float QuadraticPolynomialRoot(float a, float b, float c) { }

}

