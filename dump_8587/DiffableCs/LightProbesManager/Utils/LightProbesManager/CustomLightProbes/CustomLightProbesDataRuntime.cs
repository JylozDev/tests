namespace Utils.LightProbesManager.CustomLightProbes;

public struct CustomLightProbesDataRuntime
{
	public OrientedBoundingBox OBB; //Field offset: 0x0
	public float4x4 WorldToLocal; //Field offset: 0x3C
	public NativeArray<float3> Vertices; //Field offset: 0x80
	public NativeArray<float3> HullRays; //Field offset: 0x90
	public NativeArray<LightAndOcclusionProbeData> LightAndOcclusionProbeDatas; //Field offset: 0xA0
	public NativeArray<CustomLightProbesTetrahedron> Tetrahedrons; //Field offset: 0xB0
	public int DefaultTetrahedronIndex; //Field offset: 0xC0

	public CustomLightProbesDataRuntime(Transform transform, CustomLightProbesData data, Allocator allocator) { }

	public void Dispose(JobHandle jobHandle) { }

}

