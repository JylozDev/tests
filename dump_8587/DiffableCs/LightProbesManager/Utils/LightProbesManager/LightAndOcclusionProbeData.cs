namespace Utils.LightProbesManager;

public struct LightAndOcclusionProbeData
{
	public LightProbeData LightProbe; //Field offset: 0x0
	public float4 OcclusionProbe; //Field offset: 0x70

	public LightAndOcclusionProbeData(LightProbeData lightProbeData, float4 occlusionProbe) { }

}

