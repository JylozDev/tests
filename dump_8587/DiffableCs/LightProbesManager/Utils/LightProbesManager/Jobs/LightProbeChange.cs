namespace Utils.LightProbesManager.Jobs;

public struct LightProbeChange
{
	public readonly int ArrayId; //Field offset: 0x0
	public readonly float3 Position; //Field offset: 0x4
	public readonly LightAndOcclusionProbeData LightAndOcclusionProbeData; //Field offset: 0x10
	public readonly float IntersectionFactor; //Field offset: 0x90
	public readonly int TetrahedronIndex; //Field offset: 0x94

	public LightProbeChange(int arrayId, float3 position, LightAndOcclusionProbeData lightAndOcclusionProbeData, float intersectionFactor, int tetrahedronIndex) { }

}

