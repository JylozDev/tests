namespace Utils.LightProbesManager;

public static class LightProbesUtils
{
	private static readonly Vector4[] _ambientArray; //Field offset: 0x0
	public const int NoCurrentTetrahedron = -1; //Field offset: 0x0
	private static readonly int _ambientSHA; //Field offset: 0x8
	public static readonly int ForceAmbientProbeWhenNotInPlaymode; //Field offset: 0xC
	public static readonly int LightAndOcclusionProbesGraphicsBuffer; //Field offset: 0x10

	private static LightProbesUtils() { }

	public static LightProbeData GetLightProbeData(SphericalHarmonicsL2 lightProbe) { }

	public static LightAndOcclusionProbeData Interpolate(Vector4 interpolationWeights, LightAndOcclusionProbeData probe0, LightAndOcclusionProbeData probe1, LightAndOcclusionProbeData probe2, LightAndOcclusionProbeData probe3) { }

	private static LightProbeData Interpolate(Vector4 interpolationWeights, LightProbeData probe0, LightProbeData probe1, LightProbeData probe2, LightProbeData probe3) { }

	public static LightAndOcclusionProbeData Lerp(LightAndOcclusionProbeData a, LightAndOcclusionProbeData b, float t) { }

	private static LightProbeData Lerp(LightProbeData a, LightProbeData b, float t) { }

	public static void SetAmbientProbeGlobalUniforms(LightProbeData ambientProbeData) { }

	public static void SetAmbientProbeGlobalUniforms(SphericalHarmonicsL2 ambientProbe) { }

}

